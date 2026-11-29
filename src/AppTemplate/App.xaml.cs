using AppTemplate.Core.Auth;
using AppTemplate.Core.Caching;
using AppTemplate.Core.Features.Learn;
using AppTemplate.Core.Features.Home;
using AppTemplate.Core.Localization;
using AppTemplate.Core.Push;
using AppTemplate.Core.Resources;
using AppTemplate.Services;

namespace AppTemplate;

public partial class App : Application
{
    private readonly IServiceProvider _services;
    private readonly ThemeService _theme;
    private readonly ILocalizationService _localization;
    private readonly DeepLinkService _deepLinks;

    public App(IServiceProvider services, ThemeService theme, ILocalizationService localization, SessionStore session,
               HomeFacade home, ICacheStore cache, DeepLinkService deepLinks, IPushService push,
               INavigationService navigation, IToastService toast,
               TodoFacade todos, NotificationCenter inbox)
    {
        InitializeComponent();
        _services = services;
        _theme = theme;
        _localization = localization;
        _deepLinks = deepLinks;

        // Apply the saved theme before the first page renders (no light flash in dark mode).
        // (The saved language is applied even earlier, in MauiProgram, before any XAML is created.)
        theme.Initialize(this);

        // ONE place reacts to the session ending: clear per-user caches, then go to login.
        session.Ended += (_, reason) => MainThread.BeginInvokeOnMainThread(async () =>
        {
            home.Reset();
            todos.Reset();            // tutorial facades hold per-user data too
            inbox.Reset();
            await cache.ClearAsync(); // the disk cache holds this user's data: the next user must never see it
            deepLinks.Reset();        // a link waiting for this user must not open for the next
            await push.UnregisterAsync(); // and stop this user's notifications (also tell your API)
            await navigation.GoToRootAsync(Routes.Login);
            if (reason == SessionEndReason.Expired)
                await toast.ShowAsync(Strings.App_SessionExpired);
        });

        // App-wide reaction to an app-wide event (tutorial 3): a toast for every new in-app notification,
        // whichever page is open. Raised from any thread, so hop to the UI thread.
        inbox.Received += (_, message) => MainThread.BeginInvokeOnMainThread(async () => await toast.ShowAsync(message.Title));

        // Translations are read when a page is built, so a language change rebuilds the Shell.
        localization.LanguageChanged += (_, _) => MainThread.BeginInvokeOnMainThread(ReloadShell);
    }

    protected override Window CreateWindow(IActivationState? activationState)
    {
        // A new window starts at Startup again (Android: the user left with Back, the process stayed alive, a link
        // re-opened it). Hold links until Startup is done, or its navigation to Home would cover the link's page.
        _deepLinks.WindowCreated();
        var window = new Window(CreateShell()) { Title = AppInfo.Current.Name };
        // The native window doesn't exist yet during theme.Initialize, so set the system bar icons once it does.
        window.Created += (_, _) => _theme.ApplySystemBars();
        return window;
    }

    private AppShell CreateShell()
    {
        var shell = _services.GetRequiredService<AppShell>(); // transient: a fresh Shell, fresh pages
        // Right-to-left languages mirror the whole UI; children inherit FlowDirection.
        shell.FlowDirection = _localization.IsRightToLeft ? FlowDirection.RightToLeft : FlowDirection.LeftToRight;
        return shell;
    }

    /// <summary>Swap in a new Shell already showing the Settings tab (where the language was changed).</summary>
    private void ReloadShell()
    {
        if (Windows.Count == 0) return;
        var shell = CreateShell();
        shell.ShowTab(Routes.Settings); // set before it is shown: the Startup page is never created
        Windows[0].Page = shell;
    }
}
