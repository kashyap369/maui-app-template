using System.Globalization;
using AppTemplate.Components.Atoms.Surfaces;

namespace AppTemplate.Components.Molecules.Cards;

/// <summary>Chart type drawn by <see cref="ChartCard"/>.</summary>
public enum ChartKind { Line, Bar, Donut }

/// <summary>One value of a chart. <paramref name="Color"/> overrides the series / slice color.</summary>
public sealed record ChartPoint(string Label, double Value, Color? Color = null);

/// <summary>
/// MOLECULE - a Card with a title, an optional headline value and a small chart (line, bar or donut), drawn with
/// Microsoft.Maui.Graphics (no chart package). Colors come from tokens and redraw when the theme changes.
/// <code>
/// &lt;ui:ChartCard Title="Revenue" Subtitle="Last 7 days" Value="$12,480" Kind="Line" Points="{Binding Revenue}" /&gt;
/// &lt;ui:ChartCard Title="Orders" Kind="Bar" Points="{Binding Orders}" SeriesTone="Success" /&gt;
/// &lt;ui:ChartCard Title="Traffic" Kind="Donut" Points="{Binding Sources}" CenterText="4.2k" /&gt;
/// </code>
/// Customization: Kind · SeriesTone / AccentColor (series) · ChartHeight · ShowLabels (axis labels / donut legend) ·
/// ShowGrid · CenterText (donut) · ValueFormat (legend numbers) + all Card props (CardColor, CornerRadius, …).
/// Donut slices cycle through the tone colors unless a point sets its own Color.
/// </summary>
public class ChartCard : Card
{
    public static readonly BindableProperty TitleProperty = BindableProperty.Create(
        nameof(Title), typeof(string), typeof(ChartCard), null,
        propertyChanged: (b, _, _) => ((ChartCard)b).UpdateHeader());

    public static readonly BindableProperty SubtitleProperty = BindableProperty.Create(
        nameof(Subtitle), typeof(string), typeof(ChartCard), null,
        propertyChanged: (b, _, _) => ((ChartCard)b).UpdateHeader());

    /// <summary>Headline number shown at the header's end ("$12,480").</summary>
    public static readonly BindableProperty ValueProperty = BindableProperty.Create(
        nameof(Value), typeof(string), typeof(ChartCard), null,
        propertyChanged: (b, _, _) => ((ChartCard)b).UpdateHeader());

    public static readonly BindableProperty KindProperty = BindableProperty.Create(
        nameof(Kind), typeof(ChartKind), typeof(ChartCard), ChartKind.Line,
        propertyChanged: (b, _, _) => ((ChartCard)b).Refresh());

    public static readonly BindableProperty PointsProperty = BindableProperty.Create(
        nameof(Points), typeof(IEnumerable<ChartPoint>), typeof(ChartCard), null,
        propertyChanged: (b, _, _) => ((ChartCard)b).Refresh());

    public static readonly BindableProperty SeriesToneProperty = BindableProperty.Create(
        nameof(SeriesTone), typeof(Tone), typeof(ChartCard), Components.Tone.Primary,
        propertyChanged: (b, _, _) => ((ChartCard)b).Refresh());

    public static readonly BindableProperty AccentColorProperty = BindableProperty.Create(
        nameof(AccentColor), typeof(Color), typeof(ChartCard), null,
        propertyChanged: (b, _, _) => ((ChartCard)b).Refresh());

    public static readonly BindableProperty ChartHeightProperty = BindableProperty.Create(
        nameof(ChartHeight), typeof(double), typeof(ChartCard), 160d,
        propertyChanged: (b, _, _) => ((ChartCard)b).Refresh());

    public static readonly BindableProperty ShowLabelsProperty = BindableProperty.Create(
        nameof(ShowLabels), typeof(bool), typeof(ChartCard), true,
        propertyChanged: (b, _, _) => ((ChartCard)b).Refresh());

    public static readonly BindableProperty ShowGridProperty = BindableProperty.Create(
        nameof(ShowGrid), typeof(bool), typeof(ChartCard), true,
        propertyChanged: (b, _, _) => ((ChartCard)b).Refresh());

    /// <summary>Text in the donut hole (e.g. the total). Null = the sum of the values.</summary>
    public static readonly BindableProperty CenterTextProperty = BindableProperty.Create(
        nameof(CenterText), typeof(string), typeof(ChartCard), null,
        propertyChanged: (b, _, _) => ((ChartCard)b).Refresh());

