using Microsoft.Maui.Controls.Shapes;

namespace AppTemplate.Components.Atoms.Avatars;

/// <summary>
/// ATOM - user picture with an initials fallback (shown while the image loads or when there is none).
/// <code>
/// &lt;ui:AppAvatar Name="Alex Morgan" Source="{Binding PhotoUrl}" Size="Lg" /&gt;
/// &lt;ui:AppAvatar Name="Team" AvatarSize="64" Shape="Rounded" AccentColor="#0EA5E9" /&gt;
/// </code>
/// Customization: Size (Sm 32 / Md 40 / Lg 56) or AvatarSize (exact) · Shape · AccentColor · ContentColor · ShowRing.
/// </summary>
public class AppAvatar : Border
{
    public static readonly BindableProperty NameProperty = BindableProperty.Create(
        nameof(Name), typeof(string), typeof(AppAvatar), string.Empty,
        propertyChanged: (b, _, n) =>
        {
            var self = (AppAvatar)b;
            self._initials.Text = self.Initials ?? GetInitials((string?)n);
            SemanticProperties.SetDescription(self, (string?)n);
        });

    /// <summary>Exact text to show instead of computed initials (e.g. "+3").</summary>
    public static readonly BindableProperty InitialsProperty = BindableProperty.Create(
        nameof(Initials), typeof(string), typeof(AppAvatar), null,
        propertyChanged: (b, _, n) => { var s = (AppAvatar)b; s._initials.Text = (string?)n ?? GetInitials(s.Name); });

    public static readonly BindableProperty SourceProperty = BindableProperty.Create(
        nameof(Source), typeof(ImageSource), typeof(AppAvatar), null,
        propertyChanged: (b, _, n) =>
        {
            var self = (AppAvatar)b;
            self._image.Source = (ImageSource?)n;
            self._image.IsVisible = n is not null;
        });

    public static readonly BindableProperty SizeProperty = BindableProperty.Create(
        nameof(Size), typeof(ControlSize), typeof(AppAvatar), ControlSize.Md,
        propertyChanged: (b, _, _) => ((AppAvatar)b).ApplySize());

    /// <summary>Exact diameter in points. 0 = follow <see cref="Size"/>.</summary>
    public static readonly BindableProperty AvatarSizeProperty = BindableProperty.Create(
        nameof(AvatarSize), typeof(double), typeof(AppAvatar), 0d,
        propertyChanged: (b, _, _) => ((AppAvatar)b).ApplySize());

    public static readonly BindableProperty ShapeProperty = BindableProperty.Create(
        nameof(Shape), typeof(TileShape), typeof(AppAvatar), TileShape.Circle,
        propertyChanged: (b, _, _) => ((AppAvatar)b).ApplySize());

    public static readonly BindableProperty AccentColorProperty = BindableProperty.Create(
        nameof(AccentColor), typeof(Color), typeof(AppAvatar), null,
        propertyChanged: (b, _, _) => ((AppAvatar)b).ApplyColors());

    public static readonly BindableProperty ContentColorProperty = BindableProperty.Create(
        nameof(ContentColor), typeof(Color), typeof(AppAvatar), null,
        propertyChanged: (b, _, _) => ((AppAvatar)b).ApplyColors());

    /// <summary>Draws a 2pt ring in the page background color (use in overlapping groups).</summary>
    public static readonly BindableProperty ShowRingProperty = BindableProperty.Create(
        nameof(ShowRing), typeof(bool), typeof(AppAvatar), false,
        propertyChanged: (b, _, _) => ((AppAvatar)b).ApplyColors());

    private readonly Label _initials = new() { HorizontalTextAlignment = TextAlignment.Center, VerticalTextAlignment = TextAlignment.Center };
    private readonly Image _image = new() { Aspect = Aspect.AspectFill, IsVisible = false };

    public AppAvatar()
    {
        HorizontalOptions = LayoutOptions.Start;
        VerticalOptions = LayoutOptions.Center;
        _initials.SetDynamicResource(Label.FontFamilyProperty, "FontSemibold");
        Content = new Grid { Children = { _initials, _image } };
        ApplySize();
        ApplyColors();
    }

    public string Name { get => (string)GetValue(NameProperty); set => SetValue(NameProperty, value); }
    public string? Initials { get => (string?)GetValue(InitialsProperty); set => SetValue(InitialsProperty, value); }
    public ImageSource? Source { get => (ImageSource?)GetValue(SourceProperty); set => SetValue(SourceProperty, value); }
    public ControlSize Size { get => (ControlSize)GetValue(SizeProperty); set => SetValue(SizeProperty, value); }
    public double AvatarSize { get => (double)GetValue(AvatarSizeProperty); set => SetValue(AvatarSizeProperty, value); }
    public TileShape Shape { get => (TileShape)GetValue(ShapeProperty); set => SetValue(ShapeProperty, value); }
    public Color? AccentColor { get => (Color?)GetValue(AccentColorProperty); set => SetValue(AccentColorProperty, value); }
    public Color? ContentColor { get => (Color?)GetValue(ContentColorProperty); set => SetValue(ContentColorProperty, value); }
    public bool ShowRing { get => (bool)GetValue(ShowRingProperty); set => SetValue(ShowRingProperty, value); }

    private void ApplySize()
    {
        var size = AvatarSize > 0 ? AvatarSize : Size.Pick(32d, 40d, 56d);
        WidthRequest = HeightRequest = size;
        StrokeShape = new RoundRectangle { CornerRadius = Shape == TileShape.Circle ? size / 2 : size * 0.28 };
        _initials.FontSize = Math.Round(size * 0.38);
    }

    private void ApplyColors()
    {
        this.SetColor(BackgroundColorProperty, AccentColor?.WithAlpha(0.18f), "PrimarySoft");
        _initials.SetColor(Label.TextColorProperty, ContentColor ?? AccentColor, "OnPrimarySoft");
        StrokeThickness = ShowRing ? 2 : 0;
        SetDynamicResource(StrokeProperty, "Background");
    }

    internal static string GetInitials(string? name)
    {
        if (string.IsNullOrWhiteSpace(name)) return "?";
        var parts = name.Split(' ', StringSplitOptions.RemoveEmptyEntries);
        return parts.Length == 1
            ? parts[0][..1].ToUpperInvariant()
            : $"{char.ToUpperInvariant(parts[0][0])}{char.ToUpperInvariant(parts[^1][0])}";
    }
}
