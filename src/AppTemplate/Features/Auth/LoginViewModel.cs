using AppTemplate.Areas;
using AppTemplate.Common;
using AppTemplate.Core.Diagnostics;
using AppTemplate.Core.Features.Auth;
using AppTemplate.Core.Resources;
using AppTemplate.Core.Validation;
using AppTemplate.Services;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace AppTemplate.Features.Auth;

/// <summary>
/// Page state for the login screen: field values, field errors, and the sign-in command.
/// Rules come from Core <see cref="Validate"/>; the work is delegated to <see cref="AuthFacade"/>.
/// </summary>
public sealed partial class LoginViewModel(
    AuthFacade auth, INavigationService navigation, IAreaNavigator areas, IDialogService dialogs, IAnalytics analytics,
    DeepLinkService deepLinks) : ViewModelBase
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
        EmailError = Validate.First(Validate.Required(Email, Strings.Login_Email), Validate.Email(Email));
        PasswordError = Validate.First(Validate.Required(Password, Strings.Login_Password), Validate.MinLength(Password, 4, Strings.Login_Password));
        if (!Validate.AllValid(EmailError, PasswordError)) return;

        IsBusy = true;
        try
        {
            var error = await auth.LoginAsync(Email, Password);
            if (error is null)
            {
                analytics.Track(AnalyticsEvents.LoginSucceeded);
                Password = string.Empty; // never keep secrets in memory longer than needed
                await areas.EnterAsync(); // the user's area (by role), plus the page that asked for sign-in
                await deepLinks.OpenPendingAsync(); // the link that was waiting for sign-in
                return;
            }

            // The error KIND only - never the email or the server message (personal data, see IAnalytics).
            analytics.Track(AnalyticsEvents.LoginFailed, new Dictionary<string, string> { ["kind"] = error.Kind.ToString() });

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
    private Task BrowseWithoutSignInAsync() => navigation.GoToRootAsync(Routes.Landing);

    [RelayCommand]
    private Task RegisterAsync() => navigation.GoToRootAsync(Routes.Register);

    [RelayCommand]
    private Task ForgotPasswordAsync() =>
        dialogs.AlertAsync(Strings.Login_ForgotPasswordTitle, Strings.Login_ForgotPasswordMessage);
}
