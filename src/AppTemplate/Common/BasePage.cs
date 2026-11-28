using System.Diagnostics;

namespace AppTemplate.Common;

/// <summary>
/// Base for every page. Hides the native nav bar (ScreenLayout draws a consistent header)
/// and forwards lifecycle to the ViewModel so pages need no code-behind logic.
/// </summary>
public abstract class BasePage : ContentPage
{
    protected BasePage()
    {
        Shell.SetNavBarIsVisible(this, false);
#if WINDOWS
        // Windows still drew Shell's back arrow in the title bar next to AppHeader's own (memory.md G17).
        // Windows only: on iOS hiding it would also disable the swipe-back gesture.
        Shell.SetBackButtonBehavior(this, new BackButtonBehavior { IsVisible = false });
#endif
    }

    protected ViewModelBase? ViewModel => BindingContext as ViewModelBase;

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        if (ViewModel is null) return;
        try
        {
            await ViewModel.OnAppearingAsync();
        }
        catch (Exception ex)
        {
            // async void must never throw: log and keep the app alive.
            Debug.WriteLine($"[{GetType().Name}] OnAppearingAsync failed: {ex}");
        }
    }

    protected override void OnDisappearing()
    {
        base.OnDisappearing();
        ViewModel?.OnDisappearing();
    }
}
