using AppTemplate.Components.Atoms.Iconography;
using Microsoft.Maui.Controls.Shapes;

namespace AppTemplate.Components.Atoms.Media;

/// <summary>
/// ATOM - image with rounded corners and a placeholder (shown while loading, on error, or with no source).
/// Remote images are cached by MAUI by default.
/// <code>
/// &lt;ui:AppImage Source="{Binding PhotoUrl}" HeightRequest="160" /&gt;
/// &lt;ui:AppImage Source="logo.png" Shape="Circle" WidthRequest="64" HeightRequest="64" Aspect="AspectFit" /&gt;
/// </code>
/// Customization: CornerRadius · Shape · Aspect · PlaceholderIcon · PlaceholderColor · size via Width/HeightRequest.
/// </summary>
public class AppImage : Border
{
    public static readonly BindableProperty SourceProperty = BindableProperty.Create(
        nameof(Source), typeof(ImageSource), typeof(AppImage), null,
        propertyChanged: (b, _, n) => ((AppImage)b)._image.Source = (ImageSource?)n);

    public static readonly BindableProperty AspectProperty = BindableProperty.Create(
        nameof(Aspect), typeof(Aspect), typeof(AppImage), Aspect.AspectFill,
        propertyChanged: (b, _, n) => ((AppImage)b)._image.Aspect = (Aspect)n);

    public static readonly BindableProperty CornerRadiusProperty = BindableProperty.Create(
        nameof(CornerRadius), typeof(double), typeof(AppImage), 12d,
        propertyChanged: (b, _, _) => ((AppImage)b).ApplyShape());

    public static readonly BindableProperty ShapeProperty = BindableProperty.Create(
        nameof(Shape), typeof(TileShape), typeof(AppImage), TileShape.Rounded,
        propertyChanged: (b, _, _) => ((AppImage)b).ApplyShape());

    public static readonly BindableProperty PlaceholderIconProperty = BindableProperty.Create(
        nameof(PlaceholderIcon), typeof(string), typeof(AppImage), Icons.Image,
        propertyChanged: (b, _, n) => ((AppImage)b)._placeholder.Glyph = (string)n);

    public static readonly BindableProperty PlaceholderColorProperty = BindableProperty.Create(
        nameof(PlaceholderColor), typeof(Color), typeof(AppImage), null,
        propertyChanged: (b, _, n) => ((AppImage)b).SetColor(BackgroundColorProperty, (Color?)n, "SurfaceMuted"));

    private readonly Image _image = new() { Aspect = Aspect.AspectFill };
    private readonly AppIcon _placeholder = new() { Glyph = Icons.Image, IconSize = 28 };

    public AppImage()
    {
        StrokeThickness = 0;
        SetDynamicResource(BackgroundColorProperty, "SurfaceMuted");
        _placeholder.SetDynamicResource(Label.TextColorProperty, "TextMuted");
        Content = new Grid { Children = { _placeholder, _image } }; // image paints over the placeholder once loaded
        SizeChanged += (_, _) => { if (Shape == TileShape.Circle) ApplyShape(); };
        ApplyShape();
    }

    public ImageSource? Source { get => (ImageSource?)GetValue(SourceProperty); set => SetValue(SourceProperty, value); }
    public Aspect Aspect { get => (Aspect)GetValue(AspectProperty); set => SetValue(AspectProperty, value); }
    public double CornerRadius { get => (double)GetValue(CornerRadiusProperty); set => SetValue(CornerRadiusProperty, value); }
    public TileShape Shape { get => (TileShape)GetValue(ShapeProperty); set => SetValue(ShapeProperty, value); }
    public string PlaceholderIcon { get => (string)GetValue(PlaceholderIconProperty); set => SetValue(PlaceholderIconProperty, value); }
    public Color? PlaceholderColor { get => (Color?)GetValue(PlaceholderColorProperty); set => SetValue(PlaceholderColorProperty, value); }

    private void ApplyShape()
    {
        var radius = Shape == TileShape.Circle ? Math.Max(Width, Height) / 2 : CornerRadius;
        if (Shape == TileShape.Circle && radius <= 0) radius = 999;
        StrokeShape = new RoundRectangle { CornerRadius = radius };
    }
}