    /// <summary>.NET number format for legend values and the default donut center ("N0", "C0", "0.#").</summary>
    public static readonly BindableProperty ValueFormatProperty = BindableProperty.Create(
        nameof(ValueFormat), typeof(string), typeof(ChartCard), "N0",
        propertyChanged: (b, _, _) => ((ChartCard)b).Refresh());

    private static readonly Tone[] SliceTones = [Components.Tone.Primary, Components.Tone.Info, Components.Tone.Success, Components.Tone.Warning, Components.Tone.Danger, Components.Tone.Neutral];

    private readonly Label _title = new();
    private readonly Label _subtitle = new() { IsVisible = false };
    private readonly Label _value = new() { IsVisible = false, VerticalOptions = LayoutOptions.Start, HorizontalTextAlignment = TextAlignment.End };
    private readonly Grid _header = new() { ColumnDefinitions = [new(GridLength.Star), new(GridLength.Auto)], ColumnSpacing = 12 };
    private readonly ChartDrawable _drawable = new();
    private readonly GraphicsView _canvas;
    private readonly Label _center = new() { HorizontalTextAlignment = TextAlignment.Center, VerticalTextAlignment = TextAlignment.Center, IsVisible = false };
    private readonly Grid _chart = new();
    private readonly VerticalStackLayout _legend = new() { Spacing = 6, IsVisible = false };

    public ChartCard()
    {
        _title.SetDynamicResource(StyleProperty, "TextBodyStrong");
        _subtitle.SetDynamicResource(StyleProperty, "TextCaption");
        _value.SetDynamicResource(StyleProperty, "TextTitle3");
        _center.SetDynamicResource(StyleProperty, "TextTitle3");
        _header.Add(new VerticalStackLayout { Spacing = 2, Children = { _title, _subtitle } }, 0);
        _header.Add(_value, 1);

        _canvas = new GraphicsView { Drawable = _drawable, BackgroundColor = Colors.Transparent };
        _chart.Add(_canvas);
        _chart.Add(_center);
        Content = new VerticalStackLayout { Spacing = 12, Children = { _header, _chart, _legend } };

        // Drawn colors are resolved values (not DynamicResource), so redraw when the theme changes.
        Loaded += (_, _) => { Tokens.ThemeChanged += OnThemeChanged; Refresh(); };
        Unloaded += (_, _) => Tokens.ThemeChanged -= OnThemeChanged;
        Refresh();
    }

    public string? Title { get => (string?)GetValue(TitleProperty); set => SetValue(TitleProperty, value); }
    public string? Subtitle { get => (string?)GetValue(SubtitleProperty); set => SetValue(SubtitleProperty, value); }
    public string? Value { get => (string?)GetValue(ValueProperty); set => SetValue(ValueProperty, value); }
    public ChartKind Kind { get => (ChartKind)GetValue(KindProperty); set => SetValue(KindProperty, value); }
    public IEnumerable<ChartPoint>? Points { get => (IEnumerable<ChartPoint>?)GetValue(PointsProperty); set => SetValue(PointsProperty, value); }
    /// <summary>Series color for line / bar (Card.Tone still tints the card surface).</summary>
    public Tone SeriesTone { get => (Tone)GetValue(SeriesToneProperty); set => SetValue(SeriesToneProperty, value); }
    public Color? AccentColor { get => (Color?)GetValue(AccentColorProperty); set => SetValue(AccentColorProperty, value); }
    public double ChartHeight { get => (double)GetValue(ChartHeightProperty); set => SetValue(ChartHeightProperty, value); }
    public bool ShowLabels { get => (bool)GetValue(ShowLabelsProperty); set => SetValue(ShowLabelsProperty, value); }
    public bool ShowGrid { get => (bool)GetValue(ShowGridProperty); set => SetValue(ShowGridProperty, value); }
    public string? CenterText { get => (string?)GetValue(CenterTextProperty); set => SetValue(CenterTextProperty, value); }
    public string ValueFormat { get => (string)GetValue(ValueFormatProperty); set => SetValue(ValueFormatProperty, value); }

    private void OnThemeChanged(object? sender, EventArgs e) => Refresh();

    private void UpdateHeader()
    {
        _title.Text = Title;
        _title.IsVisible = !string.IsNullOrEmpty(Title);
        _subtitle.Text = Subtitle;
        _subtitle.IsVisible = !string.IsNullOrEmpty(Subtitle);
        _value.Text = Value;
        _value.IsVisible = !string.IsNullOrEmpty(Value);
        _header.IsVisible = _title.IsVisible || _subtitle.IsVisible || _value.IsVisible;
        UpdateDescription();
    }

    private string Format(double value) => value.ToString(ValueFormat, CultureInfo.CurrentCulture);

