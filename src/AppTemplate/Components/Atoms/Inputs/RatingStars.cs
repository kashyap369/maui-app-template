using System.Windows.Input;
using AppTemplate.Animations;
using AppTemplate.Components.Atoms.Iconography;

namespace AppTemplate.Components.Atoms.Inputs;

/// <summary>
/// ATOM - star rating, read-only display or tappable input.
/// <code>
/// &lt;ui:RatingStars Rating="{Binding Stars}" /&gt;                       (input, two-way)
/// &lt;ui:RatingStars Rating="4" IsReadOnly="True" StarSize="14" /&gt;    (display)
/// </code>
/// Customization: MaxRating · StarSize · Spacing · AccentColor (filled) · EmptyColor · IsReadOnly.
/// </summary>
public class RatingStars : ContentView
{
    public static readonly BindableProperty RatingProperty = BindableProperty.Create(
        nameof(Rating), typeof(double), typeof(RatingStars), 0d, BindingMode.TwoWay,
        propertyChanged: (b, _, _) => ((RatingStars)b).ApplyState());

    public static readonly BindableProperty MaxRatingProperty = BindableProperty.Create(
        nameof(MaxRating), typeof(int), typeof(RatingStars), 5,
        propertyChanged: (b, _, _) => ((RatingStars)b).Build());

    public static readonly BindableProperty StarSizeProperty = BindableProperty.Create(
        nameof(StarSize), typeof(double), typeof(RatingStars), 24d,
        propertyChanged: (b, _, _) => ((RatingStars)b).Build());

    public static readonly BindableProperty SpacingProperty = BindableProperty.Create(
        nameof(Spacing), typeof(double), typeof(RatingStars), 4d,
        propertyChanged: (b, _, n) => ((RatingStars)b)._row.Spacing = (double)n);

    public static readonly BindableProperty IsReadOnlyProperty = BindableProperty.Create(
        nameof(IsReadOnly), typeof(bool), typeof(RatingStars), false);

    public static readonly BindableProperty AccentColorProperty = BindableProperty.Create(
        nameof(AccentColor), typeof(Color), typeof(RatingStars), null,
        propertyChanged: (b, _, _) => ((RatingStars)b).ApplyState());

    public static readonly BindableProperty EmptyColorProperty = BindableProperty.Create(
        nameof(EmptyColor), typeof(Color), typeof(RatingStars), null,
        propertyChanged: (b, _, _) => ((RatingStars)b).ApplyState());

    public static readonly BindableProperty RatingChangedCommandProperty = BindableProperty.Create(
        nameof(RatingChangedCommand), typeof(ICommand), typeof(RatingStars));

    private readonly HorizontalStackLayout _row = new() { Spacing = 4 };
    private readonly List<AppIcon> _stars = [];

    public RatingStars()
    {
        HorizontalOptions = LayoutOptions.Start;
        Content = _row;
        Build();
    }

    public double Rating { get => (double)GetValue(RatingProperty); set => SetValue(RatingProperty, value); }
    public int MaxRating { get => (int)GetValue(MaxRatingProperty); set => SetValue(MaxRatingProperty, value); }
    public double StarSize { get => (double)GetValue(StarSizeProperty); set => SetValue(StarSizeProperty, value); }
    public double Spacing { get => (double)GetValue(SpacingProperty); set => SetValue(SpacingProperty, value); }
    public bool IsReadOnly { get => (bool)GetValue(IsReadOnlyProperty); set => SetValue(IsReadOnlyProperty, value); }
    public Color? AccentColor { get => (Color?)GetValue(AccentColorProperty); set => SetValue(AccentColorProperty, value); }
    public Color? EmptyColor { get => (Color?)GetValue(EmptyColorProperty); set => SetValue(EmptyColorProperty, value); }
    public ICommand? RatingChangedCommand { get => (ICommand?)GetValue(RatingChangedCommandProperty); set => SetValue(RatingChangedCommandProperty, value); }

    private void Build()
    {
        _row.Children.Clear();
        _stars.Clear();
        for (var i = 1; i <= MaxRating; i++)
        {
            var value = i;
            var star = new AppIcon
            {
                Glyph = Icons.Star,
                IconSize = StarSize,
                // keep a comfortable tap target even for small stars
                MinimumWidthRequest = Math.Max(StarSize, 28),
                MinimumHeightRequest = Math.Max(StarSize, 28),
            };
            star.GestureRecognizers.Add(new TapGestureRecognizer { Command = new Command(() => OnStarTapped(value)) });
            _stars.Add(star);
            _row.Add(star);
        }
        ApplyState();
    }

    private async void OnStarTapped(int value)
    {
        if (IsReadOnly) return;
        Rating = value;
        RatingChangedCommand.TryExecute(value);
        await _stars[value - 1].PulseAsync();
    }

    private void ApplyState()
    {
        var filled = (int)Math.Round(Rating, MidpointRounding.AwayFromZero);
        for (var i = 0; i < _stars.Count; i++)
        {
            if (i < filled) _stars[i].SetColor(Label.TextColorProperty, AccentColor, "Warning");
            else _stars[i].SetColor(Label.TextColorProperty, EmptyColor, "BorderStrong");
        }
        SemanticProperties.SetDescription(this, $"Rating {Rating:0.#} of {MaxRating}");
    }
}
