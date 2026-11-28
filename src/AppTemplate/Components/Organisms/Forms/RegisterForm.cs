using System.Windows.Input;
using AppTemplate.Animations;
using AppTemplate.Components.Atoms.Buttons;
using AppTemplate.Components.Atoms.Iconography;
using AppTemplate.Components.Atoms.Inputs;
using AppTemplate.Components.Atoms.Typography;
using AppTemplate.Components.Molecules.Feedback;
using AppTemplate.Components.Molecules.Forms;

namespace AppTemplate.Components.Organisms.Forms;

/// <summary>
/// ORGANISM - sign-up form: name, email, password, confirm password, terms checkbox, submit.
/// Dumb like LoginForm: values/errors in, commands out; the ViewModel owns validation.
/// <code>
/// &lt;ui:RegisterForm FullName="{Binding Name}" Email="{Binding Email}" Password="{Binding Password}"
///                  ConfirmPassword="{Binding Confirm}" AcceptTerms="{Binding AcceptTerms}"
///                  EmailError="{Binding EmailError}" ... IsBusy="{Binding IsBusy}"
///                  SubmitCommand="{Binding RegisterCommand}" TermsCommand="{Binding OpenTermsCommand}" /&gt;
/// </code>
/// Customization: SubmitText · TermsText · ShowConfirmPassword · ShowTerms · ButtonColor.
/// </summary>
public class RegisterForm : ContentView
{
    public static readonly BindableProperty FullNameProperty = TwoWay(nameof(FullName), (f, v) => f._name.Text = v);
    public static readonly BindableProperty EmailProperty = TwoWay(nameof(Email), (f, v) => f._email.Text = v);
    public static readonly BindableProperty PasswordProperty = TwoWay(nameof(Password), (f, v) => f._password.Text = v);
    public static readonly BindableProperty ConfirmPasswordProperty = TwoWay(nameof(ConfirmPassword), (f, v) => f._confirm.Text = v);

    public static readonly BindableProperty FullNameErrorProperty = Error(nameof(FullNameError), (f, v) => f._name.Error = v);
    public static readonly BindableProperty EmailErrorProperty = Error(nameof(EmailError), (f, v) => f._email.Error = v);
    public static readonly BindableProperty PasswordErrorProperty = Error(nameof(PasswordError), (f, v) => f._password.Error = v);
    public static readonly BindableProperty ConfirmPasswordErrorProperty = Error(nameof(ConfirmPasswordError), (f, v) => f._confirm.Error = v);
    public static readonly BindableProperty TermsErrorProperty = Error(nameof(TermsError), (f, v) => { f._termsError.Text = v; f._termsError.IsVisible = !string.IsNullOrEmpty(v); f._terms.IsInvalid = !string.IsNullOrEmpty(v); });

    public static readonly BindableProperty FormErrorProperty = BindableProperty.Create(
        nameof(FormError), typeof(string), typeof(RegisterForm), null,
        propertyChanged: async (b, o, n) =>
        {
            var self = (RegisterForm)b;
            self._alert.Message = (string?)n;
            if (!string.IsNullOrEmpty((string?)n) && n != o) await self._root.ShakeAsync();
        });

    public static readonly BindableProperty AcceptTermsProperty = BindableProperty.Create(
        nameof(AcceptTerms), typeof(bool), typeof(RegisterForm), false, BindingMode.TwoWay,
        propertyChanged: (b, _, n) => ((RegisterForm)b)._terms.IsChecked = (bool)n);

    public static readonly BindableProperty IsBusyProperty = BindableProperty.Create(
        nameof(IsBusy), typeof(bool), typeof(RegisterForm), false,
        propertyChanged: (b, _, n) => ((RegisterForm)b)._submit.IsLoading = (bool)n);

    public static readonly BindableProperty SubmitTextProperty = BindableProperty.Create(
        nameof(SubmitText), typeof(string), typeof(RegisterForm), "Create account",
        propertyChanged: (b, _, n) => ((RegisterForm)b)._submit.Text = (string)n);

    public static readonly BindableProperty TermsTextProperty = BindableProperty.Create(
        nameof(TermsText), typeof(string), typeof(RegisterForm), "I agree to the Terms and Privacy Policy",
        propertyChanged: (b, _, n) => ((RegisterForm)b)._terms.Text = (string)n);

    public static readonly BindableProperty ShowConfirmPasswordProperty = BindableProperty.Create(
        nameof(ShowConfirmPassword), typeof(bool), typeof(RegisterForm), true,
        propertyChanged: (b, _, n) => ((RegisterForm)b)._confirm.IsVisible = (bool)n);

    public static readonly BindableProperty ShowTermsProperty = BindableProperty.Create(
        nameof(ShowTerms), typeof(bool), typeof(RegisterForm), true,
        propertyChanged: (b, _, n) => { var s = (RegisterForm)b; s._terms.IsVisible = s._termsLink.IsVisible = (bool)n; });

    public static readonly BindableProperty ButtonColorProperty = BindableProperty.Create(
        nameof(ButtonColor), typeof(Color), typeof(RegisterForm), null,
        propertyChanged: (b, _, n) => ((RegisterForm)b)._submit.ButtonColor = (Color?)n);

    public static readonly BindableProperty SubmitCommandProperty = BindableProperty.Create(
        nameof(SubmitCommand), typeof(ICommand), typeof(RegisterForm), null,
        propertyChanged: (b, _, n) => ((RegisterForm)b)._submit.Command = (ICommand?)n);

