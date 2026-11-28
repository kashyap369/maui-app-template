using System.Windows.Input;
using AppTemplate.Animations;

namespace AppTemplate.Components.Organisms.Forms;

/// <summary>
/// <code>
/// &lt;ui:LoginForm Email="{Binding Email}" Password="{Binding Password}"
///               EmailError="{Binding EmailError}" PasswordError="{Binding PasswordError}"
///               FormError="{Binding FormError}" IsBusy="{Binding IsBusy}"
///               SubmitCommand="{Binding LoginCommand}" ForgotPasswordCommand="{Binding ForgotPasswordCommand}" /&gt;
/// </code>
/// Texts (translate from the page): SubmitText · EmailLabel · PasswordLabel · ForgotPasswordText.
/// </summary>
public partial class LoginForm : ContentView
{
    public static readonly BindableProperty EmailProperty = BindableProperty.Create(
        nameof(Email), typeof(string), typeof(LoginForm), string.Empty, BindingMode.TwoWay,
        propertyChanged: (b, _, n) => ((LoginForm)b).EmailField.Text = (string)n);

    public static readonly BindableProperty PasswordProperty = BindableProperty.Create(
        nameof(Password), typeof(string), typeof(LoginForm), string.Empty, BindingMode.TwoWay,
        propertyChanged: (b, _, n) => ((LoginForm)b).PasswordInput.Text = (string)n);

    public static readonly BindableProperty EmailErrorProperty = BindableProperty.Create(
        nameof(EmailError), typeof(string), typeof(LoginForm), null,
        propertyChanged: (b, _, n) => ((LoginForm)b).EmailField.Error = (string?)n);

    public static readonly BindableProperty PasswordErrorProperty = BindableProperty.Create(
        nameof(PasswordError), typeof(string), typeof(LoginForm), null,
        propertyChanged: (b, _, n) => ((LoginForm)b).PasswordInput.Error = (string?)n);

    public static readonly BindableProperty FormErrorProperty = BindableProperty.Create(
        nameof(FormError), typeof(string), typeof(LoginForm), null,
        propertyChanged: (b, o, n) => ((LoginForm)b).OnFormErrorChanged((string?)o, (string?)n));

    public static readonly BindableProperty IsBusyProperty = BindableProperty.Create(
        nameof(IsBusy), typeof(bool), typeof(LoginForm), false,
        propertyChanged: (b, _, n) => ((LoginForm)b).SubmitButton.IsLoading = (bool)n);

    public static readonly BindableProperty SubmitTextProperty = BindableProperty.Create(
        nameof(SubmitText), typeof(string), typeof(LoginForm), "Sign in",
        propertyChanged: (b, _, n) => ((LoginForm)b).SubmitButton.Text = (string)n);

    // Visible texts: English defaults, so the kit works untranslated; pages pass {x:Static res:Strings.*}.
    public static readonly BindableProperty EmailLabelProperty = BindableProperty.Create(
        nameof(EmailLabel), typeof(string), typeof(LoginForm), "Email",
        propertyChanged: (b, _, n) => ((LoginForm)b).EmailField.Title = (string)n);

    public static readonly BindableProperty PasswordLabelProperty = BindableProperty.Create(
        nameof(PasswordLabel), typeof(string), typeof(LoginForm), "Password",
        propertyChanged: (b, _, n) => ((LoginForm)b).PasswordInput.Title = (string)n);

    public static readonly BindableProperty ForgotPasswordTextProperty = BindableProperty.Create(
        nameof(ForgotPasswordText), typeof(string), typeof(LoginForm), "Forgot password?",
        propertyChanged: (b, _, n) => ((LoginForm)b).ForgotLink.Text = (string)n);

    public static readonly BindableProperty SubmitCommandProperty = BindableProperty.Create(
        nameof(SubmitCommand), typeof(ICommand), typeof(LoginForm), null,
        propertyChanged: (b, _, n) =>
        {
            var self = (LoginForm)b;
            self.SubmitButton.Command = (ICommand?)n;
            self.PasswordInput.ReturnCommand = (ICommand?)n; // "Go" on the keyboard submits
        });

    public static readonly BindableProperty ForgotPasswordCommandProperty = BindableProperty.Create(
        nameof(ForgotPasswordCommand), typeof(ICommand), typeof(LoginForm), null,
        propertyChanged: (b, _, n) => ((LoginForm)b).ForgotLink.IsVisible = n is not null);

    public LoginForm()
    {
        InitializeComponent();
        ForgotLink.IsVisible = false;
        EmailField.PropertyChanged += (_, e) =>
        {
            if (e.PropertyName == nameof(Molecules.Forms.FormField.Text)) Email = EmailField.Text;
        };
        PasswordInput.PropertyChanged += (_, e) =>
        {
            if (e.PropertyName == nameof(Molecules.Forms.PasswordField.Text)) Password = PasswordInput.Text;
        };
        EmailField.Completed += (_, _) => PasswordInput.Focus(); // "Next" moves to password
    }

    public string Email { get => (string)GetValue(EmailProperty); set => SetValue(EmailProperty, value); }
    public string Password { get => (string)GetValue(PasswordProperty); set => SetValue(PasswordProperty, value); }
    public string? EmailError { get => (string?)GetValue(EmailErrorProperty); set => SetValue(EmailErrorProperty, value); }
    public string? PasswordError { get => (string?)GetValue(PasswordErrorProperty); set => SetValue(PasswordErrorProperty, value); }
    public string? FormError { get => (string?)GetValue(FormErrorProperty); set => SetValue(FormErrorProperty, value); }
    public bool IsBusy { get => (bool)GetValue(IsBusyProperty); set => SetValue(IsBusyProperty, value); }
    public string SubmitText { get => (string)GetValue(SubmitTextProperty); set => SetValue(SubmitTextProperty, value); }
    public string EmailLabel { get => (string)GetValue(EmailLabelProperty); set => SetValue(EmailLabelProperty, value); }
    public string PasswordLabel { get => (string)GetValue(PasswordLabelProperty); set => SetValue(PasswordLabelProperty, value); }
    public string ForgotPasswordText { get => (string)GetValue(ForgotPasswordTextProperty); set => SetValue(ForgotPasswordTextProperty, value); }
    public ICommand? SubmitCommand { get => (ICommand?)GetValue(SubmitCommandProperty); set => SetValue(SubmitCommandProperty, value); }
    public ICommand? ForgotPasswordCommand { get => (ICommand?)GetValue(ForgotPasswordCommandProperty); set => SetValue(ForgotPasswordCommandProperty, value); }

    private void OnForgotTapped(object? sender, TappedEventArgs e)
    {
        if (ForgotPasswordCommand?.CanExecute(null) == true) ForgotPasswordCommand.Execute(null);
    }

    private async void OnFormErrorChanged(string? oldValue, string? newValue)
    {
        FormAlert.Message = newValue;
        if (!string.IsNullOrEmpty(newValue) && newValue != oldValue)
            await Root.ShakeAsync(); // physical feedback that the attempt failed
    }
}
