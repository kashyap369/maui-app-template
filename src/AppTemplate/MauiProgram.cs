using AppTemplate.Components.Atoms.Inputs;
using AppTemplate.Config;
using AppTemplate.Core.Api;
using AppTemplate.Core.Auth;
using AppTemplate.Core.Config;
using AppTemplate.Core.Caching;
using AppTemplate.Core.DeviceServices;
using AppTemplate.Core.Diagnostics;
using AppTemplate.Core.Network;
using AppTemplate.Core.Features.Auth;
using AppTemplate.Core.Features.Home;
using AppTemplate.Core.Localization;
using AppTemplate.Core.Push;
using Microsoft.Maui.LifecycleEvents;
using AppTemplate.Features.Auth;
using AppTemplate.Features.Gallery;
using AppTemplate.Features.Home;
using AppTemplate.Features.Settings;
using AppTemplate.Features.Startup;
using AppTemplate.Services;
using CommunityToolkit.Maui;
using Microsoft.Extensions.Logging;
using SkiaSharp.Views.Maui.Controls.Hosting;

namespace AppTemplate;

/// <summary>
/// The composition root (Program.cs of the app). Everything is registered here; nothing else news up services.
/// Lifetimes: Singleton = app-wide state/services. Transient = pages and their ViewModels.
/// </summary>
public static class MauiProgram
{
    public static MauiApp CreateMauiApp()
    {
        CrashLogger.Register();

        var builder = MauiApp.CreateBuilder();
        builder
            .UseMauiApp<App>()
            .UseMauiCommunityToolkit()
            .UseSkiaSharp()
            .ConfigureFonts(fonts =>
            {
                // Aliases are the font tokens used by Styles.xaml. To change the app font,
                // drop new TTFs into Resources/Fonts and change ONLY these two file names.
                fonts.AddFont("OpenSans-Regular.ttf", "FontRegular");
                fonts.AddFont("OpenSans-Semibold.ttf", "FontSemibold");
                fonts.AddFont("lucide.ttf", "Lucide");
            });

        BorderlessHandlers.Register();
        builder.ConfigureLifecycleEvents(ForwardDeepLinks);

        var settings = AppEnvironment.Create();
        builder.Services
            .AddPlatform()
            .AddCore(settings)
            .AddFeatures();

#if DEBUG
        builder.Logging.AddDebug();
#endif

        var app = builder.Build();
        // Before any XAML exists: translated text ({x:Static res:Strings.*}) is read when a page is created.
        app.Services.GetRequiredService<ILocalizationService>().Initialize();
        ConnectDiagnostics(app.Services);

        // A tapped notification is just another way a deep link arrives.
        var deepLinks = app.Services.GetRequiredService<DeepLinkService>();
        app.Services.GetRequiredService<IPushService>().MessageTapped += (_, message) => deepLinks.Receive(message.Link?.ToString());
        return app;
    }

    /// <summary>
    /// Platform → <see cref="DeepLinkService"/>. Android: the intent that started (or re-entered, SingleTop) MainActivity.
    /// iOS / Mac: custom-scheme OpenUrl and universal links (ContinueUserActivity). Windows (unpackaged): no
    /// protocol activation (docs/architecture.md §6d), but a link passed as the first command-line argument is
    /// routed (<c>AppTemplate.exe apptemplate://gallery/molecules</c>) — the same shape a registry protocol handler uses.
    /// </summary>
    private static void ForwardDeepLinks(ILifecycleBuilder events)
    {
#if ANDROID || IOS || MACCATALYST || WINDOWS
        static void Forward(string? url) =>
            IPlatformApplication.Current?.Services.GetService<DeepLinkService>()?.Receive(url);
#endif
#if ANDROID
        events.AddAndroid(android => android
            .OnCreate((activity, _) => Forward(activity.Intent?.DataString))
            .OnNewIntent((_, intent) => Forward(intent?.DataString)));
#elif IOS || MACCATALYST
        events.AddiOS(ios => ios
            .OpenUrl((_, url, _) => { Forward(url?.AbsoluteString); return true; })
            .ContinueUserActivity((_, activity, _) => { Forward(activity?.WebPageUrl?.AbsoluteString); return true; }));
#elif WINDOWS
        events.AddWindows(windows => windows.OnLaunched((_, _) =>
        {
            var args = Environment.GetCommandLineArgs();
            if (args.Length > 1 && args[1].Contains("://", StringComparison.Ordinal)) Forward(args[1]);
        }));
#endif
    }

