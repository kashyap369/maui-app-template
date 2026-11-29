using System.Windows.Input;
using AppTemplate.Animations;
using AppTemplate.Components.Atoms.Media;
using Microsoft.Maui.Controls.Shapes;

namespace AppTemplate.Components.Organisms.Sections;

/// <summary>One slide for <see cref="ImageCarousel"/>: an image with an optional caption over a bottom gradient.</summary>
public sealed record CarouselSlide(ImageSource? Image, string? Title = null, string? Caption = null);

/// <summary>
/// ORGANISM - swipeable images (product photos, banners, promos) with page dots, optional captions and auto-play.
/// Items can be <see cref="CarouselSlide"/>s, image file names / URLs (strings) or <see cref="ImageSource"/>s.
/// <code>
/// &lt;ui:ImageCarousel ItemsSource="{Binding Photos}" ImageHeight="240" /&gt;
/// &lt;ui:ImageCarousel ItemsSource="{Binding Promos}" AutoPlaySeconds="4" IsLooping="True"
///                   ItemTappedCommand="{Binding OpenPromoCommand}" Position="{Binding PromoIndex}" /&gt;
/// </code>
/// Customization: ImageHeight · CornerRadius · Aspect · ShowIndicators · IsLooping · AutoPlaySeconds (0 = off;
/// paused while reduce-motion is on) · PeekInset (shows the neighbours' edges) · AccentColor (active dot).
/// </summary>
public class ImageCarousel : VerticalStackLayout
{
    public static readonly BindableProperty ItemsSourceProperty = BindableProperty.Create(
        nameof(ItemsSource), typeof(System.Collections.IEnumerable), typeof(ImageCarousel), null,
        propertyChanged: (b, _, n) =>
        {
            var c = (ImageCarousel)b;
            c._carousel.ItemsSource = (System.Collections.IEnumerable?)n;
            c.UpdateDots();
        });

    /// <summary>Two-way: index of the visible slide.</summary>
    public static readonly BindableProperty PositionProperty = BindableProperty.Create(
        nameof(Position), typeof(int), typeof(ImageCarousel), 0, BindingMode.TwoWay,
        propertyChanged: (b, _, n) => { var c = (ImageCarousel)b; if (c._carousel.Position != (int)n) c._carousel.Position = (int)n; });

    public static readonly BindableProperty ImageHeightProperty = BindableProperty.Create(
        nameof(ImageHeight), typeof(double), typeof(ImageCarousel), 200d,
        propertyChanged: (b, _, n) => ((ImageCarousel)b)._carousel.HeightRequest = (double)n);

    public static readonly BindableProperty CornerRadiusProperty = BindableProperty.Create(
        nameof(CornerRadius), typeof(double), typeof(ImageCarousel), 16d,
        propertyChanged: (b, _, _) => ((ImageCarousel)b).Rebind());

    public static readonly BindableProperty AspectProperty = BindableProperty.Create(
        nameof(Aspect), typeof(Aspect), typeof(ImageCarousel), Aspect.AspectFill,
        propertyChanged: (b, _, _) => ((ImageCarousel)b).Rebind());

    public static readonly BindableProperty ShowIndicatorsProperty = BindableProperty.Create(
        nameof(ShowIndicators), typeof(bool), typeof(ImageCarousel), true,
        propertyChanged: (b, _, _) => ((ImageCarousel)b).UpdateDots());

    public static readonly BindableProperty IsLoopingProperty = BindableProperty.Create(
        nameof(IsLooping), typeof(bool), typeof(ImageCarousel), false,
        propertyChanged: (b, _, n) => ((ImageCarousel)b)._carousel.Loop = (bool)n);

    /// <summary>Seconds between automatic slides. 0 = off.</summary>
    public static readonly BindableProperty AutoPlaySecondsProperty = BindableProperty.Create(
        nameof(AutoPlaySeconds), typeof(double), typeof(ImageCarousel), 0d,
        propertyChanged: (b, _, _) => ((ImageCarousel)b).RestartTimer());