    public static readonly BindableProperty TermsCommandProperty = BindableProperty.Create(
        nameof(TermsCommand), typeof(ICommand), typeof(RegisterForm), null,
        propertyChanged: (b, _, n) => { var s = (RegisterForm)b; s._termsLink.Command = (ICommand?)n; s._termsLink.IsVisible = n is not null && s.ShowTerms; });

    private readonly VerticalStackLayout _root = new() { Spacing = 16 };
    private readonly InlineAlert _alert = new() { Tone = Tone.Danger };
    private readonly FormField _name = new() { Title = "Full name", LeadingIcon = Icons.User, Placeholder = "Alex Morgan", ReturnType = ReturnType.Next };
    private readonly FormField _email = new() { Title = "Email", LeadingIcon = Icons.Mail, Placeholder = "you@example.com", Keyboard = Keyboard.Email, ReturnType = ReturnType.Next };
    private readonly PasswordField _password = new() { Title = "Password", Hint = "At least 8 characters", ReturnType = ReturnType.Next };
    private readonly PasswordField _confirm = new() { Title = "Confirm password", Placeholder = "Repeat your password" };
    private readonly AppCheckBox _terms = new() { Text = "I agree to the Terms and Privacy Policy", FontSize = 14 };
    private readonly Label _termsError = new() { IsVisible = false };
    private readonly AppLink _termsLink = new() { Text = "Read the terms", IsVisible = false, FontSize = 14 };
    private readonly AppButton _submit = new() { Text = "Create account", Size = ControlSize.Lg };

    public RegisterForm()
    {
        _termsError.SetDynamicResource(StyleProperty, "TextError");
        Link(_name, v => FullName = v);
        Link(_email, v => Email = v);
        _password.PropertyChanged += (_, e) => { if (e.PropertyName == nameof(PasswordField.Text)) Password = _password.Text; };
        _confirm.PropertyChanged += (_, e) => { if (e.PropertyName == nameof(PasswordField.Text)) ConfirmPassword = _confirm.Text; };
        _terms.CheckedChanged += (_, e) => AcceptTerms = e.Value;
        _name.Completed += (_, _) => _email.Focus();
        _email.Completed += (_, _) => _password.Focus();

        foreach (var v in new View[] { _alert, _name, _email, _password, _confirm, new VerticalStackLayout { Spacing = 0, Children = { _terms, _termsError, _termsLink } }, _submit })
            _root.Add(v);
        Content = _root;
    }

    public string FullName { get => (string)GetValue(FullNameProperty); set => SetValue(FullNameProperty, value); }
    public string Email { get => (string)GetValue(EmailProperty); set => SetValue(EmailProperty, value); }
    public string Password { get => (string)GetValue(PasswordProperty); set => SetValue(PasswordProperty, value); }
    public string ConfirmPassword { get => (string)GetValue(ConfirmPasswordProperty); set => SetValue(ConfirmPasswordProperty, value); }
    public string? FullNameError { get => (string?)GetValue(FullNameErrorProperty); set => SetValue(FullNameErrorProperty, value); }
    public string? EmailError { get => (string?)GetValue(EmailErrorProperty); set => SetValue(EmailErrorProperty, value); }
    public string? PasswordError { get => (string?)GetValue(PasswordErrorProperty); set => SetValue(PasswordErrorProperty, value); }
    public string? ConfirmPasswordError { get => (string?)GetValue(ConfirmPasswordErrorProperty); set => SetValue(ConfirmPasswordErrorProperty, value); }
    public string? TermsError { get => (string?)GetValue(TermsErrorProperty); set => SetValue(TermsErrorProperty, value); }
    public string? FormError { get => (string?)GetValue(FormErrorProperty); set => SetValue(FormErrorProperty, value); }
    public bool AcceptTerms { get => (bool)GetValue(AcceptTermsProperty); set => SetValue(AcceptTermsProperty, value); }
    public bool IsBusy { get => (bool)GetValue(IsBusyProperty); set => SetValue(IsBusyProperty, value); }
    public string SubmitText { get => (string)GetValue(SubmitTextProperty); set => SetValue(SubmitTextProperty, value); }
    public string TermsText { get => (string)GetValue(TermsTextProperty); set => SetValue(TermsTextProperty, value); }
    public bool ShowConfirmPassword { get => (bool)GetValue(ShowConfirmPasswordProperty); set => SetValue(ShowConfirmPasswordProperty, value); }
    public bool ShowTerms { get => (bool)GetValue(ShowTermsProperty); set => SetValue(ShowTermsProperty, value); }
    public Color? ButtonColor { get => (Color?)GetValue(ButtonColorProperty); set => SetValue(ButtonColorProperty, value); }
    public ICommand? SubmitCommand { get => (ICommand?)GetValue(SubmitCommandProperty); set => SetValue(SubmitCommandProperty, value); }
    public ICommand? TermsCommand { get => (ICommand?)GetValue(TermsCommandProperty); set => SetValue(TermsCommandProperty, value); }

    private static BindableProperty TwoWay(string name, Action<RegisterForm, string> push) =>
        BindableProperty.Create(name, typeof(string), typeof(RegisterForm), string.Empty, BindingMode.TwoWay,
            propertyChanged: (b, _, n) => push((RegisterForm)b, (string)n));

    private static BindableProperty Error(string name, Action<RegisterForm, string?> push) =>
        BindableProperty.Create(name, typeof(string), typeof(RegisterForm), null,
            propertyChanged: (b, _, n) => push((RegisterForm)b, (string?)n));

    private static void Link(FormField field, Action<string> setter) =>
        field.PropertyChanged += (_, e) => { if (e.PropertyName == nameof(FormField.Text)) setter(field.Text); };
}
