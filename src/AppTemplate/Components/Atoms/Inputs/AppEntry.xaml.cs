using System.Windows.Input;

namespace AppTemplate.Components.Atoms.Inputs;

/// <summary>
/// <code>&lt;ui:AppEntry Text="{Binding Name}" Placeholder="Your name" LeadingIcon="{x:Static ui:Icons.User}" /&gt;</code>
/// </summary>
public partial class AppEntry : ContentView
{
    public static readonly BindableProperty TextProperty = BindableProperty.Create(
        nameof(Text), typeof(string), typeof(AppEntry), string.Empty, BindingMode.TwoWay,
        propertyChanged: (b, _, n) =>
        {
            var self = (AppEntry)b;
            if (self.Input.Text != (string?)n) self.Input.Text = (string?)n;
        });

    public static readonly BindableProperty PlaceholderProperty = BindableProperty.Create(
        nameof(Placeholder), typeof(string), typeof(AppEntry), string.Empty,
        propertyChanged: (b, _, n) => ((AppEntry)b).Input.Placeholder = (string?)n);

    public static readonly BindableProperty LeadingIconProperty = BindableProperty.Create(
        nameof(LeadingIcon), typeof(string), typeof(AppEntry), null,
        propertyChanged: (b, _, n) => ((AppEntry)b).SetIcon(((AppEntry)b).LeadingIconView, (string?)n));

    public static readonly BindableProperty TrailingIconProperty = BindableProperty.Create(
        nameof(TrailingIcon), typeof(string), typeof(AppEntry), null,
        propertyChanged: (b, _, n) => ((AppEntry)b).SetIcon(((AppEntry)b).TrailingIconView, (string?)n));

    public static readonly BindableProperty TrailingIconDescriptionProperty = BindableProperty.Create(
        nameof(TrailingIconDescription), typeof(string), typeof(AppEntry), null,
        propertyChanged: (b, _, n) =>
        {
            var icon = ((AppEntry)b).TrailingIconView;
            AutomationProperties.SetIsInAccessibleTree(icon, n is not null);
            SemanticProperties.SetDescription(icon, (string?)n);
        });

    public static readonly BindableProperty TrailingIconCommandProperty = BindableProperty.Create(
        nameof(TrailingIconCommand), typeof(ICommand), typeof(AppEntry));

    public static readonly BindableProperty IsPasswordProperty = BindableProperty.Create(
        nameof(IsPassword), typeof(bool), typeof(AppEntry), false,
        propertyChanged: (b, _, n) => ((AppEntry)b).Input.IsPassword = (bool)n);

    public static readonly BindableProperty KeyboardProperty = BindableProperty.Create(
        nameof(Keyboard), typeof(Keyboard), typeof(AppEntry), Keyboard.Default,
        propertyChanged: (b, _, n) => ((AppEntry)b).Input.Keyboard = (Keyboard)n);

    public static readonly BindableProperty ReturnTypeProperty = BindableProperty.Create(
        nameof(ReturnType), typeof(ReturnType), typeof(AppEntry), ReturnType.Default,
        propertyChanged: (b, _, n) => ((AppEntry)b).Input.ReturnType = (ReturnType)n);

    public static readonly BindableProperty ReturnCommandProperty = BindableProperty.Create(
        nameof(ReturnCommand), typeof(ICommand), typeof(AppEntry), null,
        propertyChanged: (b, _, n) => ((AppEntry)b).Input.ReturnCommand = (ICommand?)n);

    public static readonly BindableProperty MaxLengthProperty = BindableProperty.Create(
        nameof(MaxLength), typeof(int), typeof(AppEntry), int.MaxValue,
        propertyChanged: (b, _, n) => ((AppEntry)b).Input.MaxLength = (int)n);

    public static readonly BindableProperty IsReadOnlyProperty = BindableProperty.Create(
        nameof(IsReadOnly), typeof(bool), typeof(AppEntry), false,
        propertyChanged: (b, _, n) => ((AppEntry)b).Input.IsReadOnly = (bool)n);

    /// <summary>Screen-reader name, applied to the native text box (not the frame) so assistive tech sees an editable field.</summary>
    public static readonly BindableProperty DescriptionProperty = BindableProperty.Create(
        nameof(Description), typeof(string), typeof(AppEntry), null,
        propertyChanged: (b, _, n) => SemanticProperties.SetDescription(((AppEntry)b).Input, (string?)n));

    public static readonly BindableProperty IsInvalidProperty = BindableProperty.Create(
        nameof(IsInvalid), typeof(bool), typeof(AppEntry), false,
        propertyChanged: (b, _, _) => ((AppEntry)b).UpdateStroke());

    // ── Customization ──────────────────────────────────────────────────────────

    /// <summary>Height + font scale: Sm 40 / Md 48 / Lg 56.</summary>
    public static readonly BindableProperty SizeProperty = BindableProperty.Create(
        nameof(Size), typeof(ControlSize), typeof(AppEntry), ControlSize.Md,
        propertyChanged: (b, _, _) => ((AppEntry)b).ApplySize());

    public static readonly BindableProperty CornerRadiusProperty = BindableProperty.Create(
        nameof(CornerRadius), typeof(double), typeof(AppEntry), 12d,
        propertyChanged: (b, _, n) => ((AppEntry)b).Container.StrokeShape = new Microsoft.Maui.Controls.Shapes.RoundRectangle { CornerRadius = (double)n });

