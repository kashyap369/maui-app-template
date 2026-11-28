using System.Windows.Input;
using AppTemplate.Animations;
using AppTemplate.Components.Atoms.Iconography;

namespace AppTemplate.Components.Atoms.Buttons;

public enum ButtonVariant { Primary, Secondary, Outline, Ghost, Danger }

/// <summary>
/// <code>
/// &lt;ui:AppButton Text="Save" Command="{Binding SaveCommand}" IsLoading="{Binding IsBusy}" /&gt;
/// &lt;ui:AppButton Text="Delete" Variant="Danger" Size="Sm" Icon="{x:Static ui:Icons.Trash2}" /&gt;
/// &lt;ui:AppButton Text="Brand" ButtonColor="#FF6B00" CornerRadius="24" /&gt;   (per-instance customization)
/// </code>
/// Customization: Variant (look) · Size (Sm/Md/Lg) · ButtonColor / TextColor / BorderColor · CornerRadius.
/// </summary>
public partial class AppButton : ContentView
{
    public static readonly BindableProperty TextProperty = BindableProperty.Create(
        nameof(Text), typeof(string), typeof(AppButton), string.Empty,
        propertyChanged: (b, _, n) =>
        {
            var self = (AppButton)b;
            self.NativeButton.Text = (string?)n;
            self.ApplySemantics();
        });

    public static readonly BindableProperty VariantProperty = BindableProperty.Create(
        nameof(Variant), typeof(ButtonVariant), typeof(AppButton), ButtonVariant.Primary,
        propertyChanged: (b, _, _) => ((AppButton)b).ApplyColors());

    public static readonly BindableProperty SizeProperty = BindableProperty.Create(
        nameof(Size), typeof(ControlSize), typeof(AppButton), ControlSize.Md,
        propertyChanged: (b, _, _) => ((AppButton)b).ApplySize());

    public static readonly BindableProperty IconProperty = BindableProperty.Create(
        nameof(Icon), typeof(string), typeof(AppButton), null,
        propertyChanged: (b, _, _) => ((AppButton)b).ApplyIcon());

    public static readonly BindableProperty IsLoadingProperty = BindableProperty.Create(
        nameof(IsLoading), typeof(bool), typeof(AppButton), false,
        propertyChanged: (b, _, _) => ((AppButton)b).ApplyLoading());

    public static readonly BindableProperty CommandProperty = BindableProperty.Create(
        nameof(Command), typeof(ICommand), typeof(AppButton), null,
        propertyChanged: (b, _, _) => ((AppButton)b).ApplyLoading());

    public static readonly BindableProperty CommandParameterProperty = BindableProperty.Create(
        nameof(CommandParameter), typeof(object), typeof(AppButton), null,
        propertyChanged: (b, _, n) => ((AppButton)b).NativeButton.CommandParameter = n);

    /// <summary>Custom fill color. Pressed/hover/disabled shades are derived from it automatically.</summary>
    public static readonly BindableProperty ButtonColorProperty = BindableProperty.Create(
        nameof(ButtonColor), typeof(Color), typeof(AppButton), null,
        propertyChanged: (b, _, _) => ((AppButton)b).ApplyColors());

    /// <summary>Custom text/icon color. When only ButtonColor is set, a readable color is picked for you.</summary>
    public static readonly BindableProperty TextColorProperty = BindableProperty.Create(
        nameof(TextColor), typeof(Color), typeof(AppButton), null,
        propertyChanged: (b, _, _) => ((AppButton)b).ApplyColors());

    public static readonly BindableProperty BorderColorProperty = BindableProperty.Create(
        nameof(BorderColor), typeof(Color), typeof(AppButton), null,
        propertyChanged: (b, _, _) => ((AppButton)b).ApplyColors());

    /// <summary>Corner radius in points. -1 = token default (12). Use a large value (e.g. 999) for a pill.</summary>
    public static readonly BindableProperty CornerRadiusProperty = BindableProperty.Create(
        nameof(CornerRadius), typeof(int), typeof(AppButton), -1,
        propertyChanged: (b, _, _) => ((AppButton)b).ApplyCornerRadius());

