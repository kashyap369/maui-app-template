using AppTemplate.Components.Atoms.Badges;
using AppTemplate.Components.Atoms.Media;
using AppTemplate.Components.Atoms.Surfaces;

namespace AppTemplate.Components.Molecules.Cards;

/// <summary>
/// MOLECULE - image + badge + title + subtitle + meta line. Products, articles, places, courses, listings.
/// <code>
/// &lt;ui:MediaCard ImageSource="{Binding Photo}" Title="{Binding Name}" Subtitle="{Binding Category}"
///               Meta="{Binding Price}" BadgeText="New" Command="{Binding OpenCommand}" CommandParameter="{Binding .}" /&gt;
/// &lt;ui:MediaCard ... Orientation="Horizontal" ImageSize="88" /&gt;   (compact list style)
/// </code>
/// Customization: Orientation · ImageSize (height when vertical, width when horizontal) · BadgeTone · MetaColor
/// · plus every Card property (CardColor, CornerRadius, IsElevated, Padding…).
/// </summary>
public class MediaCard : Card
{
    public static readonly BindableProperty ImageSourceProperty = BindableProperty.Create(
        nameof(ImageSource), typeof(ImageSource), typeof(MediaCard), null,
        propertyChanged: (b, _, n) => ((MediaCard)b)._image.Source = (ImageSource?)n);

    public static readonly BindableProperty TitleProperty = BindableProperty.Create(
        nameof(Title), typeof(string), typeof(MediaCard), string.Empty,
        propertyChanged: (b, _, _) => ((MediaCard)b).UpdateText());

    public static readonly BindableProperty SubtitleProperty = BindableProperty.Create(
        nameof(Subtitle), typeof(string), typeof(MediaCard), null,
        propertyChanged: (b, _, _) => ((MediaCard)b).UpdateText());

    public static readonly BindableProperty MetaProperty = BindableProperty.Create(
        nameof(Meta), typeof(string), typeof(MediaCard), null,
        propertyChanged: (b, _, _) => ((MediaCard)b).UpdateText());

    public static readonly BindableProperty MetaColorProperty = BindableProperty.Create(
        nameof(MetaColor), typeof(Color), typeof(MediaCard), null,
        propertyChanged: (b, _, n) => ((MediaCard)b)._meta.SetColor(Label.TextColorProperty, (Color?)n, "Primary"));

    public static readonly BindableProperty BadgeTextProperty = BindableProperty.Create(
        nameof(BadgeText), typeof(string), typeof(MediaCard), null,
        propertyChanged: (b, _, n) => { var s = (MediaCard)b; s._badge.Text = (string?)n ?? string.Empty; s._badge.IsVisible = !string.IsNullOrEmpty((string?)n); });

    public static readonly BindableProperty BadgeToneProperty = BindableProperty.Create(
        nameof(BadgeTone), typeof(Tone), typeof(MediaCard), Components.Tone.Primary,
        propertyChanged: (b, _, n) => ((MediaCard)b)._badge.Tone = (Tone)n);

    public static readonly BindableProperty OrientationProperty = BindableProperty.Create(
        nameof(Orientation), typeof(StackOrientation), typeof(MediaCard), StackOrientation.Vertical,
        propertyChanged: (b, _, _) => ((MediaCard)b).Build());

    public static readonly BindableProperty ImageSizeProperty = BindableProperty.Create(
        nameof(ImageSize), typeof(double), typeof(MediaCard), 140d,
        propertyChanged: (b, _, _) => ((MediaCard)b).Build());

    private readonly AppImage _image = new();
    private readonly AppBadge _badge = new() { IsVisible = false, IsSolid = true, Size = ControlSize.Sm, Margin = 8, VerticalOptions = LayoutOptions.Start };
    private readonly Label _title = new() { MaxLines = 2, LineBreakMode = LineBreakMode.TailTruncation };
    private readonly Label _subtitle = new() { MaxLines = 2, IsVisible = false, LineBreakMode = LineBreakMode.TailTruncation };
    private readonly Label _meta = new() { IsVisible = false };

    public MediaCard()
    {
        Padding = 0;
        _title.SetDynamicResource(StyleProperty, "TextBodyStrong");
        _subtitle.SetDynamicResource(StyleProperty, "TextSecondary");
        _meta.SetDynamicResource(StyleProperty, "TextBodyStrong");
        _meta.SetDynamicResource(Label.TextColorProperty, "Primary");
        _badge.Tone = BadgeTone;
        Build();
    }

    public ImageSource? ImageSource { get => (ImageSource?)GetValue(ImageSourceProperty); set => SetValue(ImageSourceProperty, value); }
    public string Title { get => (string)GetValue(TitleProperty); set => SetValue(TitleProperty, value); }
    public string? Subtitle { get => (string?)GetValue(SubtitleProperty); set => SetValue(SubtitleProperty, value); }
    public string? Meta { get => (string?)GetValue(MetaProperty); set => SetValue(MetaProperty, value); }
    public Color? MetaColor { get => (Color?)GetValue(MetaColorProperty); set => SetValue(MetaColorProperty, value); }
    public string? BadgeText { get => (string?)GetValue(BadgeTextProperty); set => SetValue(BadgeTextProperty, value); }
    public Tone BadgeTone { get => (Tone)GetValue(BadgeToneProperty); set => SetValue(BadgeToneProperty, value); }
    public StackOrientation Orientation { get => (StackOrientation)GetValue(OrientationProperty); set => SetValue(OrientationProperty, value); }
    public double ImageSize { get => (double)GetValue(ImageSizeProperty); set => SetValue(ImageSizeProperty, value); }

    private void Build()
    {
        foreach (var v in new View[] { _image, _badge, _title, _subtitle, _meta })
            if (v.Parent is Layout l) l.Remove(v);

        var texts = new VerticalStackLayout { Spacing = 4, Children = { _title, _subtitle, _meta } };
        var imageArea = new Grid { Children = { _image, _badge } };

        if (Orientation == StackOrientation.Horizontal)
        {
            _image.CornerRadius = 12;
            imageArea.WidthRequest = ImageSize;
            imageArea.HeightRequest = ImageSize;
            texts.VerticalOptions = LayoutOptions.Center;
            var row = new Grid { Padding = 12, ColumnSpacing = 12, ColumnDefinitions = [new(GridLength.Auto), new(GridLength.Star)] };
            row.Add(imageArea, 0);
            row.Add(texts, 1);
            Content = row;
        }
        else
        {
            _image.CornerRadius = 0; // the card's rounded shape clips the top corners
            imageArea.HeightRequest = ImageSize;
            texts.Padding = new Thickness(14, 12, 14, 14);
            Content = new VerticalStackLayout { Children = { imageArea, texts } };
        }
    }

    private void UpdateText()
    {
        _title.Text = Title;
        _subtitle.Text = Subtitle;
        _subtitle.IsVisible = !string.IsNullOrEmpty(Subtitle);
        _meta.Text = Meta;
        _meta.IsVisible = !string.IsNullOrEmpty(Meta);
        SemanticProperties.SetDescription(this, string.Join(", ", new[] { Title, Subtitle, Meta }.Where(s => !string.IsNullOrEmpty(s))));
    }
}
