using AppTemplate.Components.Atoms.Feedback;

namespace AppTemplate.Components.Molecules.Data;

/// <summary>
/// MOLECULE - title + value text + progress bar (storage used, goal progress, upload, profile completeness).
/// <code>
/// &lt;ui:LabeledProgress Title="Storage" Progress="0.72" ValueText="7.2 of 10 GB" Tone="Warning" /&gt;
/// </code>
/// Customization: Tone · AccentColor · BarHeight · ValueText (defaults to percentage).
/// </summary>
public class LabeledProgress : ContentView
{
    public static readonly BindableProperty TitleProperty = BindableProperty.Create(
        nameof(Title), typeof(string), typeof(LabeledProgress), string.Empty,
        propertyChanged: (b, _, n) => ((LabeledProgress)b)._title.Text = (string)n);

    public static readonly BindableProperty ProgressProperty = BindableProperty.Create(
        nameof(Progress), typeof(double), typeof(LabeledProgress), 0d,
        propertyChanged: (b, _, _) => ((LabeledProgress)b).Update());

    public static readonly BindableProperty ValueTextProperty = BindableProperty.Create(
        nameof(ValueText), typeof(string), typeof(LabeledProgress), null,
        propertyChanged: (b, _, _) => ((LabeledProgress)b).Update());

    public static readonly BindableProperty ToneProperty = BindableProperty.Create(
        nameof(Tone), typeof(Tone), typeof(LabeledProgress), Tone.Primary,
        propertyChanged: (b, _, n) => ((LabeledProgress)b)._bar.Tone = (Tone)n);

    public static readonly BindableProperty AccentColorProperty = BindableProperty.Create(
        nameof(AccentColor), typeof(Color), typeof(LabeledProgress), null,
        propertyChanged: (b, _, n) => ((LabeledProgress)b)._bar.AccentColor = (Color?)n);

    public static readonly BindableProperty BarHeightProperty = BindableProperty.Create(
        nameof(BarHeight), typeof(double), typeof(LabeledProgress), 8d,
        propertyChanged: (b, _, n) => ((LabeledProgress)b)._bar.BarHeight = (double)n);

    private readonly Label _title = new();
    private readonly Label _value = new() { HorizontalTextAlignment = TextAlignment.End };
    private readonly AppProgressBar _bar = new();

    public LabeledProgress()
    {
        _title.SetDynamicResource(StyleProperty, "TextLabel");
        _value.SetDynamicResource(StyleProperty, "TextSecondary");
        var header = new Grid { ColumnDefinitions = [new(GridLength.Star), new(GridLength.Auto)] };
        header.Add(_title, 0);
        header.Add(_value, 1);
        Content = new VerticalStackLayout { Spacing = 8, Children = { header, _bar } };
        Update();
    }

    public string Title { get => (string)GetValue(TitleProperty); set => SetValue(TitleProperty, value); }
    public double Progress { get => (double)GetValue(ProgressProperty); set => SetValue(ProgressProperty, value); }
    public string? ValueText { get => (string?)GetValue(ValueTextProperty); set => SetValue(ValueTextProperty, value); }
    public Tone Tone { get => (Tone)GetValue(ToneProperty); set => SetValue(ToneProperty, value); }
    public Color? AccentColor { get => (Color?)GetValue(AccentColorProperty); set => SetValue(AccentColorProperty, value); }
    public double BarHeight { get => (double)GetValue(BarHeightProperty); set => SetValue(BarHeightProperty, value); }

    private void Update()
    {
        _bar.Progress = Progress;
        _value.Text = ValueText ?? $"{Math.Round(Math.Clamp(Progress, 0, 1) * 100)}%";
    }
}