    // Clamped to half the height: WinUI draws a radius larger than that as an ellipse (999 = "pill"
    // turned a wide button into an oval on Windows; Android/iOS clamp on their own). memory.md G16.
    private void ApplyCornerRadius()
    {
        if (CornerRadius < 0) { NativeButton.ClearValue(Button.CornerRadiusProperty); return; }
        var half = NativeButton.Height > 0 ? (int)Math.Floor(NativeButton.Height / 2) : CornerRadius;
        NativeButton.CornerRadius = Math.Min(CornerRadius, half);
    }

    public AppButton()
    {
        InitializeComponent();
        NativeButton.Clicked += (_, e) => Clicked?.Invoke(this, e);
        NativeButton.Behaviors.Add(new PressFeedbackBehavior());
        NativeButton.SizeChanged += (_, _) => { if (CornerRadius >= 0) ApplyCornerRadius(); };
        NativeButton.PropertyChanged += (_, e) =>
        {
            // Keep the icon glyph the same color as the text, whatever set it (style, theme, override).
            if (e.PropertyName == Button.TextColorProperty.PropertyName && !IsLoading) ApplyIcon();
        };
        ApplyColors();
        ApplySize();
    }

    public event EventHandler<EventArgs>? Clicked;

    public string Text { get => (string)GetValue(TextProperty); set => SetValue(TextProperty, value); }
    public ButtonVariant Variant { get => (ButtonVariant)GetValue(VariantProperty); set => SetValue(VariantProperty, value); }
    public ControlSize Size { get => (ControlSize)GetValue(SizeProperty); set => SetValue(SizeProperty, value); }

    /// <summary>Optional leading Lucide glyph, e.g. {x:Static ui:Icons.Plus}.</summary>
    public string? Icon { get => (string?)GetValue(IconProperty); set => SetValue(IconProperty, value); }

    /// <summary>Shows a spinner and ignores taps. Bind to the ViewModel's IsBusy.</summary>
    public bool IsLoading { get => (bool)GetValue(IsLoadingProperty); set => SetValue(IsLoadingProperty, value); }

    public ICommand? Command { get => (ICommand?)GetValue(CommandProperty); set => SetValue(CommandProperty, value); }
    public object? CommandParameter { get => GetValue(CommandParameterProperty); set => SetValue(CommandParameterProperty, value); }
    public Color? ButtonColor { get => (Color?)GetValue(ButtonColorProperty); set => SetValue(ButtonColorProperty, value); }
    public Color? TextColor { get => (Color?)GetValue(TextColorProperty); set => SetValue(TextColorProperty, value); }
    public Color? BorderColor { get => (Color?)GetValue(BorderColorProperty); set => SetValue(BorderColorProperty, value); }
    public int CornerRadius { get => (int)GetValue(CornerRadiusProperty); set => SetValue(CornerRadiusProperty, value); }

    private void ApplyColors()
    {
        var styleKey = $"Button{Variant}";
        var fill = ButtonColor;

        if (fill is null)
        {
            // Theme-driven variant (pressed/hover/disabled colors come from the style's visual states).
            NativeButton.SetDynamicResource(StyleProperty, styleKey);
        }
        else
        {
            // Custom fill: build a style on top of the variant with derived state colors.
            // (Visual-state setters beat local values in MAUI, so states must live in the style.)
            NativeButton.Style = CustomStyle(Tokens.Get<Style?>(styleKey, null), fill, TextColor ?? ReadableOn(fill));
        }

        if (TextColor is not null && !IsLoading) NativeButton.TextColor = TextColor;
        else if (!IsLoading) NativeButton.ClearValue(Button.TextColorProperty);

        if (BorderColor is not null)
        {
            NativeButton.BorderColor = BorderColor;
            NativeButton.BorderWidth = 1;
        }
        else
        {
            NativeButton.ClearValue(Button.BorderColorProperty);
            NativeButton.ClearValue(Button.BorderWidthProperty);
        }

        var spinnerOverride = TextColor ?? (fill is null ? null : ReadableOn(fill));
        Spinner.SetColor(ActivityIndicator.ColorProperty, spinnerOverride, Variant switch
        {
            ButtonVariant.Primary => "OnPrimary",
            ButtonVariant.Secondary => "OnPrimarySoft",
            ButtonVariant.Danger => "TextInverse",
            _ => "Primary",
        });
    }

