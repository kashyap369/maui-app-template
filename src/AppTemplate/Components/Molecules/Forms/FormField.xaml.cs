using System.Windows.Input;
using AppTemplate.Animations;

namespace AppTemplate.Components.Molecules.Forms;

/// <summary>
/// Customization: Size · CornerRadius · FieldColor · BorderColor · AccentColor (forwarded to AppEntry).
/// <code>
/// &lt;ui:FormField Title="Email" Text="{Binding Email}" Error="{Binding EmailError}"
///               Placeholder="you@example.com" LeadingIcon="{x:Static ui:Icons.Mail}" Keyboard="Email" /&gt;
/// </code>
/// </summary>
public partial class FormField : ContentView
{
    public static readonly BindableProperty TitleProperty = BindableProperty.Create(
        nameof(Title), typeof(string), typeof(FormField), null,
        propertyChanged: (b, _, _) => ((FormField)b).UpdateTitle());

    public static readonly BindableProperty IsRequiredProperty = BindableProperty.Create(
        nameof(IsRequired), typeof(bool), typeof(FormField), false,
        propertyChanged: (b, _, _) => ((FormField)b).UpdateTitle());

    public static readonly BindableProperty TextProperty = BindableProperty.Create(
        nameof(Text), typeof(string), typeof(FormField), string.Empty, BindingMode.TwoWay,
        propertyChanged: (b, _, n) => ((FormField)b).Input.Text = (string)n);

    public static readonly BindableProperty PlaceholderProperty = BindableProperty.Create(
        nameof(Placeholder), typeof(string), typeof(FormField), string.Empty,
        propertyChanged: (b, _, n) => ((FormField)b).Input.Placeholder = (string)n);

    public static readonly BindableProperty LeadingIconProperty = BindableProperty.Create(
        nameof(LeadingIcon), typeof(string), typeof(FormField), null,
        propertyChanged: (b, _, n) => ((FormField)b).Input.LeadingIcon = (string?)n);

    public static readonly BindableProperty KeyboardProperty = BindableProperty.Create(
        nameof(Keyboard), typeof(Keyboard), typeof(FormField), Keyboard.Default,
        propertyChanged: (b, _, n) => ((FormField)b).Input.Keyboard = (Keyboard)n);

    public static readonly BindableProperty ReturnTypeProperty = BindableProperty.Create(
        nameof(ReturnType), typeof(ReturnType), typeof(FormField), ReturnType.Default,
        propertyChanged: (b, _, n) => ((FormField)b).Input.ReturnType = (ReturnType)n);

    public static readonly BindableProperty ReturnCommandProperty = BindableProperty.Create(
        nameof(ReturnCommand), typeof(ICommand), typeof(FormField), null,
        propertyChanged: (b, _, n) => ((FormField)b).Input.ReturnCommand = (ICommand?)n);

    public static readonly BindableProperty MaxLengthProperty = BindableProperty.Create(
        nameof(MaxLength), typeof(int), typeof(FormField), int.MaxValue,
        propertyChanged: (b, _, n) => ((FormField)b).Input.MaxLength = (int)n);

    public static readonly BindableProperty ErrorProperty = BindableProperty.Create(
        nameof(Error), typeof(string), typeof(FormField), null,
        propertyChanged: (b, o, n) => ((FormField)b).UpdateMessages((string?)o, (string?)n));

    public static readonly BindableProperty HintProperty = BindableProperty.Create(
        nameof(Hint), typeof(string), typeof(FormField), null,
        propertyChanged: (b, o, n) => ((FormField)b).UpdateMessages(((FormField)b).Error, ((FormField)b).Error));

    // ── Customization (passed to the inner AppEntry) ──
    public static readonly BindableProperty SizeProperty = BindableProperty.Create(
        nameof(Size), typeof(ControlSize), typeof(FormField), ControlSize.Md,
        propertyChanged: (b, _, n) => ((FormField)b).Input.Size = (ControlSize)n);

    public static readonly BindableProperty CornerRadiusProperty = BindableProperty.Create(
        nameof(CornerRadius), typeof(double), typeof(FormField), 12d,
        propertyChanged: (b, _, n) => ((FormField)b).Input.CornerRadius = (double)n);

    public static readonly BindableProperty FieldColorProperty = BindableProperty.Create(
        nameof(FieldColor), typeof(Color), typeof(FormField), null,
        propertyChanged: (b, _, n) => ((FormField)b).Input.FieldColor = (Color?)n);

    public static readonly BindableProperty BorderColorProperty = BindableProperty.Create(
        nameof(BorderColor), typeof(Color), typeof(FormField), null,
        propertyChanged: (b, _, n) => ((FormField)b).Input.BorderColor = (Color?)n);

    public static readonly BindableProperty AccentColorProperty = BindableProperty.Create(
        nameof(AccentColor), typeof(Color), typeof(FormField), null,
        propertyChanged: (b, _, n) => ((FormField)b).Input.AccentColor = (Color?)n);

    public ControlSize Size { get => (ControlSize)GetValue(SizeProperty); set => SetValue(SizeProperty, value); }
    public double CornerRadius { get => (double)GetValue(CornerRadiusProperty); set => SetValue(CornerRadiusProperty, value); }
    public Color? FieldColor { get => (Color?)GetValue(FieldColorProperty); set => SetValue(FieldColorProperty, value); }
    public Color? BorderColor { get => (Color?)GetValue(BorderColorProperty); set => SetValue(BorderColorProperty, value); }
    public Color? AccentColor { get => (Color?)GetValue(AccentColorProperty); set => SetValue(AccentColorProperty, value); }

    public FormField()
    {
        InitializeComponent();
        Input.TextChanged += (_, e) => Text = e.NewTextValue;
        Input.Completed += (_, e) => Completed?.Invoke(this, e);
    }

    public event EventHandler? Completed;

    public string? Title { get => (string?)GetValue(TitleProperty); set => SetValue(TitleProperty, value); }
    public bool IsRequired { get => (bool)GetValue(IsRequiredProperty); set => SetValue(IsRequiredProperty, value); }
    public string Text { get => (string)GetValue(TextProperty); set => SetValue(TextProperty, value); }
    public string Placeholder { get => (string)GetValue(PlaceholderProperty); set => SetValue(PlaceholderProperty, value); }
    public string? LeadingIcon { get => (string?)GetValue(LeadingIconProperty); set => SetValue(LeadingIconProperty, value); }
    public Keyboard Keyboard { get => (Keyboard)GetValue(KeyboardProperty); set => SetValue(KeyboardProperty, value); }
    public ReturnType ReturnType { get => (ReturnType)GetValue(ReturnTypeProperty); set => SetValue(ReturnTypeProperty, value); }
    public ICommand? ReturnCommand { get => (ICommand?)GetValue(ReturnCommandProperty); set => SetValue(ReturnCommandProperty, value); }
    public int MaxLength { get => (int)GetValue(MaxLengthProperty); set => SetValue(MaxLengthProperty, value); }

    /// <summary>Validation message from the ViewModel. Null/empty = valid.</summary>
    public string? Error { get => (string?)GetValue(ErrorProperty); set => SetValue(ErrorProperty, value); }

    /// <summary>Helper text shown when there is no error.</summary>
    public string? Hint { get => (string?)GetValue(HintProperty); set => SetValue(HintProperty, value); }

    public new bool Focus() => Input.Focus();

    private void UpdateTitle()
    {
        TitleLabel.Text = IsRequired ? $"{Title} *" : Title;
        TitleLabel.IsVisible = !string.IsNullOrEmpty(Title);
        Input.Description = Title;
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
