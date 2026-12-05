using AppTemplate.Core.Auth;
using AppTemplate.Core.Caching;
using AppTemplate.Core.Features.Learn;
using AppTemplate.Core.Features.Home;
using AppTemplate.Core.Localization;
using AppTemplate.Core.Push;
using AppTemplate.Core.Resources;
using AppTemplate.Areas;
using AppTemplate.Services;

namespace AppTemplate;

public partial class App : Application
{
    private readonly ThemeService _theme;
    private readonly DeepLinkService _deepLinks;
    private readonly AreaRouter _areas;

    public App(ThemeService theme, ILocalizationService localization, SessionStore session,
               HomeFacade home, ICacheStore cache, DeepLinkService deepLinks, IPushService push,
               AreaRouter areas, IToastService toast,
               TodoFacade todos, NotificationCenter inbox)
    {
        InitializeComponent();
        _theme = theme;
        _deepLinks = deepLinks;
        _areas = areas;

        // Apply the saved theme before the first page renders (no light flash in dark mode).
        // (The saved language is applied even earlier, in MauiProgram, before any XAML is created.)
        theme.Initialize(this);

        // ONE place reacts to the session ending: clear per-user caches, then back to the public area.
        session.Ended += (_, reason) => MainThread.BeginInvokeOnMainThread(async () =>
        {
            home.Reset();
            todos.Reset();            // tutorial facades hold per-user data too
            inbox.Reset();
            await cache.ClearAsync(); // the disk cache holds this user's data: the next user must never see it
            deepLinks.Reset();        // a link waiting for this user must not open for the next
            await push.UnregisterAsync(); // and stop this user's notifications (also tell your API)
            await areas.ShowPublicAsync(reason == SessionEndReason.Expired ? Routes.Login : Routes.Landing);
            if (reason == SessionEndReason.Expired)
                await toast.ShowAsync(Strings.App_SessionExpired);
        });

        // App-wide reaction to an app-wide event (tutorial 3): a toast for every new in-app notification,
        // whichever page is open. Raised from any thread, so hop to the UI thread.
        inbox.Received += (_, message) => MainThread.BeginInvokeOnMainThread(async () => await toast.ShowAsync(message.Title));

        // Translations are read when a page is built, so a language change rebuilds the Shell (same area, at Settings).
        localization.LanguageChanged += (_, _) => MainThread.BeginInvokeOnMainThread(() => areas.Reload(Routes.Settings));
    }

    protected override Window CreateWindow(IActivationState? activationState)
    {
        // A new window starts at Startup again (Android: the user left with Back, the process stayed alive, a link
        // re-opened it). Hold links until Startup is done, or its navigation to Home would cover the link's page.
        _deepLinks.WindowCreated();
        // The public area's Shell at Startup; StartupViewModel then picks the area (docs/roles-and-areas.md).
        var window = new Window(_areas.CreateStartShell()) { Title = AppInfo.Current.Name };
        // The native window doesn't exist yet during theme.Initialize, so set the system bar icons once it does.
        window.Created += (_, _) => _theme.ApplySystemBars();
        return window;
    }
}
