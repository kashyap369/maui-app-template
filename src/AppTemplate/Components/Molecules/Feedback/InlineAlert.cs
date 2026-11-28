using AppTemplate.Components.Atoms.Iconography;
using Microsoft.Maui.Controls.Shapes;

namespace AppTemplate.Components.Molecules.Feedback;

/// <summary>
/// MOLECULE - inline banner = status icon + title + message on a tinted surface.
/// It hides itself while it has no text, so you can bind it straight to an error string.
/// <code>
/// &lt;ui:InlineAlert Tone="Danger" Message="{Binding FormError}" /&gt;
/// &lt;ui:InlineAlert Tone="Primary" Icon="{x:Static ui:Icons.Gift}" Title="New" Message="..." AccentColor="#7C3AED" /&gt;
/// </code>
/// Customization: Tone · Icon (override) · AccentColor (icon + tint) · CornerRadius.
/// </summary>
public class InlineAlert : Border
{
    public static readonly BindableProperty ToneProperty = BindableProperty.Create(
        nameof(Tone), typeof(Tone), typeof(InlineAlert), Tone.Info,
        propertyChanged: (b, _, _) => ((InlineAlert)b).ApplyTone());

    public static readonly BindableProperty TitleProperty = BindableProperty.Create(
        nameof(Title), typeof(string), typeof(InlineAlert), null,
        propertyChanged: (b, _, _) => ((InlineAlert)b).UpdateText());

    public static readonly BindableProperty MessageProperty = BindableProperty.Create(
        nameof(Message), typeof(string), typeof(InlineAlert), null,
        propertyChanged: (b, _, _) => ((InlineAlert)b).UpdateText());

    /// <summary>Overrides the tone's default icon.</summary>
    public static readonly BindableProperty IconProperty = BindableProperty.Create(
        nameof(Icon), typeof(string), typeof(InlineAlert), null,
        propertyChanged: (b, _, _) => ((InlineAlert)b).ApplyTone());

    public static readonly BindableProperty AccentColorProperty = BindableProperty.Create(
        nameof(AccentColor), typeof(Color), typeof(InlineAlert), null,
        propertyChanged: (b, _, _) => ((InlineAlert)b).ApplyTone());

    public static readonly BindableProperty CornerRadiusProperty = BindableProperty.Create(
        nameof(CornerRadius), typeof(double), typeof(InlineAlert), 12d,
        propertyChanged: (b, _, n) => ((InlineAlert)b).StrokeShape = new RoundRectangle { CornerRadius = (double)n });

    private readonly AppIcon _icon = new() { IconSize = 18, VerticalOptions = LayoutOptions.Start, Margin = new Thickness(0, 1, 0, 0) };
    private readonly Label _title = new() { IsVisible = false };
    private readonly Label _message = new() { IsVisible = false };

    public InlineAlert()
    {
        Padding = new Thickness(14, 12);
        StrokeThickness = 1;
        StrokeShape = new RoundRectangle { CornerRadius = 12 };
        IsVisible = false;
        _title.SetDynamicResource(StyleProperty, "TextBodyStrong");
        _message.SetDynamicResource(StyleProperty, "TextSecondary");

        var text = new VerticalStackLayout { Spacing = 2, Children = { _title, _message } };
        var grid = new Grid { ColumnSpacing = 10, ColumnDefinitions = [new(GridLength.Auto), new(GridLength.Star)] };
        grid.Add(_icon, 0);
        grid.Add(text, 1);
        Content = grid;
        ApplyTone();
    }

    public Tone Tone { get => (Tone)GetValue(ToneProperty); set => SetValue(ToneProperty, value); }
    public string? Title { get => (string?)GetValue(TitleProperty); set => SetValue(TitleProperty, value); }
    public string? Message { get => (string?)GetValue(MessageProperty); set => SetValue(MessageProperty, value); }
    public string? Icon { get => (string?)GetValue(IconProperty); set => SetValue(IconProperty, value); }
    public Color? AccentColor { get => (Color?)GetValue(AccentColorProperty); set => SetValue(AccentColorProperty, value); }
    public double CornerRadius { get => (double)GetValue(CornerRadiusProperty); set => SetValue(CornerRadiusProperty, value); }

    private void ApplyTone()
    {
        var keys = Tone.Keys();
        var tint = AccentColor?.WithAlpha(0.12f);
        this.SetColor(BackgroundColorProperty, tint, keys.Soft);
        this.SetColor(StrokeProperty, tint, keys.Soft);
        _icon.SetColor(Label.TextColorProperty, AccentColor, keys.OnSoft);
        _icon.Glyph = Icon ?? Tone switch
        {
            Tone.Success => Icons.CircleCheck,
            Tone.Warning => Icons.TriangleAlert,
            Tone.Danger => Icons.CircleAlert,
            Tone.Primary => Icons.Sparkles,
            _ => Icons.Info,
        };
    }

    /// <summary>Whether the alert shows. Default: when it has text. Subclasses add conditions (see <see cref="OfflineBanner"/>).</summary>
    protected virtual bool ShouldShow(bool hasText) => hasText;

    /// <summary>Re-evaluates <see cref="ShouldShow"/>; call when a subclass condition changes.</summary>
    protected void UpdateVisibility() => IsVisible = ShouldShow(_title.IsVisible || _message.IsVisible);

    private void UpdateText()
    {
        _title.Text = Title;
        _title.IsVisible = !string.IsNullOrEmpty(Title);
        _message.Text = Message;
        _message.IsVisible = !string.IsNullOrEmpty(Message);
        UpdateVisibility();
        SemanticProperties.SetDescription(this, string.Join(". ", new[] { Title, Message }.Where(s => !string.IsNullOrEmpty(s))));
    }
}
