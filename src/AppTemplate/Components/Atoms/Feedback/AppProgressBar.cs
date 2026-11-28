using AppTemplate.Animations;
using Microsoft.Maui.Controls.Shapes;

namespace AppTemplate.Components.Atoms.Feedback;

/// <summary>
/// ATOM - determinate progress bar with rounded track and animated fill.
/// The fill animates ScaleX (transform only), so progress updates never trigger a layout pass.
/// <code>
/// &lt;ui:AppProgressBar Progress="{Binding Upload}" /&gt;
/// &lt;ui:AppProgressBar Progress="0.8" Tone="Success" BarHeight="12" /&gt;
/// </code>
/// Customization: Tone · AccentColor (fill) · TrackColor · BarHeight · IsAnimated.
/// </summary>
public class AppProgressBar : ContentView
{
    public static readonly BindableProperty ProgressProperty = BindableProperty.Create(
        nameof(Progress), typeof(double), typeof(AppProgressBar), 0d,
        coerceValue: (_, v) => Math.Clamp((double)v, 0, 1),
        propertyChanged: (b, o, n) => ((AppProgressBar)b).ApplyProgress((double)o, (double)n));

    public static readonly BindableProperty ToneProperty = BindableProperty.Create(
        nameof(Tone), typeof(Tone), typeof(AppProgressBar), Tone.Primary,
        propertyChanged: (b, _, _) => ((AppProgressBar)b).ApplyColors());

    public static readonly BindableProperty AccentColorProperty = BindableProperty.Create(
        nameof(AccentColor), typeof(Color), typeof(AppProgressBar), null,
        propertyChanged: (b, _, _) => ((AppProgressBar)b).ApplyColors());

    public static readonly BindableProperty TrackColorProperty = BindableProperty.Create(
        nameof(TrackColor), typeof(Color), typeof(AppProgressBar), null,
        propertyChanged: (b, _, _) => ((AppProgressBar)b).ApplyColors());

    public static readonly BindableProperty BarHeightProperty = BindableProperty.Create(
        nameof(BarHeight), typeof(double), typeof(AppProgressBar), 8d,
        propertyChanged: (b, _, _) => ((AppProgressBar)b).ApplyShape());

    public static readonly BindableProperty IsAnimatedProperty = BindableProperty.Create(
        nameof(IsAnimated), typeof(bool), typeof(AppProgressBar), true);

    private readonly Border _track = new() { StrokeThickness = 0 };
    private readonly BoxView _fill = new() { AnchorX = 0, ScaleX = 0, HorizontalOptions = LayoutOptions.Fill };

    public AppProgressBar()
    {
        _track.Content = _fill; // the track's rounded shape clips the fill
        Content = _track;
        ApplyShape();
        ApplyColors();
    }

    /// <summary>0..1</summary>
    public double Progress { get => (double)GetValue(ProgressProperty); set => SetValue(ProgressProperty, value); }
    public Tone Tone { get => (Tone)GetValue(ToneProperty); set => SetValue(ToneProperty, value); }
    public Color? AccentColor { get => (Color?)GetValue(AccentColorProperty); set => SetValue(AccentColorProperty, value); }
    public Color? TrackColor { get => (Color?)GetValue(TrackColorProperty); set => SetValue(TrackColorProperty, value); }
    public double BarHeight { get => (double)GetValue(BarHeightProperty); set => SetValue(BarHeightProperty, value); }
    public bool IsAnimated { get => (bool)GetValue(IsAnimatedProperty); set => SetValue(IsAnimatedProperty, value); }

    private void ApplyShape()
    {
        _track.HeightRequest = BarHeight;
        _track.StrokeShape = new RoundRectangle { CornerRadius = BarHeight / 2 };
    }

    private void ApplyColors()
    {
        _track.SetColor(BackgroundColorProperty, TrackColor, "SurfaceMuted");
        _fill.SetColor(BoxView.ColorProperty, AccentColor, Tone.Keys().Solid);
    }

    private void ApplyProgress(double from, double to)
    {
        SemanticProperties.SetDescription(this, $"{Math.Round(to * 100)} percent");
        _fill.AbortAnimation("progress");
        if (!IsAnimated || !Motion.IsEnabled)
        {
            _fill.ScaleX = to;
            return;
        }
        new Animation(v => _fill.ScaleX = v, _fill.ScaleX, to, Motion.Standard)
            .Commit(_fill, "progress", length: Motion.Slow);
    }
}
