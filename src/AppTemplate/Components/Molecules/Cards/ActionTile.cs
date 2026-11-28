using AppTemplate.Components.Atoms.Iconography;
using AppTemplate.Components.Atoms.Surfaces;

namespace AppTemplate.Components.Molecules.Cards;

/// <summary>
/// MOLECULE - quick-action tile = icon tile + short label ("Send", "Scan", "Top up", "New task").
/// Put 3-4 in a Grid for a quick-actions row.
/// <code>&lt;ui:ActionTile Icon="{x:Static ui:Icons.Send}" Title="Send" Command="{Binding SendCommand}" /&gt;</code>
/// Customization: Tone · AccentColor · IsSolid · plus every Card property.
/// </summary>
public class ActionTile : Card
{
    public static readonly BindableProperty IconProperty = BindableProperty.Create(
        nameof(Icon), typeof(string), typeof(ActionTile), string.Empty,
        propertyChanged: (b, _, n) => ((ActionTile)b)._tile.Icon = (string)n);

    public static readonly BindableProperty TitleProperty = BindableProperty.Create(
        nameof(Title), typeof(string), typeof(ActionTile), string.Empty,
        propertyChanged: (b, _, n) => { var s = (ActionTile)b; s._title.Text = (string)n; SemanticProperties.SetDescription(s, (string)n); });

    public static readonly BindableProperty IconToneProperty = BindableProperty.Create(
        nameof(IconTone), typeof(Tone), typeof(ActionTile), Components.Tone.Primary,
        propertyChanged: (b, _, n) => ((ActionTile)b)._tile.Tone = (Tone)n);

    public static readonly BindableProperty AccentColorProperty = BindableProperty.Create(
        nameof(AccentColor), typeof(Color), typeof(ActionTile), null,
        propertyChanged: (b, _, n) => ((ActionTile)b)._tile.AccentColor = (Color?)n);

    public static readonly BindableProperty IsSolidProperty = BindableProperty.Create(
        nameof(IsSolid), typeof(bool), typeof(ActionTile), false,
        propertyChanged: (b, _, n) => ((ActionTile)b)._tile.IsSolid = (bool)n);

    private readonly IconTile _tile = new() { HorizontalOptions = LayoutOptions.Center, Shape = TileShape.Circle, Size = ControlSize.Lg };
    private readonly Label _title = new() { HorizontalTextAlignment = TextAlignment.Center, MaxLines = 1, LineBreakMode = LineBreakMode.TailTruncation };

    public ActionTile()
    {
        Padding = new Thickness(8, 14);
        _title.SetDynamicResource(StyleProperty, "TextLabel");
        Content = new VerticalStackLayout { Spacing = 8, Children = { _tile, _title } };
    }

    public string Icon { get => (string)GetValue(IconProperty); set => SetValue(IconProperty, value); }
    public string Title { get => (string)GetValue(TitleProperty); set => SetValue(TitleProperty, value); }
    public Tone IconTone { get => (Tone)GetValue(IconToneProperty); set => SetValue(IconToneProperty, value); }
    public Color? AccentColor { get => (Color?)GetValue(AccentColorProperty); set => SetValue(AccentColorProperty, value); }
    public bool IsSolid { get => (bool)GetValue(IsSolidProperty); set => SetValue(IsSolidProperty, value); }
}
