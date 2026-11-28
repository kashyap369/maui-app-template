using System.Windows.Input;
using AppTemplate.Animations;
using AppTemplate.Components.Atoms.Buttons;
using AppTemplate.Components.Atoms.Iconography;
using AppTemplate.Components.Atoms.Media;

namespace AppTemplate.Components.Organisms.Sections;

/// <summary>One onboarding page. Use either an Icon (Lucide glyph) or a Lottie AnimationFile.</summary>
public sealed record OnboardingSlide(string Title, string Message, string? Icon = null, string? AnimationFile = null, Tone Tone = Tone.Primary);

/// <summary>
/// ORGANISM - swipeable intro slides + page dots + Skip / Next / Get started.
/// <code>
/// &lt;ui:OnboardingCarousel Slides="{Binding Slides}" FinishCommand="{Binding FinishCommand}" SkipCommand="{Binding FinishCommand}" /&gt;
/// </code>
/// Customization: NextText · FinishText · SkipText · ShowSkip · ButtonColor · IllustrationSize.
/// </summary>
public class OnboardingCarousel : ContentView
{
    public static readonly BindableProperty SlidesProperty = BindableProperty.Create(
        nameof(Slides), typeof(IEnumerable<OnboardingSlide>), typeof(OnboardingCarousel), null,
        propertyChanged: (b, _, n) => { var s = (OnboardingCarousel)b; s._carousel.ItemsSource = (IEnumerable<OnboardingSlide>?)n; s.UpdateButtons(); });

    public static readonly BindableProperty FinishCommandProperty = BindableProperty.Create(nameof(FinishCommand), typeof(ICommand), typeof(OnboardingCarousel));
    public static readonly BindableProperty SkipCommandProperty = BindableProperty.Create(nameof(SkipCommand), typeof(ICommand), typeof(OnboardingCarousel));

    public static readonly BindableProperty NextTextProperty = BindableProperty.Create(
        nameof(NextText), typeof(string), typeof(OnboardingCarousel), "Next", propertyChanged: (b, _, _) => ((OnboardingCarousel)b).UpdateButtons());

    public static readonly BindableProperty FinishTextProperty = BindableProperty.Create(
        nameof(FinishText), typeof(string), typeof(OnboardingCarousel), "Get started", propertyChanged: (b, _, _) => ((OnboardingCarousel)b).UpdateButtons());

    public static readonly BindableProperty SkipTextProperty = BindableProperty.Create(
        nameof(SkipText), typeof(string), typeof(OnboardingCarousel), "Skip", propertyChanged: (b, _, n) => ((OnboardingCarousel)b)._skip.Text = (string)n);

    public static readonly BindableProperty ShowSkipProperty = BindableProperty.Create(
        nameof(ShowSkip), typeof(bool), typeof(OnboardingCarousel), true, propertyChanged: (b, _, _) => ((OnboardingCarousel)b).UpdateButtons());

    public static readonly BindableProperty ButtonColorProperty = BindableProperty.Create(
        nameof(ButtonColor), typeof(Color), typeof(OnboardingCarousel), null,
        propertyChanged: (b, _, n) => ((OnboardingCarousel)b)._next.ButtonColor = (Color?)n);

    public static readonly BindableProperty IllustrationSizeProperty = BindableProperty.Create(
        nameof(IllustrationSize), typeof(double), typeof(OnboardingCarousel), 160d);

    private readonly CarouselView _carousel = new() { Loop = false, HorizontalScrollBarVisibility = ScrollBarVisibility.Never };
    private readonly IndicatorView _dots = new() { HorizontalOptions = LayoutOptions.Center, IndicatorSize = 8 };
    private readonly AppButton _skip = new() { Text = "Skip", Variant = ButtonVariant.Ghost, HorizontalOptions = LayoutOptions.Start };
    private readonly AppButton _next = new() { Text = "Next", HorizontalOptions = LayoutOptions.End, MinimumWidthRequest = 140 };

