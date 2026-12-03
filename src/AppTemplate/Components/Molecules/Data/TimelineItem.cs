using AppTemplate.Components.Atoms.Iconography;
using Microsoft.Maui.Controls.Shapes;

namespace AppTemplate.Components.Molecules.Data;

/// <summary>Where a step is: finished, happening now, or still to come.</summary>
public enum TimelineState { Done, Current, Pending }

/// <summary>One step for <see cref="Timeline.ItemsSource"/>.</summary>
public sealed record TimelineStep(string Title, string? Subtitle = null, string? Time = null,
    TimelineState State = TimelineState.Done, string? Icon = null);

/// <summary>
/// MOLECULE - one step of a timeline: marker dot (or icon) + connector line + title / subtitle + time.
/// Stack them yourself, or let <see cref="Timeline"/> build them from data.
/// <code>
/// &lt;ui:TimelineItem Title="Order placed" Time="09:12" State="Done" IsFirst="True" /&gt;
/// &lt;ui:TimelineItem Title="Out for delivery" Subtitle="Courier: Ravi" Icon="{x:Static ui:Icons.Truck}" State="Current" /&gt;
/// &lt;ui:TimelineItem Title="Delivered" State="Pending" IsLast="True" /&gt;
/// </code>
/// Customization: Tone (marker + finished line) · AccentColor · TrackColor (line still to go) · Icon.
/// </summary>
public class TimelineItem : Grid
{
    private const double MarkerColumn = 28;

    public static readonly BindableProperty TitleProperty = BindableProperty.Create(
        nameof(Title), typeof(string), typeof(TimelineItem), null,
        propertyChanged: (b, _, _) => ((TimelineItem)b).UpdateText());

    public static readonly BindableProperty SubtitleProperty = BindableProperty.Create(
        nameof(Subtitle), typeof(string), typeof(TimelineItem), null,
        propertyChanged: (b, _, _) => ((TimelineItem)b).UpdateText());

    public static readonly BindableProperty TimeProperty = BindableProperty.Create(
        nameof(Time), typeof(string), typeof(TimelineItem), null,
        propertyChanged: (b, _, _) => ((TimelineItem)b).UpdateText());

    /// <summary>Glyph inside a larger marker. Null = a small dot.</summary>
    public static readonly BindableProperty IconProperty = BindableProperty.Create(
        nameof(Icon), typeof(string), typeof(TimelineItem), null,
        propertyChanged: (b, _, _) => ((TimelineItem)b).Apply());

    public static readonly BindableProperty StateProperty = BindableProperty.Create(
        nameof(State), typeof(TimelineState), typeof(TimelineItem), TimelineState.Done,
        propertyChanged: (b, _, _) => { ((TimelineItem)b).Apply(); ((TimelineItem)b).UpdateText(); });

    public static readonly BindableProperty ToneProperty = BindableProperty.Create(
        nameof(Tone), typeof(Tone), typeof(TimelineItem), Tone.Primary,
        propertyChanged: (b, _, _) => ((TimelineItem)b).Apply());

    public static readonly BindableProperty AccentColorProperty = BindableProperty.Create(
        nameof(AccentColor), typeof(Color), typeof(TimelineItem), null,
        propertyChanged: (b, _, _) => ((TimelineItem)b).Apply());

    /// <summary>Line color for the part not reached yet. Null = Border token.</summary>
    public static readonly BindableProperty TrackColorProperty = BindableProperty.Create(
        nameof(TrackColor), typeof(Color), typeof(TimelineItem), null,
        propertyChanged: (b, _, _) => ((TimelineItem)b).Apply());

    /// <summary>Hides the line above the marker.</summary>
    public static readonly BindableProperty IsFirstProperty = BindableProperty.Create(
        nameof(IsFirst), typeof(bool), typeof(TimelineItem), false,
        propertyChanged: (b, _, n) => ((TimelineItem)b)._lineAbove.IsVisible = !(bool)n);

    /// <summary>Hides the line below the marker (and the gap under the text).</summary>
    public static readonly BindableProperty IsLastProperty = BindableProperty.Create(
        nameof(IsLast), typeof(bool), typeof(TimelineItem), false,
        propertyChanged: (b, _, n) => ((TimelineItem)b).ApplyLast((bool)n));

    private readonly BoxView _lineAbove = new() { WidthRequest = 2, HorizontalOptions = LayoutOptions.Center };
    private readonly BoxView _lineBelow = new() { WidthRequest = 2, HorizontalOptions = LayoutOptions.Center };
    private readonly Border _marker = new() { HorizontalOptions = LayoutOptions.Center, VerticalOptions = LayoutOptions.Start };
    private readonly AppIcon _markerIcon = new() { HorizontalOptions = LayoutOptions.Center, VerticalOptions = LayoutOptions.Center };
    private readonly Label _title = new();
    private readonly Label _subtitle = new() { IsVisible = false };
    private readonly Label _time = new() { IsVisible = false, VerticalOptions = LayoutOptions.Start, HorizontalTextAlignment = TextAlignment.End };
    private readonly VerticalStackLayout _text;

