namespace AppTemplate.Services;

/// <summary>
/// Keeps the OS system bars readable on top of the app's theme.
/// Android draws the app edge-to-edge (API 35+), so the status/navigation bar ICONS must be dark on the light
/// theme and light on the dark theme. iOS / Mac Catalyst follow the window's interface style on their own
/// (MAUI sets it from <c>UserAppTheme</c>). Windows: nothing yet (title text stays OS-themed, memory.md Known issues).
/// Called by <see cref="ThemeService"/> whenever the effective theme changes and once the window exists.
/// </summary>
public static class SystemBars
{
    public static void Apply(bool darkTheme)
    {
#if ANDROID
        var window = Platform.CurrentActivity?.Window;
        if (window is null) return; // too early; ThemeService calls again when the window is created
        var controller = AndroidX.Core.View.WindowCompat.GetInsetsController(window, window.DecorView);
        if (controller is null) return;
        controller.AppearanceLightStatusBars = !darkTheme;
        controller.AppearanceLightNavigationBars = !darkTheme;
#endif
    }
}
