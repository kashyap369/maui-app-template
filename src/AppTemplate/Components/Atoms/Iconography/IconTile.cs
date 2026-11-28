using Microsoft.Maui.Controls.Shapes;

namespace AppTemplate.Components.Atoms.Iconography;

/// <summary>
/// ATOM - an icon on a colored tile (rounded square or circle). Used by list rows, stat cards, empty states, quick actions.
/// <code>
/// &lt;ui:IconTile Icon="{x:Static ui:Icons.Wallet}" Tone="Success" /&gt;
/// &lt;ui:IconTile Icon="{x:Static ui:Icons.Heart}" IsSolid="True" Shape="Circle" Size="Lg" AccentColor="#E11D48" /&gt;
/// </code>
/// Customization: Tone · IsSolid · Size (Sm 32 / Md 40 / Lg 56) or TileSize · Shape · IconSize · AccentColor · ContentColor.
/// </summary>
public class IconTile : Border
{
    public static readonly BindableProperty IconProperty = BindableProperty.Create(
        nameof(Icon), typeof(string), typeof(IconTile), string.Empty,
        propertyChanged: (b, _, n) => ((IconTile)b)._icon.Glyph = (string)n);

    public static readonly BindableProperty ToneProperty = BindableProperty.Create(
        nameof(Tone), typeof(Tone), typeof(IconTile), Tone.Primary,
        propertyChanged: (b, _, _) => ((IconTile)b).ApplyColors());

    public static readonly BindableProperty IsSolidProperty = BindableProperty.Create(
        nameof(IsSolid), typeof(bool), typeof(IconTile), false,
        propertyChanged: (b, _, _) => ((IconTile)b).ApplyColors());

    public static readonly BindableProperty SizeProperty = BindableProperty.Create(
        nameof(Size), typeof(ControlSize), typeof(IconTile), ControlSize.Md,
        propertyChanged: (b, _, _) => ((IconTile)b).ApplySize());

    public static readonly BindableProperty TileSizeProperty = BindableProperty.Create(
        nameof(TileSize), typeof(double), typeof(IconTile), 0d,
        propertyChanged: (b, _, _) => ((IconTile)b).ApplySize());

    public static readonly BindableProperty IconSizeProperty = BindableProperty.Create(
        nameof(IconSize), typeof(double), typeof(IconTile), 0d,
        propertyChanged: (b, _, _) => ((IconTile)b).ApplySize());

    public static readonly BindableProperty ShapeProperty = BindableProperty.Create(
        nameof(Shape), typeof(TileShape), typeof(IconTile), TileShape.Rounded,
        propertyChanged: (b, _, _) => ((IconTile)b).ApplySize());

    public static readonly BindableProperty AccentColorProperty = BindableProperty.Create(
        nameof(AccentColor), typeof(Color), typeof(IconTile), null,
        propertyChanged: (b, _, _) => ((IconTile)b).ApplyColors());

    public static readonly BindableProperty ContentColorProperty = BindableProperty.Create(
        nameof(ContentColor), typeof(Color), typeof(IconTile), null,
        propertyChanged: (b, _, _) => ((IconTile)b).ApplyColors());

    private readonly AppIcon _icon = new();

    public IconTile()
    {
        StrokeThickness = 0;
        HorizontalOptions = LayoutOptions.Start;
        VerticalOptions = LayoutOptions.Center;
        Content = _icon;
        ApplySize();
        ApplyColors();
    }

    public string Icon { get => (string)GetValue(IconProperty); set => SetValue(IconProperty, value); }
    public Tone Tone { get => (Tone)GetValue(ToneProperty); set => SetValue(ToneProperty, value); }
    public bool IsSolid { get => (bool)GetValue(IsSolidProperty); set => SetValue(IsSolidProperty, value); }
    public ControlSize Size { get => (ControlSize)GetValue(SizeProperty); set => SetValue(SizeProperty, value); }
    public double TileSize { get => (double)GetValue(TileSizeProperty); set => SetValue(TileSizeProperty, value); }
    public double IconSize { get => (double)GetValue(IconSizeProperty); set => SetValue(IconSizeProperty, value); }
    public TileShape Shape { get => (TileShape)GetValue(ShapeProperty); set => SetValue(ShapeProperty, value); }
    public Color? AccentColor { get => (Color?)GetValue(AccentColorProperty); set => SetValue(AccentColorProperty, value); }
    public Color? ContentColor { get => (Color?)GetValue(ContentColorProperty); set => SetValue(ContentColorProperty, value); }

    private void ApplySize()
    {
        var size = TileSize > 0 ? TileSize : Size.Pick(32d, 40d, 56d);
        WidthRequest = HeightRequest = size;
        StrokeShape = new RoundRectangle { CornerRadius = Shape == TileShape.Circle ? size / 2 : size * 0.28 };
        _icon.IconSize = IconSize > 0 ? IconSize : Math.Round(size * 0.48);
    }

    private void ApplyColors()
    {
        var keys = Tone.Keys();
        var accent = AccentColor;
        if (IsSolid)
        {
            this.SetColor(BackgroundColorProperty, accent, keys.Solid);
            _icon.SetColor(Label.TextColorProperty, ContentColor ?? (accent is null ? null : Buttons.AppButton.ReadableOn(accent)), keys.OnSolid);
        }
        else
        {
            this.SetColor(BackgroundColorProperty, accent?.WithAlpha(0.15f), keys.Soft);
            _icon.SetColor(Label.TextColorProperty, ContentColor ?? accent, keys.OnSoft);
        }
    }
}
