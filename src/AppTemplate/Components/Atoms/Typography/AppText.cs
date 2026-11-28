namespace AppTemplate.Components.Atoms.Typography;

public enum TextVariant { Display, Title1, Title2, Title3, Body, BodyStrong, Secondary, Label, Caption, Overline, Link, Error }

/// <summary>
/// ATOM - text with a typography role and an optional semantic tone.
/// Same result as &lt;Label Style="{StaticResource TextTitle2}"/&gt;, but discoverable and tone-aware.
/// <code>
/// &lt;ui:AppText Text="Settings" Variant="Title2" /&gt;
/// &lt;ui:AppText Text="Payment failed" Variant="BodyStrong" Tone="Danger" /&gt;
/// &lt;ui:AppText Text="Custom" Variant="Body" TextColor="#7C3AED" FontSize="20" /&gt;   (native Label props still win)
/// </code>
/// Customization: Variant · Tone · any Label property (TextColor, FontSize, MaxLines, HorizontalTextAlignment…).
/// </summary>
public class AppText : Label
{
    public static readonly BindableProperty VariantProperty = BindableProperty.Create(
        nameof(Variant), typeof(TextVariant), typeof(AppText), TextVariant.Body,
        propertyChanged: (b, _, n) => ((AppText)b).SetDynamicResource(StyleProperty, $"Text{n}"));

    /// <summary>Null = the variant's own color. Otherwise the tone's strong color.</summary>
    public static readonly BindableProperty ToneProperty = BindableProperty.Create(
        nameof(Tone), typeof(Tone?), typeof(AppText), null,
        propertyChanged: (b, _, n) =>
        {
            var self = (AppText)b;
            if (n is Tone tone) self.SetDynamicResource(TextColorProperty, tone == Components.Tone.Primary ? "Primary" : tone.Keys().OnSoft);
            else self.ClearValue(TextColorProperty);
        });

    public AppText() => SetDynamicResource(StyleProperty, "TextBody");

    public TextVariant Variant { get => (TextVariant)GetValue(VariantProperty); set => SetValue(VariantProperty, value); }
    public Tone? Tone { get => (Tone?)GetValue(ToneProperty); set => SetValue(ToneProperty, value); }
}