    public OnboardingCarousel()
    {
        _carousel.ItemTemplate = new DataTemplate(() => new SlideView(this));
        _carousel.IndicatorView = _dots;
        _carousel.PositionChanged += (_, _) => UpdateButtons();
        _dots.SetDynamicResource(IndicatorView.IndicatorColorProperty, "BorderStrong");
        _dots.SetDynamicResource(IndicatorView.SelectedIndicatorColorProperty, "Primary");
        _next.Clicked += (_, _) => Next();
        _skip.Clicked += (_, _) => SkipCommand.TryExecute(null);

        var buttons = new Grid { Padding = new Thickness(20, 8, 20, 24), ColumnDefinitions = [new(GridLength.Star), new(GridLength.Star)] };
        buttons.Add(_skip, 0);
        buttons.Add(_next, 1);

        var root = new Grid { RowSpacing = 16, RowDefinitions = [new(GridLength.Star), new(GridLength.Auto), new(GridLength.Auto)] };
        root.Add(_carousel, 0, 0);
        root.Add(_dots, 0, 1);
        root.Add(buttons, 0, 2);
        Content = root;
    }

    public IEnumerable<OnboardingSlide>? Slides { get => (IEnumerable<OnboardingSlide>?)GetValue(SlidesProperty); set => SetValue(SlidesProperty, value); }
    public ICommand? FinishCommand { get => (ICommand?)GetValue(FinishCommandProperty); set => SetValue(FinishCommandProperty, value); }
    public ICommand? SkipCommand { get => (ICommand?)GetValue(SkipCommandProperty); set => SetValue(SkipCommandProperty, value); }
    public string NextText { get => (string)GetValue(NextTextProperty); set => SetValue(NextTextProperty, value); }
    public string FinishText { get => (string)GetValue(FinishTextProperty); set => SetValue(FinishTextProperty, value); }
    public string SkipText { get => (string)GetValue(SkipTextProperty); set => SetValue(SkipTextProperty, value); }
    public bool ShowSkip { get => (bool)GetValue(ShowSkipProperty); set => SetValue(ShowSkipProperty, value); }
    public Color? ButtonColor { get => (Color?)GetValue(ButtonColorProperty); set => SetValue(ButtonColorProperty, value); }
    public double IllustrationSize { get => (double)GetValue(IllustrationSizeProperty); set => SetValue(IllustrationSizeProperty, value); }

    private int Count => Slides?.Count() ?? 0;
    private bool IsLast => _carousel.Position >= Count - 1;

    private void Next()
    {
        if (IsLast) FinishCommand.TryExecute(null);
        else _carousel.Position += 1;
    }

    private void UpdateButtons()
    {
        _next.Text = IsLast ? FinishText : NextText;
        _skip.IsVisible = ShowSkip && !IsLast;
    }

    /// <summary>Slide template: reads its OnboardingSlide from BindingContext (no bindings inside the kit).</summary>
    private sealed class SlideView : ContentView
    {
        private readonly IconTile _icon = new() { Shape = TileShape.Circle, HorizontalOptions = LayoutOptions.Center };
        private readonly AppLottie _lottie = new() { IsVisible = false, HorizontalOptions = LayoutOptions.Center };
        private readonly Label _title = new() { HorizontalTextAlignment = TextAlignment.Center };
        private readonly Label _message = new() { HorizontalTextAlignment = TextAlignment.Center };

        public SlideView(OnboardingCarousel owner)
        {
            _icon.TileSize = owner.IllustrationSize * 0.7;
            _icon.IconSize = owner.IllustrationSize * 0.3;
            _lottie.HeightRequest = owner.IllustrationSize;
            _lottie.WidthRequest = owner.IllustrationSize;
            _title.SetDynamicResource(StyleProperty, "TextTitle1");
            _message.SetDynamicResource(StyleProperty, "TextSecondary");
            _message.FontSize = 16;
            Content = new VerticalStackLayout
            {
                Padding = new Thickness(32, 24),
                Spacing = 12,
                VerticalOptions = LayoutOptions.Center,
                MaximumWidthRequest = 480,
                Children = { _icon, _lottie, new BoxView { HeightRequest = 16, Color = Colors.Transparent }, _title, _message },
            };
        }

        protected override void OnBindingContextChanged()
        {
            base.OnBindingContextChanged();
            if (BindingContext is not OnboardingSlide slide) return;
            var hasAnimation = !string.IsNullOrEmpty(slide.AnimationFile);
            _lottie.IsVisible = hasAnimation;
            _lottie.File = slide.AnimationFile;
            _icon.IsVisible = !hasAnimation;
            _icon.Icon = slide.Icon ?? Icons.Sparkles;
            _icon.Tone = slide.Tone;
            _title.Text = slide.Title;
            _message.Text = slide.Message;
            SemanticProperties.SetDescription(this, $"{slide.Title}. {slide.Message}");
        }
    }
}