    /// <summary>Global crashes → the registered <see cref="ICrashReporter"/>; reports tagged with the signed-in user id.</summary>
    private static void ConnectDiagnostics(IServiceProvider services)
    {
        var reporter = services.GetRequiredService<ICrashReporter>();
        CrashLogger.Attach(reporter);

        var session = services.GetRequiredService<SessionStore>();
        session.PropertyChanged += (_, e) =>
        {
            if (e.PropertyName == nameof(SessionStore.CurrentUser)) reporter.SetUser(session.CurrentUser?.Id);
        };
    }

    /// <summary>MAUI essentials behind interfaces, so services can be tested with fakes.</summary>
    private static IServiceCollection AddPlatform(this IServiceCollection services)
    {
        services.AddSingleton(Preferences.Default);
        services.AddSingleton(SecureStorage.Default);
        services.AddSingleton(Connectivity.Current);
        services.AddSingleton(TimeProvider.System);

        // Infrastructure behind Core interfaces. Swap an implementation here, nowhere else.
        services.AddSingleton<IConnectivityService, ConnectivityService>();
        services.AddSingleton<ICrashReporter, LocalCrashReporter>(); // or SentryCrashReporter, see LocalCrashReporter
        services.AddSingleton<IAnalytics, DebugAnalytics>();          // or FirebaseAnalytics, see DebugAnalytics
        services.AddSingleton<ILocalizationService, LocalizationService>();
        services.AddSingleton<ICacheStore>(sp => new SqliteCacheStore(
            Path.Combine(FileSystem.AppDataDirectory, "cache.db"),
            sp.GetRequiredService<TimeProvider>(),
            sp.GetRequiredService<ILogger<SqliteCacheStore>>()));

        // Device features (Core/DeviceServices interfaces; platform setup: AndroidManifest + Info.plist).
        services.AddSingleton<IPermissionService, PermissionService>();
        services.AddSingleton<IMediaService, MediaService>();
        services.AddSingleton<IShareService, ShareService>();
        services.AddSingleton<ILauncherService, LauncherService>();
        services.AddSingleton<IPushService, NoPushService>(); // design only: plug FCM/APNs here (architecture.md §6c)
        services.AddSingleton<DeepLinkService>();

        services.AddSingleton<ThemeService>();
        services.AddSingleton<INavigationService, NavigationService>();
        services.AddSingleton<IDialogService, DialogService>();
        services.AddSingleton<IToastService, ToastService>();
        services.AddSingleton<ITokenStore, SecureTokenStore>();
        return services;
    }

    /// <summary>API client, session and feature facades/repositories from AppTemplate.Core.</summary>
    private static IServiceCollection AddCore(this IServiceCollection services, AppSettings settings)
    {
        services.AddSingleton(settings);
        services.AddSingleton<SessionStore>();

        // Refresh calls go through a SEPARATE client without AuthHeaderHandler, so a 401 on refresh can't recurse.
        const string refreshClient = "AuthRefresh";
        services.AddHttpClient(refreshClient, client =>
        {
            client.BaseAddress = new Uri(settings.ApiBaseUrl);
            client.Timeout = settings.RequestTimeout;
        });
        services.AddSingleton<ITokenRefresher>(sp => new TokenRefresher(
            sp.GetRequiredService<ITokenStore>(),
            new ApiClient(sp.GetRequiredService<IHttpClientFactory>().CreateClient(refreshClient)),
            sp.GetRequiredService<ILogger<TokenRefresher>>()));

        // One long-lived HttpClient (recommended on mobile) with the auth middleware in its pipeline.
        services.AddTransient<AuthHeaderHandler>();
        services.AddHttpClient(nameof(ApiClient), client =>
            {
                client.BaseAddress = new Uri(settings.ApiBaseUrl);
                client.Timeout = settings.RequestTimeout;
            })
            .AddHttpMessageHandler<AuthHeaderHandler>();
        services.AddSingleton<IApiClient>(sp =>
            new ApiClient(sp.GetRequiredService<IHttpClientFactory>().CreateClient(nameof(ApiClient))));

        // Repositories: real or fake, chosen in ONE place.
        if (settings.UseMockApi)
        {
            services.AddSingleton<IAuthRepository, FakeAuthRepository>();
            services.AddSingleton<FakeHomeRepository>();
        }
        else
        {
            services.AddSingleton<IAuthRepository, AuthRepository>();
            services.AddSingleton<HomeRepository>();
        }

        // Decorator: persistent cache around whichever Home repository is in use (offline start, instant paint).
        services.AddSingleton<IHomeRepository>(sp => new CachedHomeRepository(
            settings.UseMockApi ? sp.GetRequiredService<FakeHomeRepository>() : sp.GetRequiredService<HomeRepository>(),
            sp.GetRequiredService<ICacheStore>(),
            sp.GetRequiredService<IConnectivityService>(),
            sp.GetRequiredService<TimeProvider>()));

        // Facades hold feature state, so they are singletons.
        services.AddSingleton<AuthFacade>();
        services.AddSingleton<HomeFacade>();

        // [scaffold] new-feature.ps1 adds repositories + facades above this line.

        // Tutorials (docs/learn/tutorials): feature state as singletons, like any facade.
        services.AddSingleton<Core.Features.Learn.TodoFacade>();
        services.AddSingleton<Core.Features.Learn.NotificationCenter>();
        return services;
    }