    private static Style CustomStyle(Style? basedOn, Color fill, Color text)
    {
        var style = new Style(typeof(Button)) { BasedOn = basedOn };
        style.Setters.Add(new Setter { Property = Button.BackgroundColorProperty, Value = fill });
        style.Setters.Add(new Setter { Property = Button.TextColorProperty, Value = text });

        var group = new VisualStateGroup { Name = "CommonStates" };
        group.States.Add(new VisualState { Name = "Normal" });
        foreach (var name in new[] { "Pressed", "PointerOver" })
        {
            var state = new VisualState { Name = name };
            state.Setters.Add(new Setter { Property = Button.BackgroundColorProperty, Value = fill.AddLuminosity(-0.08f) });
            group.States.Add(state);
        }
        var disabled = new VisualState { Name = "Disabled" };
        disabled.Setters.Add(new Setter { Property = Button.BackgroundColorProperty, Value = fill.WithAlpha(0.35f) });
        disabled.Setters.Add(new Setter { Property = Button.TextColorProperty, Value = text.WithAlpha(0.6f) });
        group.States.Add(disabled);

        style.Setters.Add(new Setter { Property = VisualStateManager.VisualStateGroupsProperty, Value = new VisualStateGroupList { group } });
        return style;
    }

    /// <summary>Black or white, whichever reads better on the given background.</summary>
    internal static Color ReadableOn(Color background) =>
        background.GetLuminosity() > 0.6f ? Color.FromArgb("#0F172A") : Colors.White;

    private void ApplySize()
    {
        var (height, font, padding) = Size switch
        {
            ControlSize.Sm => (Tokens.Double("ControlHeightSm", 36), Tokens.Double("FontSizeSm", 14), new Thickness(14, 0)),
            ControlSize.Lg => (Tokens.Double("ControlHeightLg", 56), Tokens.Double("FontSizeLg", 18), new Thickness(24, 0)),
            _ => (Tokens.Double("ControlHeightMd", 48), Tokens.Double("FontSizeMd", 16), new Thickness(20, 0)),
        };
        NativeButton.HeightRequest = height;
        NativeButton.FontSize = font;
        NativeButton.Padding = padding;
        ApplyIcon();
    }

    private void ApplyIcon()
    {
        if (string.IsNullOrEmpty(Icon) || IsLoading)
        {
            NativeButton.ImageSource = null;
            return;
        }

        NativeButton.ContentLayout = new Button.ButtonContentLayout(Button.ButtonContentLayout.ImagePosition.Left, 8);
        NativeButton.ImageSource = new FontImageSource
        {
            FontFamily = Icons.FontFamily,
            Glyph = Icon,
            Size = NativeButton.FontSize + 2,
            Color = NativeButton.TextColor,
        };
    }

    private void ApplyLoading()
    {
        var loading = IsLoading;
        Spinner.IsVisible = Spinner.IsRunning = loading;
        NativeButton.InputTransparent = loading;

        // While loading the command is detached, so the button keeps its normal colors
        // instead of switching to the Disabled visual state.
        NativeButton.Command = loading ? null : Command;

        if (loading)
        {
            NativeButton.TextColor = Colors.Transparent;
            NativeButton.ImageSource = null;
        }
        else
        {
            if (TextColor is not null) NativeButton.TextColor = TextColor;
            else NativeButton.ClearValue(Button.TextColorProperty);
            ApplyIcon();
        }
        ApplySemantics();
    }

    // Always SET the description (never clear it): on Windows a cleared description
    // leaves the previous accessible name behind ("Sign in, loading" forever).
    private void ApplySemantics() =>
        SemanticProperties.SetDescription(NativeButton, IsLoading ? $"{Text}, loading" : Text);
}