    /// <summary>How much of the previous / next slide peeks in at the sides (points).</summary>
    public static readonly BindableProperty PeekInsetProperty = BindableProperty.Create(
        nameof(PeekInset), typeof(double), typeof(ImageCarousel), 0d,
        propertyChanged: (b, _, n) =>
        {
            var c = (ImageCarousel)b;
            c._carousel.PeekAreaInsets = new Thickness((double)n, 0);
            c._carousel.ItemsLayout = new LinearItemsLayout(ItemsLayoutOrientation.Horizontal)
            {
                SnapPointsType = SnapPointsType.MandatorySingle,
                SnapPointsAlignment = SnapPointsAlignment.Center,
                ItemSpacing = (double)n > 0 ? 8 : 0,
            };
        });

    /// <summary>Runs with the tapped item.</summary>
    public static readonly BindableProperty ItemTappedCommandProperty = BindableProperty.Create(
        nameof(ItemTappedCommand), typeof(ICommand), typeof(ImageCarousel));

    public static readonly BindableProperty AccentColorProperty = BindableProperty.Create(
        nameof(AccentColor), typeof(Color), typeof(ImageCarousel), null,
        propertyChanged: (b, _, n) => ((ImageCarousel)b)._dots.SetColor(IndicatorView.SelectedIndicatorColorProperty, (Color?)n, "Primary"));

    private readonly CarouselView _carousel = new() { Loop = false, HeightRequest = 200, HorizontalScrollBarVisibility = ScrollBarVisibility.Never };
    private readonly IndicatorView _dots = new() { HorizontalOptions = LayoutOptions.Center, IndicatorSize = 7 };
    private IDispatcherTimer? _timer;

    public ImageCarousel()
    {
        Spacing = 10;
        _carousel.ItemTemplate = new DataTemplate(() => new SlideView(this));
        _carousel.IndicatorView = _dots;
        _carousel.PositionChanged += (_, e) => { if (Position != e.CurrentPosition) Position = e.CurrentPosition; };
        _dots.SetDynamicResource(IndicatorView.IndicatorColorProperty, "BorderStrong");
        _dots.SetDynamicResource(IndicatorView.SelectedIndicatorColorProperty, "Primary");
        Children.Add(_carousel);
        Children.Add(_dots);
        Loaded += (_, _) => RestartTimer();
        Unloaded += (_, _) => StopTimer();
    }

    public System.Collections.IEnumerable? ItemsSource { get => (System.Collections.IEnumerable?)GetValue(ItemsSourceProperty); set => SetValue(ItemsSourceProperty, value); }
    public int Position { get => (int)GetValue(PositionProperty); set => SetValue(PositionProperty, value); }
    public double ImageHeight { get => (double)GetValue(ImageHeightProperty); set => SetValue(ImageHeightProperty, value); }
    public double CornerRadius { get => (double)GetValue(CornerRadiusProperty); set => SetValue(CornerRadiusProperty, value); }
    public Aspect Aspect { get => (Aspect)GetValue(AspectProperty); set => SetValue(AspectProperty, value); }
    public bool ShowIndicators { get => (bool)GetValue(ShowIndicatorsProperty); set => SetValue(ShowIndicatorsProperty, value); }
    public bool IsLooping { get => (bool)GetValue(IsLoopingProperty); set => SetValue(IsLoopingProperty, value); }
    public double AutoPlaySeconds { get => (double)GetValue(AutoPlaySecondsProperty); set => SetValue(AutoPlaySecondsProperty, value); }
    public double PeekInset { get => (double)GetValue(PeekInsetProperty); set => SetValue(PeekInsetProperty, value); }
    public ICommand? ItemTappedCommand { get => (ICommand?)GetValue(ItemTappedCommandProperty); set => SetValue(ItemTappedCommandProperty, value); }
    public Color? AccentColor { get => (Color?)GetValue(AccentColorProperty); set => SetValue(AccentColorProperty, value); }

    private int ItemCount => ItemsSource?.Cast<object>().Count() ?? 0;

    private void UpdateDots() => _dots.IsVisible = ShowIndicators && ItemCount > 1;