    private Color SliceColor(ChartPoint point, int index) =>
        point.Color ?? (index == 0 && AccentColor is not null ? AccentColor : Tokens.Color(SliceTones[index % SliceTones.Length].Keys().Solid));

    private void Refresh()
    {
        var points = Points?.ToList() ?? [];
        var donut = Kind == ChartKind.Donut;

        _drawable.Kind = Kind;
        _drawable.Points = points;
        _drawable.ShowLabels = ShowLabels && !donut;
        _drawable.ShowGrid = ShowGrid;
        _drawable.Accent = AccentColor ?? Tokens.Color(SeriesTone.Keys().Solid);
        _drawable.Grid = Tokens.Color("Border");
        _drawable.Text = Tokens.Color("TextSecondary");
        _drawable.Track = Tokens.Color("SurfaceMuted");
        _drawable.SliceColors = points.Select(SliceColor).ToList();

        _chart.HeightRequest = ChartHeight;
        _chart.WidthRequest = donut ? ChartHeight : -1;
        _chart.HorizontalOptions = donut ? LayoutOptions.Center : LayoutOptions.Fill;
        _center.IsVisible = donut;
        _center.Text = CenterText ?? Format(points.Sum(p => p.Value));

        BuildLegend(points, donut && ShowLabels);
        UpdateDescription();
        _canvas.Invalidate();
    }

    private void BuildLegend(List<ChartPoint> points, bool show)
    {
        _legend.Children.Clear();
        _legend.IsVisible = show && points.Count > 0;
        if (!_legend.IsVisible) return;
        var total = points.Sum(p => Math.Max(0, p.Value));
        for (var i = 0; i < points.Count; i++)
        {
            var p = points[i];
            var dot = new BoxView { WidthRequest = 10, HeightRequest = 10, CornerRadius = 5, Color = SliceColor(p, i), VerticalOptions = LayoutOptions.Center };
            var name = new Label { Text = p.Label, VerticalOptions = LayoutOptions.Center };
            name.SetDynamicResource(StyleProperty, "TextBody");
            var pct = total > 0 ? Math.Max(0, p.Value) / total : 0;
            var value = new Label { Text = $"{Format(p.Value)} · {pct.ToString("P0", CultureInfo.CurrentCulture)}", VerticalOptions = LayoutOptions.Center };
            value.SetDynamicResource(StyleProperty, "TextSecondary");
            var row = new Grid { ColumnSpacing = 8, ColumnDefinitions = [new(GridLength.Auto), new(GridLength.Star), new(GridLength.Auto)] };
            row.Add(dot, 0);
            row.Add(name, 1);
            row.Add(value, 2);
            _legend.Children.Add(row);
        }
    }

    private void UpdateDescription()
    {
        var points = Points?.ToList() ?? [];
        var data = string.Join(", ", points.Select(p => $"{p.Label} {Format(p.Value)}"));
        var kind = Kind switch { ChartKind.Bar => "bar chart", ChartKind.Donut => "donut chart", _ => "line chart" };
        SemanticProperties.SetDescription(_canvas,
            string.Join(". ", new[] { Title, Value, $"{kind}: {data}" }.Where(s => !string.IsNullOrEmpty(s))));
    }

    private sealed class ChartDrawable : IDrawable
    {
        private const float LabelBand = 20;

        public ChartKind Kind { get; set; }
        public IReadOnlyList<ChartPoint> Points { get; set; } = [];
        public IReadOnlyList<Color> SliceColors { get; set; } = [];
        public bool ShowLabels { get; set; }
        public bool ShowGrid { get; set; }
        public Color Accent { get; set; } = Colors.Blue;
        public Color Grid { get; set; } = Colors.LightGray;
        public Color Text { get; set; } = Colors.Gray;
        public Color Track { get; set; } = Colors.LightGray;

        public void Draw(ICanvas canvas, RectF rect)
        {
            if (Kind == ChartKind.Donut) { DrawDonut(canvas, rect); return; }
            if (Points.Count == 0) return;

            var plot = new RectF(rect.X, rect.Y + 6, rect.Width, rect.Height - 6 - (ShowLabels ? LabelBand : 0));
            var max = NiceMax(Points.Max(p => p.Value));
            float Y(double v) => plot.Bottom - (float)(Math.Max(0, v) / max) * plot.Height;

            if (ShowGrid)
            {
                canvas.StrokeColor = Grid;
                canvas.StrokeSize = 1;
                canvas.StrokeDashPattern = [4, 4];
                for (var i = 0; i <= 3; i++)
                {
                    var y = plot.Top + plot.Height * i / 3f;
                    canvas.DrawLine(plot.Left, y, plot.Right, y);
                }
                canvas.StrokeDashPattern = null;
            }

            if (Kind == ChartKind.Bar) DrawBars(canvas, plot, Y);
            else DrawLine(canvas, plot, Y);
        }