    /// <summary>Shell + every page and ViewModel. Add two lines here for each new page.</summary>
    private static IServiceCollection AddFeatures(this IServiceCollection services)
    {
        // Areas: AreaRouter builds one AreaShell per area from AppAreas (docs/roles-and-areas.md).
        services.AddSingleton<Areas.AreaRouter>();
        services.AddSingleton<Areas.IAreaNavigator>(sp => sp.GetRequiredService<Areas.AreaRouter>());

        services.AddTransient<StartupPage>().AddTransient<StartupViewModel>();
        services.AddTransient<LoginPage>().AddTransient<LoginViewModel>();
        services.AddTransient<RegisterPage>().AddTransient<RegisterViewModel>();
        services.AddTransient<Features.Public.LandingPage>().AddTransient<Features.Public.LandingViewModel>();
        services.AddTransient<Features.Public.RequestQuotePage>().AddTransient<Features.Public.RequestQuoteViewModel>();
        services.AddTransient<Features.Shared.ForbiddenPage>().AddTransient<Features.Shared.ForbiddenViewModel>();
        services.AddTransient<HomePage>().AddTransient<HomeViewModel>();
        services.AddTransient<GalleryPage>().AddTransient<GalleryViewModel>();
        services.AddTransient<GalleryTokensPage>().AddTransient<GalleryAtomsPage>()
                .AddTransient<GalleryMoleculesPage>().AddTransient<GalleryOrganismsPage>();
        services.AddTransient<SettingsPage>().AddTransient<SettingsViewModel>();
        // Role areas (demo pages; AppAreas decides who sees them)
        services.AddTransient<Features.Manager.ManagerDashboardPage>().AddTransient<Features.Manager.ManagerDashboardViewModel>();
        services.AddTransient<Features.Manager.TeamPage>();
        services.AddTransient<Features.Manager.AddLeadPage>().AddTransient<Features.Manager.AddLeadViewModel>();
        services.AddTransient<Features.Admin.AdminDashboardPage>().AddTransient<Features.Admin.AdminDashboardViewModel>();
        services.AddTransient<Features.Admin.AdminUsersPage>();
        services.AddTransient<Features.Admin.AdminAuditLogPage>();
        services.AddTransient<Features.Accountant.AccountantDashboardPage>();
        services.AddTransient<Features.Accountant.InvoicesPage>();
        // [scaffold] new-feature.ps1 adds pages above this line.

        // Tutorials (docs/learn/tutorials) - remove with the Gallery.
        services.AddTransient<Features.Learn.CounterPage>().AddTransient<Features.Learn.CounterViewModel>();
        services.AddTransient<Features.Learn.TodoPage>().AddTransient<Features.Learn.TodoViewModel>();
        services.AddTransient<Features.Learn.NotificationsPage>().AddTransient<Features.Learn.NotificationsViewModel>();
        return services;
    }
}
