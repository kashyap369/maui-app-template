namespace AppTemplate.Components.Atoms.Iconography;

/// <summary>
/// ATOM - a Lucide glyph rendered with the icon font (crisp at any size, recolors like text, no image assets).
/// <code>&lt;ui:AppIcon Glyph="{x:Static ui:Icons.Bell}" IconSize="24" TextColor="{DynamicResource Primary}" /&gt;</code>
/// Decorative by default (hidden from screen readers). Set SemanticProperties.Description when it carries meaning.
/// </summary>
public class AppIcon : Label
{
    public static readonly BindableProperty GlyphProperty = BindableProperty.Create(
        nameof(Glyph), typeof(string), typeof(AppIcon), string.Empty,
        propertyChanged: (b, _, n) => ((AppIcon)b).Text = (string?)n);

    public static readonly BindableProperty IconSizeProperty = BindableProperty.Create(
        nameof(IconSize), typeof(double), typeof(AppIcon), 20d,
        propertyChanged: (b, _, n) => ((AppIcon)b).FontSize = (double)n);

    public AppIcon()
    {
        FontFamily = Icons.FontFamily;
        FontSize = IconSize;
        LineBreakMode = LineBreakMode.NoWrap;
        HorizontalTextAlignment = TextAlignment.Center;
        VerticalTextAlignment = TextAlignment.Center;
        SetDynamicResource(TextColorProperty, "TextPrimary");
        AutomationProperties.SetIsInAccessibleTree(this, false);
    }

    /// <summary>A constant from <see cref="Icons"/>, e.g. Icons.House.</summary>
    public string Glyph
    {
        get => (string)GetValue(GlyphProperty);
        set => SetValue(GlyphProperty, value);
    }

    public double IconSize
    {
        get => (double)GetValue(IconSizeProperty);
        set => SetValue(IconSizeProperty, value);
    }
}
