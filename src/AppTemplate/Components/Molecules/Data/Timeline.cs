namespace AppTemplate.Components.Molecules.Data;

/// <summary>
/// MOLECULE - a vertical list of <see cref="TimelineItem"/>s built from data (order tracking, activity history).
/// First / last items get their connector ends trimmed automatically.
/// <code>
/// &lt;ui:Timeline ItemsSource="{Binding OrderSteps}" /&gt;      // IEnumerable&lt;TimelineStep&gt;
/// &lt;ui:Timeline ItemsSource="{Binding History}" Tone="Success" TrackColor="{DynamicResource BorderStrong}" /&gt;
/// </code>
/// Customization: Tone · AccentColor · TrackColor (passed to every item).
/// </summary>
public class Timeline : VerticalStackLayout
{
    public static readonly BindableProperty ItemsSourceProperty = BindableProperty.Create(
        nameof(ItemsSource), typeof(IEnumerable<TimelineStep>), typeof(Timeline), null,
        propertyChanged: (b, _, _) => ((Timeline)b).Build());

    public static readonly BindableProperty ToneProperty = BindableProperty.Create(
        nameof(Tone), typeof(Tone), typeof(Timeline), Tone.Primary,
        propertyChanged: (b, _, _) => ((Timeline)b).Build());

    public static readonly BindableProperty AccentColorProperty = BindableProperty.Create(
        nameof(AccentColor), typeof(Color), typeof(Timeline), null,
        propertyChanged: (b, _, _) => ((Timeline)b).Build());

    public static readonly BindableProperty TrackColorProperty = BindableProperty.Create(
        nameof(TrackColor), typeof(Color), typeof(Timeline), null,
        propertyChanged: (b, _, _) => ((Timeline)b).Build());

    public IEnumerable<TimelineStep>? ItemsSource { get => (IEnumerable<TimelineStep>?)GetValue(ItemsSourceProperty); set => SetValue(ItemsSourceProperty, value); }
    public Tone Tone { get => (Tone)GetValue(ToneProperty); set => SetValue(ToneProperty, value); }
    public Color? AccentColor { get => (Color?)GetValue(AccentColorProperty); set => SetValue(AccentColorProperty, value); }
    public Color? TrackColor { get => (Color?)GetValue(TrackColorProperty); set => SetValue(TrackColorProperty, value); }

    private void Build()
    {
        Children.Clear();
        var steps = ItemsSource?.ToList() ?? [];
        for (var i = 0; i < steps.Count; i++)
        {
            var step = steps[i];
            Children.Add(new TimelineItem
            {
                Title = step.Title,
                Subtitle = step.Subtitle,
                Time = step.Time,
                Icon = step.Icon,
                State = step.State,
                Tone = Tone,
                AccentColor = AccentColor,
                TrackColor = TrackColor,
                IsFirst = i == 0,
                IsLast = i == steps.Count - 1,
            });
        }
    }
}
