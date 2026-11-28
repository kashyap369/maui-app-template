using CommunityToolkit.Maui.Alerts;
using CommunityToolkit.Maui.Core;

namespace AppTemplate.Services;

/// <summary>Short, non-blocking feedback ("Saved", "Copied"). Use dialogs only when the user must decide.</summary>
public interface IToastService
{
    Task ShowAsync(string message, bool longDuration = false);
}

public sealed class ToastService : IToastService
{
    public Task ShowAsync(string message, bool longDuration = false) =>
        MainThread.InvokeOnMainThreadAsync(async () =>
        {
            try
            {
                var toast = Toast.Make(message, longDuration ? ToastDuration.Long : ToastDuration.Short, 15);
                await toast.Show();
            }
            catch (Exception ex)
            {
                // Some desktop setups (e.g. unpackaged Windows without notification rights) cannot show toasts.
                System.Diagnostics.Debug.WriteLine($"[Toast] {message} ({ex.Message})");
            }
        });
}
