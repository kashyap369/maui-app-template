using AppTemplate.Components.Organisms.Overlays;

namespace AppTemplate.Services;

public interface IDialogService
{
    Task AlertAsync(string title, string message, string ok = "OK");

    /// <summary>True when the user accepted. <paramref name="destructive"/> styles the accept button as Danger.</summary>
    Task<bool> ConfirmAsync(string title, string message, string accept = "Confirm", string cancel = "Cancel", bool destructive = false);

    /// <summary>The chosen option, or null for cancel.</summary>
    Task<string?> ActionSheetAsync(string title, string cancel, params string[] options);
}

/// <summary>
/// Dialogs in the kit look: <see cref="ConfirmSheet"/> / <see cref="ActionSheet"/> on pages built on ScreenLayout or
/// AuthLayout (added for the call, removed after). Other pages fall back to the native alert / action sheet.
/// </summary>
public sealed class DialogService : IDialogService
{
    private static Page Page => Shell.Current?.CurrentPage ?? Application.Current!.Windows[0].Page!;

    public Task AlertAsync(string title, string message, string ok = "OK") =>
        MainThread.InvokeOnMainThreadAsync(async () =>
        {
            if (OverlayLocator.Current() is { } host)
                await ShowSheet(host, new ConfirmSheet { Title = title, Message = message, AcceptText = ok, CancelText = null }, s => s.ShowAsync());
            else
                await Page.DisplayAlertAsync(title, message, ok);
        });

    public Task<bool> ConfirmAsync(string title, string message, string accept = "Confirm", string cancel = "Cancel", bool destructive = false) =>
        MainThread.InvokeOnMainThreadAsync(() => OverlayLocator.Current() is { } host
            ? ShowSheet(host, new ConfirmSheet { Title = title, Message = message, AcceptText = accept, CancelText = cancel, IsDestructive = destructive }, s => s.ShowAsync())
            : Page.DisplayAlertAsync(title, message, accept, cancel));

    public Task<string?> ActionSheetAsync(string title, string cancel, params string[] options) =>
        MainThread.InvokeOnMainThreadAsync(async () =>
        {
            if (OverlayLocator.Current() is { } host)
            {
                var sheet = new ActionSheet { Title = title, CancelText = cancel, Items = options.Select(o => new ActionSheetItem(o)).ToList() };
                return await ShowSheet(host, sheet, s => s.ShowAsync());
            }
            var choice = await Page.DisplayActionSheetAsync(title, cancel, null, options);
            return choice == cancel ? null : choice;
        });

    private static async Task<T> ShowSheet<TSheet, T>(Layouts.IOverlayHost host, TSheet sheet, Func<TSheet, Task<T>> show) where TSheet : View
    {
        host.AddOverlay(sheet);
        try
        {
            // Let the sheet measure once so it slides in from its real height.
            await Task.Yield();
            return await show(sheet);
        }
        finally
        {
            host.RemoveOverlay(sheet);
        }
    }
}
