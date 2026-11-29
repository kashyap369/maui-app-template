using AppTemplate.Core.Diagnostics;

namespace AppTemplate.Common;

/// <summary>
/// Base for every page. Hides the native nav bar (ScreenLayout draws a consistent header),
/// forwards lifecycle to the ViewModel so pages need no code-behind logic, and reports each
/// appearance to <see cref="IAnalytics"/> (screen tracking for free).
/// </summary>
public abstract class BasePage : ContentPage
{
    protected BasePage()
    {
#if DEBUG || PERF_BASELINE
        // "[perf] GalleryAtoms ready in 412 ms": from page construction (before InitializeComponent) to the first
        // Loaded = inflate + handlers + first layout. Logcat tag DOTNET on Android. docs/performance.md §11.
        var clock = System.Diagnostics.Stopwatch.StartNew();
        void OnFirstLoaded(object? s, EventArgs e)
        {
            Loaded -= OnFirstLoaded;
            Console.WriteLine($"[perf] {ScreenName} ready in {clock.ElapsedMilliseconds} ms");
        }
        Loaded += OnFirstLoaded;
#endif
        Shell.SetNavBarIsVisible(this, false);
#if WINDOWS
        // Windows still drew Shell's back arrow in the title bar next to AppHeader's own (memory.md G17).
        // Windows only: on iOS hiding it would also disable the swipe-back gesture.
        Shell.SetBackButtonBehavior(this, new BackButtonBehavior { IsVisible = false });
#endif
    }

    protected ViewModelBase? ViewModel => BindingContext as ViewModelBase;

    /// <summary>Name sent to analytics. Default: class name without "Page" (LoginPage → "Login"). Override to rename.</summary>
    protected virtual string ScreenName => GetType().Name is var n && n.EndsWith("Page", StringComparison.Ordinal) ? n[..^4] : GetType().Name;

    // Pages are built by DI but take only their ViewModel; shared services come from the app's container.
    private IServiceProvider? Services => Handler?.MauiContext?.Services ?? IPlatformApplication.Current?.Services;

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        try
        {
            Services?.GetService<IAnalytics>()?.Screen(ScreenName);
            if (ViewModel is not null) await ViewModel.OnAppearingAsync();
        }
        catch (Exception ex)
        {
            // async void must never throw: report and keep the app alive.
            var reporter = Services?.GetService<ICrashReporter>();
            if (reporter is not null) reporter.Report(ex, $"{GetType().Name}.OnAppearing");
            else System.Diagnostics.Debug.WriteLine($"[{GetType().Name}] OnAppearingAsync failed: {ex}");
        }
    }

    protected override void OnDisappearing()
    {
        base.OnDisappearing();
        ViewModel?.OnDisappearing();
    }
}