        private void DrawBars(ICanvas canvas, RectF plot, Func<double, float> y)
        {
            var slot = plot.Width / Points.Count;
            var bar = Math.Min(slot * 0.6f, 36);
            for (var i = 0; i < Points.Count; i++)
            {
                var cx = plot.Left + slot * (i + 0.5f);
                var top = y(Points[i].Value);
                canvas.FillColor = Points[i].Color ?? Accent;
                canvas.FillRoundedRectangle(cx - bar / 2, top, bar, Math.Max(2, plot.Bottom - top), Math.Min(6, bar / 2), Math.Min(6, bar / 2), 0, 0);
                Label(canvas, Points[i].Label, cx, plot.Bottom);
            }
        }

        private void DrawLine(ICanvas canvas, RectF plot, Func<double, float> y)
        {
            // Points sit at the centers of equal slots, so labels line up the same way as bars.
            var slot = plot.Width / Points.Count;
            var xs = Enumerable.Range(0, Points.Count).Select(i => plot.Left + slot * (i + 0.5f)).ToArray();
            var line = new PathF();
            var area = new PathF();
            for (var i = 0; i < Points.Count; i++)
            {
                var pt = new PointF(xs[i], y(Points[i].Value));
                if (i == 0) { line.MoveTo(pt); area.MoveTo(xs[i], plot.Bottom); }
                else line.LineTo(pt);
                area.LineTo(pt);
                Label(canvas, Points[i].Label, xs[i], plot.Bottom);
            }
            area.LineTo(xs[^1], plot.Bottom);
            area.Close();

            canvas.FillColor = Accent.WithAlpha(0.12f);
            canvas.FillPath(area);
            canvas.StrokeColor = Accent;
            canvas.StrokeSize = 2.5f;
            canvas.StrokeLineJoin = LineJoin.Round;
            canvas.StrokeLineCap = LineCap.Round;
            canvas.DrawPath(line);

            // Emphasize the latest value.
            var last = new PointF(xs[^1], y(Points[^1].Value));
            canvas.FillColor = Accent;
            canvas.FillCircle(last, 4.5f);
        }

        private void DrawDonut(ICanvas canvas, RectF rect)
        {
            const float thickness = 18;
            var size = Math.Min(rect.Width, rect.Height) - thickness;
            var box = new RectF(rect.Center.X - size / 2, rect.Center.Y - size / 2, size, size);
            canvas.StrokeSize = thickness;
            canvas.StrokeLineCap = LineCap.Butt;
            canvas.StrokeColor = Track;
            canvas.DrawEllipse(box);

            var total = Points.Sum(p => Math.Max(0, p.Value));
            if (total <= 0) return;
            var gap = Points.Count(p => p.Value > 0) > 1 ? 1.5f : 0f;   // degrees between slices
            var start = 0d;
            for (var i = 0; i < Points.Count; i++)
            {
                var share = Math.Max(0, Points[i].Value) / total;
                if (share <= 0) continue;
                canvas.StrokeColor = i < SliceColors.Count ? SliceColors[i] : Accent;
                if (share >= 0.999) { canvas.DrawEllipse(box); return; }
                // 90° = 12 o'clock; sweep clockwise.
                var from = 90 - (float)(start * 360) - gap / 2;
                var to = 90 - (float)((start + share) * 360) + gap / 2;
                canvas.DrawArc(box, from, to, clockwise: true, closed: false);
                start += share;
            }
        }

        private void Label(ICanvas canvas, string text, float cx, float bottom)
        {
            if (!ShowLabels || string.IsNullOrEmpty(text)) return;
            canvas.FontColor = Text;
            canvas.FontSize = 11;
            canvas.DrawString(text, cx - 40, bottom + 4, 80, LabelBand - 4, HorizontalAlignment.Center, VerticalAlignment.Center);
        }

        /// <summary>Round the top of the scale up to 1, 2, 2.5 or 5 × 10ⁿ so grid lines land on friendly values.</summary>
        private static double NiceMax(double max)
        {
            if (max <= 0) return 1;
            var magnitude = Math.Pow(10, Math.Floor(Math.Log10(max)));
            foreach (var step in new[] { 1, 2, 2.5, 5, 10 })
                if (step * magnitude >= max) return step * magnitude;
            return 10 * magnitude;
        }
    }
}
