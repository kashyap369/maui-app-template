namespace AppTemplate.Components.Atoms.Feedback;

/// <summary>
/// ATOM - circular progress (goals, storage, profile completeness) drawn with Microsoft.Maui.Graphics.
/// <code>
/// &lt;ui:ProgressRing Progress="0.72" /&gt;
/// &lt;ui:ProgressRing Progress="{Binding Done}" RingSize="96" Thickness="10" Tone="Success" LabelText="18/25" /&gt;
/// </code>
/// Customization: RingSize · Thickness · Tone · AccentColor · TrackColor · ShowLabel · LabelText.
/// </summary>
public class ProgressRing : ContentView
{
    public static readonly BindableProperty ProgressProperty = BindableProperty.Create(
        nameof(Progress), typeof(double), typeof(ProgressRing), 0d,
        coerceValue: (_, v) => Math.Clamp((double)v, 0, 1),
        propertyChanged: (b, _, _) => ((ProgressRing)b).Refresh());

    public static readonly BindableProperty RingSizeProperty = BindableProperty.Create(
        nameof(RingSize), typeof(double), typeof(ProgressRing), 64d,
        propertyChanged: (b, _, _) => ((ProgressRing)b).ApplySize());

    public static readonly BindableProperty ThicknessProperty = BindableProperty.Create(
        nameof(Thickness), typeof(double), typeof(ProgressRing), 6d,
        propertyChanged: (b, _, _) => ((ProgressRing)b).Refresh());

    public static readonly BindableProperty ToneProperty = BindableProperty.Create(
        nameof(Tone), typeof(Tone), typeof(ProgressRing), Tone.Primary,
        propertyChanged: (b, _, _) => ((ProgressRing)b).Refresh());

    public static readonly BindableProperty AccentColorProperty = BindableProperty.Create(
        nameof(AccentColor), typeof(Color), typeof(ProgressRing), null,
        propertyChanged: (b, _, _) => ((ProgressRing)b).Refresh());

    public static readonly BindableProperty TrackColorProperty = BindableProperty.Create(
        nameof(TrackColor), typeof(Color), typeof(ProgressRing), null,
        propertyChanged: (b, _, _) => ((ProgressRing)b).Refresh());

    public static readonly BindableProperty ShowLabelProperty = BindableProperty.Create(
        nameof(ShowLabel), typeof(bool), typeof(ProgressRing), true,
        propertyChanged: (b, _, n) => ((ProgressRing)b)._label.IsVisible = (bool)n);

    /// <summary>Center text. Null = percentage.</summary>
    public static readonly BindableProperty LabelTextProperty = BindableProperty.Create(
        nameof(LabelText), typeof(string), typeof(ProgressRing), null,
        propertyChanged: (b, _, _) => ((ProgressRing)b).Refresh());

    private readonly RingDrawable _drawable = new();
    private readonly GraphicsView _canvas;
    private readonly Label _label = new() { HorizontalTextAlignment = TextAlignment.Center, VerticalTextAlignment = TextAlignment.Center };

    public ProgressRing()
    {
        _canvas = new GraphicsView { Drawable = _drawable, BackgroundColor = Colors.Transparent };
        _label.SetDynamicResource(StyleProperty, "TextBodyStrong");
        Content = new Grid { Children = { _canvas, _label } };
        HorizontalOptions = LayoutOptions.Start;

        // Drawn colors are resolved values, so redraw when the theme changes.
        Loaded += (_, _) => Tokens.ThemeChanged += OnThemeChanged;
        Unloaded += (_, _) => Tokens.ThemeChanged -= OnThemeChanged;
        ApplySize();
    }

    public double Progress { get => (double)GetValue(ProgressProperty); set => SetValue(ProgressProperty, value); }
    public double RingSize { get => (double)GetValue(RingSizeProperty); set => SetValue(RingSizeProperty, value); }
    public double Thickness { get => (double)GetValue(ThicknessProperty); set => SetValue(ThicknessProperty, value); }
    public Tone Tone { get => (Tone)GetValue(ToneProperty); set => SetValue(ToneProperty, value); }
    public Color? AccentColor { get => (Color?)GetValue(AccentColorProperty); set => SetValue(AccentColorProperty, value); }
    public Color? TrackColor { get => (Color?)GetValue(TrackColorProperty); set => SetValue(TrackColorProperty, value); }
    public bool ShowLabel { get => (bool)GetValue(ShowLabelProperty); set => SetValue(ShowLabelProperty, value); }
    public string? LabelText { get => (string?)GetValue(LabelTextProperty); set => SetValue(LabelTextProperty, value); }

    private void OnThemeChanged(object? sender, EventArgs e) => Refresh();

    private void ApplySize()
    {
        WidthRequest = HeightRequest = RingSize;
        _label.FontSize = Math.Max(11, Math.Round(RingSize * 0.22));
        Refresh();
    }

    private void Refresh()
    {
        _drawable.Progress = (float)Progress;
        _drawable.Thickness = (float)Thickness;
        _drawable.Accent = AccentColor ?? Tokens.Color(Tone.Keys().Solid);
        _drawable.Track = TrackColor ?? Tokens.Color("SurfaceMuted");
        _label.Text = LabelText ?? $"{Math.Round(Progress * 100)}%";
        SemanticProperties.SetDescription(this, $"{Math.Round(Progress * 100)} percent");
        _canvas.Invalidate();
    }

    private sealed class RingDrawable : IDrawable
    {
        public float Progress { get; set; }
        public float Thickness { get; set; } = 6;
        public Color Accent { get; set; } = Colors.Blue;
        public Color Track { get; set; } = Colors.LightGray;

        public void Draw(ICanvas canvas, RectF rect)
        {
            var inset = Thickness / 2;
            var box = new RectF(rect.X + inset, rect.Y + inset, rect.Width - Thickness, rect.Height - Thickness);
            canvas.StrokeSize = Thickness;
            canvas.StrokeLineCap = LineCap.Round;

            canvas.StrokeColor = Track;
            canvas.DrawEllipse(box);

            if (Progress <= 0) return;
            canvas.StrokeColor = Accent;
            if (Progress >= 1)
            {
                canvas.DrawEllipse(box);
                return;
            }
            // 90° = 12 o'clock; sweep clockwise.
            canvas.DrawArc(box, 90, 90 - 360 * Progress, clockwise: true, closed: false);
        }
    }
}
