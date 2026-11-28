using AppTemplate.Common;
using AppTemplate.Core.Features.Auth;
using AppTemplate.Core.Validation;
using AppTemplate.Services;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace AppTemplate.Features.Auth;

/// <summary>
/// Page state for the login screen: field values, field errors, and the sign-in command.
/// Rules come from Core <see cref="Validate"/>; the work is delegated to <see cref="AuthFacade"/>.
/// </summary>
public sealed partial class LoginViewModel(AuthFacade auth, INavigationService navigation, IDialogService dialogs) : ViewModelBase
{
    [ObservableProperty]
    public partial string Email { get; set; } = string.Empty;

    [ObservableProperty]
    public partial string Password { get; set; } = string.Empty;

    [ObservableProperty]
    public partial string? EmailError { get; set; }

    [ObservableProperty]
    public partial string? PasswordError { get; set; }

    [ObservableProperty]
    public partial string? FormError { get; set; }

    // Clear a field's error as soon as the user edits it (validate on submit, forgive on edit).
    partial void OnEmailChanged(string value) => EmailError = null;
    partial void OnPasswordChanged(string value) => PasswordError = null;

    [RelayCommand]
    private async Task LoginAsync()
    {
        FormError = null;
        EmailError = Validate.First(Validate.Required(Email, "Email"), Validate.Email(Email));
        PasswordError = Validate.First(Validate.Required(Password, "Password"), Validate.MinLength(Password, 4, "Password"));
        if (!Validate.AllValid(EmailError, PasswordError)) return;

        IsBusy = true;
        try
        {
            var error = await auth.LoginAsync(Email, Password);
            if (error is null)
            {
                Password = string.Empty; // never keep secrets in memory longer than needed
                await navigation.GoToRootAsync(Routes.Main);
                return;
            }

            // Map server field errors (ProblemDetails "errors") onto the fields; show the rest at form level.
            EmailError = error.For("email");
            PasswordError = error.For("password");
            if (EmailError is null && PasswordError is null) FormError = error.Message;
        }
        finally
        {
            IsBusy = false;
        }
    }

    [RelayCommand]
    private Task ForgotPasswordAsync() =>
        dialogs.AlertAsync("Forgot password", "Wire this to your API's reset-password endpoint (see docs/guide.md).");
}
