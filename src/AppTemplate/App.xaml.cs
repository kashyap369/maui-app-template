using AppTemplate.Core.Auth;
using AppTemplate.Core.Features.Home;
using AppTemplate.Services;

namespace AppTemplate;

public partial class App : Application
{
    private readonly AppShell _shell;
    private readonly ThemeService _theme;

    public App(AppShell shell, ThemeService theme, SessionStore session, HomeFacade home,
               INavigationService navigation, IToastService toast)
    {
        InitializeComponent();
        _shell = shell;
        _theme = theme;

        // Apply the saved theme before the first page renders (no light flash in dark mode).
        theme.Initialize(this);

        // ONE place reacts to the session ending: clear per-user caches, then go to login.
        session.Ended += (_, reason) => MainThread.BeginInvokeOnMainThread(async () =>
        {
            home.Reset();
            await navigation.GoToRootAsync(Routes.Login);
            if (reason == SessionEndReason.Expired)
                await toast.ShowAsync("Your session expired. Please sign in again.");
        });
    }

    protected override Window CreateWindow(IActivationState? activationState)
    {
        var window = new Window(_shell) { Title = AppInfo.Current.Name };
        // The native window doesn't exist yet during theme.Initialize, so set the system bar icons once it does.
        window.Created += (_, _) => _theme.ApplySystemBars();
        return window;
    }
}
