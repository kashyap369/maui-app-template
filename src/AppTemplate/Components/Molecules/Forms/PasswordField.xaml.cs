using System.Windows.Input;
using AppTemplate.Animations;
using AppTemplate.Components.Atoms.Iconography;

namespace AppTemplate.Components.Molecules.Forms;

/// <summary>
/// Customization: Size · CornerRadius · FieldColor · BorderColor · AccentColor (forwarded to AppEntry).
/// <code>&lt;ui:PasswordField Title="Password" Text="{Binding Password}" Error="{Binding PasswordError}" /&gt;</code>
/// </summary>
public partial class PasswordField : ContentView
{
    public static readonly BindableProperty TitleProperty = BindableProperty.Create(
        nameof(Title), typeof(string), typeof(PasswordField), null,
        propertyChanged: (b, _, n) =>
        {
            var self = (PasswordField)b;
            self.TitleLabel.Text = (string?)n;
            self.TitleLabel.IsVisible = !string.IsNullOrEmpty((string?)n);
            self.Input.Description = (string?)n;
        });

    public static readonly BindableProperty TextProperty = BindableProperty.Create(
        nameof(Text), typeof(string), typeof(PasswordField), string.Empty, BindingMode.TwoWay,
        propertyChanged: (b, _, n) => ((PasswordField)b).Input.Text = (string)n);

    public static readonly BindableProperty PlaceholderProperty = BindableProperty.Create(
        nameof(Placeholder), typeof(string), typeof(PasswordField), "Enter your password",
        propertyChanged: (b, _, n) => ((PasswordField)b).Input.Placeholder = (string)n);

    public static readonly BindableProperty ErrorProperty = BindableProperty.Create(
        nameof(Error), typeof(string), typeof(PasswordField), null,
        propertyChanged: (b, o, n) => ((PasswordField)b).UpdateMessages((string?)o, (string?)n));

    public static readonly BindableProperty HintProperty = BindableProperty.Create(
        nameof(Hint), typeof(string), typeof(PasswordField), null,
        propertyChanged: (b, _, _) => ((PasswordField)b).UpdateMessages(((PasswordField)b).Error, ((PasswordField)b).Error));

    public static readonly BindableProperty ReturnTypeProperty = BindableProperty.Create(
        nameof(ReturnType), typeof(ReturnType), typeof(PasswordField), ReturnType.Done,
        propertyChanged: (b, _, n) => ((PasswordField)b).Input.ReturnType = (ReturnType)n);

    public static readonly BindableProperty ReturnCommandProperty = BindableProperty.Create(
        nameof(ReturnCommand), typeof(ICommand), typeof(PasswordField), null,
        propertyChanged: (b, _, n) => ((PasswordField)b).Input.ReturnCommand = (ICommand?)n);

    private bool _revealed;

    // ── Customization (passed to the inner AppEntry) ──
    public static readonly BindableProperty SizeProperty = BindableProperty.Create(
        nameof(Size), typeof(ControlSize), typeof(PasswordField), ControlSize.Md,
        propertyChanged: (b, _, n) => ((PasswordField)b).Input.Size = (ControlSize)n);

    public static readonly BindableProperty CornerRadiusProperty = BindableProperty.Create(
        nameof(CornerRadius), typeof(double), typeof(PasswordField), 12d,
        propertyChanged: (b, _, n) => ((PasswordField)b).Input.CornerRadius = (double)n);

    public static readonly BindableProperty FieldColorProperty = BindableProperty.Create(
        nameof(FieldColor), typeof(Color), typeof(PasswordField), null,
        propertyChanged: (b, _, n) => ((PasswordField)b).Input.FieldColor = (Color?)n);

    public static readonly BindableProperty BorderColorProperty = BindableProperty.Create(
        nameof(BorderColor), typeof(Color), typeof(PasswordField), null,
        propertyChanged: (b, _, n) => ((PasswordField)b).Input.BorderColor = (Color?)n);

    public static readonly BindableProperty AccentColorProperty = BindableProperty.Create(
        nameof(AccentColor), typeof(Color), typeof(PasswordField), null,
        propertyChanged: (b, _, n) => ((PasswordField)b).Input.AccentColor = (Color?)n);

    public ControlSize Size { get => (ControlSize)GetValue(SizeProperty); set => SetValue(SizeProperty, value); }
    public double CornerRadius { get => (double)GetValue(CornerRadiusProperty); set => SetValue(CornerRadiusProperty, value); }
    public Color? FieldColor { get => (Color?)GetValue(FieldColorProperty); set => SetValue(FieldColorProperty, value); }
    public Color? BorderColor { get => (Color?)GetValue(BorderColorProperty); set => SetValue(BorderColorProperty, value); }
    public Color? AccentColor { get => (Color?)GetValue(AccentColorProperty); set => SetValue(AccentColorProperty, value); }

    public PasswordField()
    {
        InitializeComponent();
        Input.Placeholder = Placeholder;
        Input.ReturnType = ReturnType;
        Input.TextChanged += (_, e) => Text = e.NewTextValue;
        Input.TrailingIconTapped += (_, _) => ToggleReveal();
    }

    public string? Title { get => (string?)GetValue(TitleProperty); set => SetValue(TitleProperty, value); }
    public string Text { get => (string)GetValue(TextProperty); set => SetValue(TextProperty, value); }
    public string Placeholder { get => (string)GetValue(PlaceholderProperty); set => SetValue(PlaceholderProperty, value); }
    public string? Error { get => (string?)GetValue(ErrorProperty); set => SetValue(ErrorProperty, value); }
    public string? Hint { get => (string?)GetValue(HintProperty); set => SetValue(HintProperty, value); }
    public ReturnType ReturnType { get => (ReturnType)GetValue(ReturnTypeProperty); set => SetValue(ReturnTypeProperty, value); }
    public ICommand? ReturnCommand { get => (ICommand?)GetValue(ReturnCommandProperty); set => SetValue(ReturnCommandProperty, value); }

    public new bool Focus() => Input.Focus();

    private void ToggleReveal()
    {
        _revealed = !_revealed;
        Input.IsPassword = !_revealed;
        Input.TrailingIcon = _revealed ? Icons.EyeOff : Icons.Eye;
        Input.TrailingIconDescription = _revealed ? "Hide password" : "Show password";
    }

    private void UpdateMessages(string? oldError, string? newError)
    {
        var hasError = !string.IsNullOrEmpty(newError);
        Input.IsInvalid = hasError;
        ErrorLabel.Text = newError;
        ErrorLabel.IsVisible = hasError;
        HintLabel.Text = Hint;
        HintLabel.IsVisible = !hasError && !string.IsNullOrEmpty(Hint);
        if (hasError && string.IsNullOrEmpty(oldError))
        {
            _ = ErrorLabel.FadeInAsync(Motion.Fast);
            SemanticScreenReader.Announce(newError!);
        }
    }
}
