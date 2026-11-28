using AppTemplate.Animations;
using AppTemplate.Components.Atoms.Iconography;

namespace AppTemplate.Components.Atoms.Buttons;

public enum IconButtonVariant { Ghost, Soft, Filled, Outline }

/// <summary>
/// ATOM - an icon-only button: a native Button whose text is a Lucide glyph.
/// ALWAYS set <see cref="Description"/>: screen readers cannot read a glyph.
/// <code>
/// &lt;ui:IconButton Icon="{x:Static ui:Icons.Bell}" Description="Notifications" Command="{Binding OpenCommand}" /&gt;
/// &lt;ui:IconButton Icon="{x:Static ui:Icons.Heart}" Variant="Filled" AccentColor="#E11D48" Size="Lg" /&gt;
/// </code>
/// Customization: Variant · Size (Sm 36 / Md 44 / Lg 52) · IconSize · AccentColor (fill) · ContentColor (glyph).
/// </summary>
public class IconButton : Button
{
    public static readonly BindableProperty IconProperty = BindableProperty.Create(
        nameof(Icon), typeof(string), typeof(IconButton), string.Empty,
        propertyChanged: (b, _, n) =>
        {
            var button = (IconButton)b;
            button.Text = (string?)n;
            IconMirroring.Apply(button, button.Icon, button.MirrorInRtl);
        });

    /// <summary>Right-to-left: null (default) flips directional glyphs (back chevron…) automatically; true/false forces it.</summary>
    public static readonly BindableProperty MirrorInRtlProperty = BindableProperty.Create(
        nameof(MirrorInRtl), typeof(bool?), typeof(IconButton), null,
        propertyChanged: (b, _, _) => IconMirroring.Apply((IconButton)b, ((IconButton)b).Icon, ((IconButton)b).MirrorInRtl));

    public static readonly BindableProperty VariantProperty = BindableProperty.Create(
        nameof(Variant), typeof(IconButtonVariant), typeof(IconButton), IconButtonVariant.Ghost,
        propertyChanged: (b, _, _) => ((IconButton)b).ApplyColors());

    public static readonly BindableProperty SizeProperty = BindableProperty.Create(
        nameof(Size), typeof(ControlSize), typeof(IconButton), ControlSize.Md,
        propertyChanged: (b, _, _) => ((IconButton)b).ApplySize());

    /// <summary>Glyph size override. 0 = follow <see cref="Size"/>.</summary>
    public static readonly BindableProperty IconSizeProperty = BindableProperty.Create(
        nameof(IconSize), typeof(double), typeof(IconButton), 0d,
        propertyChanged: (b, _, _) => ((IconButton)b).ApplySize());

    public static readonly BindableProperty AccentColorProperty = BindableProperty.Create(
        nameof(AccentColor), typeof(Color), typeof(IconButton), null,
        propertyChanged: (b, _, _) => ((IconButton)b).ApplyColors());

    public static readonly BindableProperty ContentColorProperty = BindableProperty.Create(
        nameof(ContentColor), typeof(Color), typeof(IconButton), null,
        propertyChanged: (b, _, _) => ((IconButton)b).ApplyColors());

    public static readonly BindableProperty DescriptionProperty = BindableProperty.Create(
        nameof(Description), typeof(string), typeof(IconButton), null,
        propertyChanged: (b, _, n) => SemanticProperties.SetDescription((IconButton)b, (string?)n));

    public IconButton()
    {
        SetDynamicResource(StyleProperty, "IconButtonBase");
        Behaviors.Add(new PressFeedbackBehavior { Scale = 0.92 });
        ApplySize();
        ApplyColors();
        IconMirroring.Track(this, () => Icon, () => MirrorInRtl);
    }

    public string Icon { get => (string)GetValue(IconProperty); set => SetValue(IconProperty, value); }
    public bool? MirrorInRtl { get => (bool?)GetValue(MirrorInRtlProperty); set => SetValue(MirrorInRtlProperty, value); }
    public IconButtonVariant Variant { get => (IconButtonVariant)GetValue(VariantProperty); set => SetValue(VariantProperty, value); }
    public ControlSize Size { get => (ControlSize)GetValue(SizeProperty); set => SetValue(SizeProperty, value); }
    public double IconSize { get => (double)GetValue(IconSizeProperty); set => SetValue(IconSizeProperty, value); }
    public Color? AccentColor { get => (Color?)GetValue(AccentColorProperty); set => SetValue(AccentColorProperty, value); }
    public Color? ContentColor { get => (Color?)GetValue(ContentColorProperty); set => SetValue(ContentColorProperty, value); }
    public string? Description { get => (string?)GetValue(DescriptionProperty); set => SetValue(DescriptionProperty, value); }

    private void ApplySize()
    {
        var box = Size.Pick(36d, 44d, 52d);
        WidthRequest = HeightRequest = box;
        CornerRadius = (int)(box / 2);
        FontSize = IconSize > 0 ? IconSize : Size.Pick(16d, 20d, 24d);
    }

    private void ApplyColors()
    {
        var accent = AccentColor;
        switch (Variant)
        {
            case IconButtonVariant.Filled:
                this.SetColor(BackgroundColorProperty, accent, "Primary");
                this.SetColor(TextColorProperty, ContentColor ?? (accent is null ? null : AppButton.ReadableOn(accent)), "OnPrimary");
                BorderWidth = 0;
                break;
            case IconButtonVariant.Soft:
                this.SetColor(BackgroundColorProperty, accent?.WithAlpha(0.15f), "PrimarySoft");
                this.SetColor(TextColorProperty, ContentColor ?? accent, "OnPrimarySoft");
                BorderWidth = 0;
                break;
            case IconButtonVariant.Outline:
                BackgroundColor = Colors.Transparent;
                this.SetColor(TextColorProperty, ContentColor ?? accent, "TextPrimary");
                this.SetColor(BorderColorProperty, accent, "BorderStrong");
                BorderWidth = 1;
                break;
            default:
                BackgroundColor = Colors.Transparent;
                this.SetColor(TextColorProperty, ContentColor ?? accent, "TextPrimary");
                BorderWidth = 0;
                break;
        }
    }
}
