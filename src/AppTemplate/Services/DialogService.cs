namespace AppTemplate.Services;

/// <summary>Native alerts / confirms / action sheets, callable from ViewModels.</summary>
public interface IDialogService
{
    Task AlertAsync(string title, string message, string ok = "OK");
    Task<bool> ConfirmAsync(string title, string message, string accept = "Confirm", string cancel = "Cancel");
    Task<string?> ActionSheetAsync(string title, string cancel, params string[] options);
}

public sealed class DialogService : IDialogService
{
    private static Page Page => Shell.Current?.CurrentPage ?? Application.Current!.Windows[0].Page!;

    public Task AlertAsync(string title, string message, string ok = "OK") =>
        MainThread.InvokeOnMainThreadAsync(() => Page.DisplayAlertAsync(title, message, ok));

    public Task<bool> ConfirmAsync(string title, string message, string accept = "Confirm", string cancel = "Cancel") =>
        MainThread.InvokeOnMainThreadAsync(() => Page.DisplayAlertAsync(title, message, accept, cancel));

    public async Task<string?> ActionSheetAsync(string title, string cancel, params string[] options)
    {
        var choice = await MainThread.InvokeOnMainThreadAsync(() => Page.DisplayActionSheetAsync(title, cancel, null, options));
        return choice == cancel ? null : choice;
    }
}