    /// <summary>Re-applies look properties to the realized slides.</summary>
    private void Rebind()
    {
        var items = _carousel.ItemsSource;
        _carousel.ItemsSource = null;
        _carousel.ItemsSource = items;
    }

    private void RestartTimer()
    {
        StopTimer();
        if (AutoPlaySeconds <= 0 || Handler is null) return;
        _timer = Dispatcher.CreateTimer();
        _timer.Interval = TimeSpan.FromSeconds(AutoPlaySeconds);
        _timer.Tick += (_, _) =>
        {
            var count = ItemCount;
            if (count < 2 || !Motion.IsEnabled) return;   // respect reduce-motion
            var next = _carousel.Position + 1;
            if (next >= count) { if (!IsLooping) { _carousel.ScrollTo(0, animate: false); return; } next = 0; }
            _carousel.ScrollTo(next, animate: true);
        };
        _timer.Start();
    }

    private void StopTimer()
    {
        _timer?.Stop();
        _timer = null;
    }

    private static ImageSource? ToSource(object? item) => item switch
    {
        CarouselSlide slide => slide.Image,
        ImageSource source => source,
        string text when Uri.TryCreate(text, UriKind.Absolute, out var uri) && uri.Scheme.StartsWith("http", StringComparison.OrdinalIgnoreCase) => ImageSource.FromUri(uri),
        string text when !string.IsNullOrWhiteSpace(text) => ImageSource.FromFile(text),
        _ => null,
    };

    /// <summary>One realized slide. Reads its item from BindingContext (set by CarouselView), no bindings.</summary>
    private sealed class SlideView : ContentView
    {
        private readonly ImageCarousel _owner;
        private readonly AppImage _image = new();
        private readonly Grid _caption = new() { VerticalOptions = LayoutOptions.End, Padding = new Thickness(16, 28, 16, 14), IsVisible = false };
        private readonly Label _title = new();
        private readonly Label _text = new() { Opacity = 0.9 };

        public SlideView(ImageCarousel owner)
        {
            _owner = owner;
            _title.SetDynamicResource(StyleProperty, "TextBodyStrong");
            _text.SetDynamicResource(StyleProperty, "TextCaption");
            _title.TextColor = Colors.White;   // over a photo: always light text on the dark gradient
            _text.TextColor = Colors.White;
            _caption.Background = new LinearGradientBrush(
                [new GradientStop(Colors.Transparent, 0), new GradientStop(Colors.Black.WithAlpha(0.6f), 1)],
                new Point(0, 0), new Point(0, 1));
            _caption.Add(new VerticalStackLayout { Spacing = 2, Children = { _title, _text } });

            var frame = new Border { StrokeThickness = 0, Content = new Grid { Children = { _image, _caption } } };
            frame.GestureRecognizers.Add(new TapGestureRecognizer { Command = new Command(() => _owner.ItemTappedCommand.TryExecute(BindingContext)) });
            Content = frame;
        }

        protected override void OnBindingContextChanged()
        {
            base.OnBindingContextChanged();
            var radius = _owner.CornerRadius;
            ((Border)Content).StrokeShape = new RoundRectangle { CornerRadius = radius };
            _image.CornerRadius = radius;
            _image.Aspect = _owner.Aspect;
            _image.HeightRequest = _owner.ImageHeight;
            _image.Source = ToSource(BindingContext);

            var slide = BindingContext as CarouselSlide;
            _title.Text = slide?.Title;
            _title.IsVisible = !string.IsNullOrEmpty(slide?.Title);
            _text.Text = slide?.Caption;
            _text.IsVisible = !string.IsNullOrEmpty(slide?.Caption);
            _caption.IsVisible = _title.IsVisible || _text.IsVisible;
            // On the tappable frame, not on this container: TalkBack focuses the clickable view (memory.md G8/G36).
            SemanticProperties.SetDescription(Content, string.Join(". ", new[] { slide?.Title, slide?.Caption }.Where(s => !string.IsNullOrEmpty(s))) is { Length: > 0 } d ? d : "Image");
        }
    }
}