    /// <summary>Field background. Null = Surface token.</summary>
    public static readonly BindableProperty FieldColorProperty = BindableProperty.Create(
        nameof(FieldColor), typeof(Color), typeof(AppEntry), null,
        propertyChanged: (b, _, n) => ((AppEntry)b).Container.SetColor(BackgroundColorProperty, (Color?)n, "Surface"));

    /// <summary>Idle border color. Null = BorderStrong token. Use Transparent for a filled, borderless look.</summary>
    public static readonly BindableProperty BorderColorProperty = BindableProperty.Create(
        nameof(BorderColor), typeof(Color), typeof(AppEntry), null,
        propertyChanged: (b, _, _) => ((AppEntry)b).UpdateStroke());

    /// <summary>Focus border color. Null = Focus token.</summary>
    public static readonly BindableProperty AccentColorProperty = BindableProperty.Create(
        nameof(AccentColor), typeof(Color), typeof(AppEntry), null,
        propertyChanged: (b, _, _) => ((AppEntry)b).UpdateStroke());

    public ControlSize Size { get => (ControlSize)GetValue(SizeProperty); set => SetValue(SizeProperty, value); }
    public double CornerRadius { get => (double)GetValue(CornerRadiusProperty); set => SetValue(CornerRadiusProperty, value); }
    public Color? FieldColor { get => (Color?)GetValue(FieldColorProperty); set => SetValue(FieldColorProperty, value); }
    public Color? BorderColor { get => (Color?)GetValue(BorderColorProperty); set => SetValue(BorderColorProperty, value); }
    public Color? AccentColor { get => (Color?)GetValue(AccentColorProperty); set => SetValue(AccentColorProperty, value); }

    private void ApplySize()
    {
        Container.MinimumHeightRequest = Size.Pick(40d, 48d, 56d);
        Input.FontSize = Size.Pick(14d, 16d, 18d);
    }

    public AppEntry()
    {
        InitializeComponent();
        Input.TextChanged += (_, e) =>
        {
            Text = e.NewTextValue;
            TextChanged?.Invoke(this, e);
        };
        Input.Completed += (_, e) => Completed?.Invoke(this, e);
        Input.Focused += (_, _) => UpdateStroke();
        Input.Unfocused += (_, _) => UpdateStroke();

        // Tapping anywhere on the frame focuses the field (bigger touch target).
        Container.GestureRecognizers.Add(new TapGestureRecognizer { Command = new Command(() => Input.Focus()) });
    }

    public event EventHandler<TextChangedEventArgs>? TextChanged;
    public event EventHandler? Completed;
    public event EventHandler? TrailingIconTapped;

    public string Text { get => (string)GetValue(TextProperty); set => SetValue(TextProperty, value); }
    public string Placeholder { get => (string)GetValue(PlaceholderProperty); set => SetValue(PlaceholderProperty, value); }
    public string? LeadingIcon { get => (string?)GetValue(LeadingIconProperty); set => SetValue(LeadingIconProperty, value); }
    public string? TrailingIcon { get => (string?)GetValue(TrailingIconProperty); set => SetValue(TrailingIconProperty, value); }
    public string? TrailingIconDescription { get => (string?)GetValue(TrailingIconDescriptionProperty); set => SetValue(TrailingIconDescriptionProperty, value); }
    public ICommand? TrailingIconCommand { get => (ICommand?)GetValue(TrailingIconCommandProperty); set => SetValue(TrailingIconCommandProperty, value); }
    public bool IsPassword { get => (bool)GetValue(IsPasswordProperty); set => SetValue(IsPasswordProperty, value); }
    public Keyboard Keyboard { get => (Keyboard)GetValue(KeyboardProperty); set => SetValue(KeyboardProperty, value); }
    public ReturnType ReturnType { get => (ReturnType)GetValue(ReturnTypeProperty); set => SetValue(ReturnTypeProperty, value); }
    public ICommand? ReturnCommand { get => (ICommand?)GetValue(ReturnCommandProperty); set => SetValue(ReturnCommandProperty, value); }
    public int MaxLength { get => (int)GetValue(MaxLengthProperty); set => SetValue(MaxLengthProperty, value); }
    public bool IsReadOnly { get => (bool)GetValue(IsReadOnlyProperty); set => SetValue(IsReadOnlyProperty, value); }
    public string? Description { get => (string?)GetValue(DescriptionProperty); set => SetValue(DescriptionProperty, value); }

    /// <summary>Error styling only. FormField sets it from its Error message.</summary>
    public bool IsInvalid { get => (bool)GetValue(IsInvalidProperty); set => SetValue(IsInvalidProperty, value); }

    public bool IsInputFocused => Input.IsFocused;

    public new bool Focus() => Input.Focus();

    public new void Unfocus() => Input.Unfocus();

    private void SetIcon(View view, string? glyph)
    {
        ((Iconography.AppIcon)view).Glyph = glyph ?? string.Empty;
        view.IsVisible = !string.IsNullOrEmpty(glyph);
    }

    // Color-only change: the border width never changes, so focus/invalid never causes a re-layout.
    private void UpdateStroke()
    {
        if (IsInvalid) Container.SetDynamicResource(Border.StrokeProperty, "Danger");
        else if (Input.IsFocused) Container.SetColor(Border.StrokeProperty, AccentColor, "Focus");
        else Container.SetColor(Border.StrokeProperty, BorderColor, "BorderStrong");
    }

    private void OnTrailingTapped(object? sender, TappedEventArgs e)
    {
        TrailingIconTapped?.Invoke(this, EventArgs.Empty);
        if (TrailingIconCommand?.CanExecute(null) == true) TrailingIconCommand.Execute(null);
    }
}
