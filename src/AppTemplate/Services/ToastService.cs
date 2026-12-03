using AppTemplate.Components;
using CommunityToolkit.Maui.Alerts;
using CommunityToolkit.Maui.Core;

namespace AppTemplate.Services;

/// <summary>Short, non-blocking messages ("Saved", "Order deleted · Undo").</summary>
public interface IToastService
{
    Task ShowAsync(string message, bool longDuration = false);

    /// <summary>A toast with a tone (icon) and an optional action, e.g. Undo.</summary>
    Task ShowAsync(string message, Tone tone, string? actionText = null, Action? action = null);
}

/// <summary>
/// Shows toasts in the page's in-app <see cref="Components.Organisms.Overlays.ToastHost"/> (ScreenLayout / AuthLayout
/// pages), so they look the same on every platform. Pages without one fall back to the CommunityToolkit native toast
/// (no tone or action there).
/// </summary>
public sealed class ToastService : IToastService
{
    public Task ShowAsync(string message, bool longDuration = false) =>
        Show(message, Tone.Neutral, null, null, longDuration ? TimeSpan.FromSeconds(5) : null);

    public Task ShowAsync(string message, Tone tone, string? actionText = null, Action? action = null) =>
        Show(message, tone, actionText, action, null);

    private static Task Show(string message, Tone tone, string? actionText, Action? action, TimeSpan? duration) =>
        MainThread.InvokeOnMainThreadAsync(async () =>
        {
            if (OverlayLocator.Current() is { } host)
            {
                // Don't make the caller wait for the toast to leave.
                _ = host.Toasts.ShowAsync(message, tone, actionText, action, duration);
                return;
            }
            try
            {
                var toast = Toast.Make(message, duration is null ? ToastDuration.Short : ToastDuration.Long, 15);
                await toast.Show();
            }
            catch (Exception ex)
            {
                // Some desktop setups (e.g. unpackaged Windows without notification rights) cannot show toasts.
                System.Diagnostics.Debug.WriteLine($"[Toast] {message} ({ex.Message})");
            }
        });
}
