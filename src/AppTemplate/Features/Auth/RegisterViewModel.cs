using AppTemplate.Areas;
using AppTemplate.Common;
using AppTemplate.Core.Features.Auth;
using AppTemplate.Core.Resources;
using AppTemplate.Core.Validation;
using AppTemplate.Services;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace AppTemplate.Features.Auth;

/// <summary>Create an account, then enter the user's area like a sign-in does (a new account has no role: member area).</summary>
public sealed partial class RegisterViewModel(
    AuthFacade auth, INavigationService navigation, IAreaNavigator areas, DeepLinkService deepLinks) : ViewModelBase
{
    [ObservableProperty]
    public partial string Name { get; set; } = string.Empty;

    [ObservableProperty]
    public partial string Email { get; set; } = string.Empty;

    [ObservableProperty]
    public partial string Password { get; set; } = string.Empty;

    [ObservableProperty]
    public partial string? NameError { get; set; }

    [ObservableProperty]
    public partial string? EmailError { get; set; }

    [ObservableProperty]
    public partial string? PasswordError { get; set; }

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(HasFormError))]
    public partial string? FormError { get; set; }

    public bool HasFormError => !string.IsNullOrEmpty(FormError);

    partial void OnNameChanged(string value) => NameError = null;
    partial void OnEmailChanged(string value) => EmailError = null;
    partial void OnPasswordChanged(string value) => PasswordError = null;

    [RelayCommand]
    private async Task RegisterAsync()
    {
        FormError = null;
        NameError = Validate.Required(Name, Strings.Register_Name);
        EmailError = Validate.First(Validate.Required(Email, Strings.Login_Email), Validate.Email(Email));
        PasswordError = Validate.First(Validate.Required(Password, Strings.Login_Password), Validate.MinLength(Password, 4, Strings.Login_Password));
        if (!Validate.AllValid(NameError, EmailError, PasswordError)) return;

        IsBusy = true;
        try
        {
            var error = await auth.RegisterAsync(Name, Email, Password);
            if (error is null)
            {
                Password = string.Empty;
                await areas.EnterAsync();
                await deepLinks.OpenPendingAsync();
                return;
            }

            NameError = error.For("displayName");
            EmailError = error.For("email");
            PasswordError = error.For("password");
            if (NameError is null && EmailError is null && PasswordError is null) FormError = error.Message;
        }
        finally
        {
            IsBusy = false;
        }
    }

    [RelayCommand]
    private Task SignInAsync() => navigation.GoToRootAsync(Routes.Login);

    [RelayCommand]
    private Task BrowseAsync() => navigation.GoToRootAsync(Routes.Landing);
}