    public TimelineItem()
    {
        ColumnSpacing = 12;
        ColumnDefinitions = [new(MarkerColumn), new(GridLength.Star), new(GridLength.Auto)];
        RowDefinitions = [new(GridLength.Auto), new(GridLength.Star)];

        _title.SetDynamicResource(StyleProperty, "TextBodyStrong");
        _subtitle.SetDynamicResource(StyleProperty, "TextSecondary");
        _time.SetDynamicResource(StyleProperty, "TextCaption");
        _marker.Content = _markerIcon;
        _text = new VerticalStackLayout { Spacing = 2, Padding = new Thickness(0, 0, 0, 20), Children = { _title, _subtitle } };

        // Marker column: the line runs through both rows; the marker sits on top of it in row 0.
        this.Add(_lineAbove, 0, 0);
        this.Add(_lineBelow, 0, 0);
        SetRowSpan((IView)_lineBelow, 2);
        this.Add(_marker, 0, 0);
        this.Add(_text, 1, 0);
        SetRowSpan((IView)_text, 2);
        this.Add(_time, 2, 0);
        Apply();
    }

    public string? Title { get => (string?)GetValue(TitleProperty); set => SetValue(TitleProperty, value); }
    public string? Subtitle { get => (string?)GetValue(SubtitleProperty); set => SetValue(SubtitleProperty, value); }
    public string? Time { get => (string?)GetValue(TimeProperty); set => SetValue(TimeProperty, value); }
    public string? Icon { get => (string?)GetValue(IconProperty); set => SetValue(IconProperty, value); }
    public TimelineState State { get => (TimelineState)GetValue(StateProperty); set => SetValue(StateProperty, value); }
    public Tone Tone { get => (Tone)GetValue(ToneProperty); set => SetValue(ToneProperty, value); }
    public Color? AccentColor { get => (Color?)GetValue(AccentColorProperty); set => SetValue(AccentColorProperty, value); }
    public Color? TrackColor { get => (Color?)GetValue(TrackColorProperty); set => SetValue(TrackColorProperty, value); }
    public bool IsFirst { get => (bool)GetValue(IsFirstProperty); set => SetValue(IsFirstProperty, value); }
    public bool IsLast { get => (bool)GetValue(IsLastProperty); set => SetValue(IsLastProperty, value); }

    private void ApplyLast(bool isLast)
    {
        _lineBelow.IsVisible = !isLast;
        _text.Padding = new Thickness(0, 0, 0, isLast ? 0 : 20);
    }

    private void Apply()
    {
        var keys = Tone.Keys();
        var hasIcon = !string.IsNullOrEmpty(Icon);
        var size = hasIcon ? MarkerColumn : 14;
        _marker.WidthRequest = _marker.HeightRequest = size;
        _marker.StrokeShape = new RoundRectangle { CornerRadius = size / 2 };
        // Center a small dot on the first text line (~20 pt high); an icon marker starts at the top.
        var top = hasIcon ? 0d : 3d;
        _marker.Margin = new Thickness(0, top, 0, 0);
        _lineAbove.HeightRequest = top + size / 2;            // top edge -> marker center
        _lineAbove.VerticalOptions = LayoutOptions.Start;
        _lineBelow.Margin = new Thickness(0, top + size / 2, 0, 0); // marker center -> bottom edge
        _markerIcon.IsVisible = hasIcon;
        _markerIcon.Glyph = Icon ?? string.Empty;
        _markerIcon.IconSize = 14;

        switch (State)
        {
            case TimelineState.Done:
                _marker.SetColor(BackgroundColorProperty, AccentColor, keys.Solid);
                _marker.SetColor(Border.StrokeProperty, AccentColor, keys.Solid);
                _marker.StrokeThickness = 0;
                _markerIcon.SetColor(Label.TextColorProperty, AccentColor is null ? null : Atoms.Buttons.AppButton.ReadableOn(AccentColor), keys.OnSolid);
                _lineBelow.SetColor(BoxView.ColorProperty, AccentColor, keys.Solid);
                break;
            case TimelineState.Current:
                _marker.SetColor(BackgroundColorProperty, AccentColor?.WithAlpha(0.15f), hasIcon ? keys.Soft : "Surface");
                _marker.SetColor(Border.StrokeProperty, AccentColor, keys.Solid);
                _marker.StrokeThickness = 2;
                _markerIcon.SetColor(Label.TextColorProperty, AccentColor, keys.OnSoft);
                _lineBelow.SetColor(BoxView.ColorProperty, TrackColor, "Border");
                break;
            default:
                _marker.SetDynamicResource(BackgroundColorProperty, "Surface");
                _marker.SetColor(Border.StrokeProperty, TrackColor, "BorderStrong");
                _marker.StrokeThickness = 2;
                _markerIcon.SetDynamicResource(Label.TextColorProperty, "TextMuted");
                _lineBelow.SetColor(BoxView.ColorProperty, TrackColor, "Border");
                break;
        }
        // The line above shows how far the path got: finished up to here unless this step is still pending.
        if (State == TimelineState.Pending) _lineAbove.SetColor(BoxView.ColorProperty, TrackColor, "Border");
        else _lineAbove.SetColor(BoxView.ColorProperty, AccentColor, keys.Solid);

        if (State == TimelineState.Pending) _title.SetDynamicResource(Label.TextColorProperty, "TextMuted");
        else _title.SetDynamicResource(Label.TextColorProperty, "TextPrimary");   // not ClearValue (see InlineAlert)
    }

    private void UpdateText()
    {
        _title.Text = Title;
        _subtitle.Text = Subtitle;
        _subtitle.IsVisible = !string.IsNullOrEmpty(Subtitle);
        _time.Text = Time;
        _time.IsVisible = !string.IsNullOrEmpty(Time);
        var state = State switch { TimelineState.Done => "done", TimelineState.Current => "in progress", _ => "pending" };
        SemanticProperties.SetDescription(this,
            string.Join(", ", new[] { Title, Subtitle, Time, state }.Where(s => !string.IsNullOrEmpty(s))));
    }
}
