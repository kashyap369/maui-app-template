using AppTemplate.Components.Atoms.Iconography;
using AppTemplate.Components.Atoms.Surfaces;

namespace AppTemplate.Components.Molecules.Cards;

/// <summary>UI-level trend. Shared UI never depends on feature models; ViewModels map to this.</summary>
public enum StatTrend { Neutral, Up, Down }

/// <summary>
/// <code>
/// &lt;ui:StatCard Title="Revenue" Value="$12,480" Icon="{x:Static ui:Icons.Wallet}" Trend="+4.2%" TrendDirection="Up" /&gt;
/// &lt;ui:StatCard Title="Calories" Value="1,840" Icon="{x:Static ui:Icons.Flame}" IconTone="Warning" /&gt;
/// </code>
/// Customization: IconTone · IconColor · ValueColor · plus every Card property (Tone, CardColor, CornerRadius, IsElevated…).
/// </summary>
public partial class StatCard : Card
{
    public static readonly BindableProperty TitleProperty = BindableProperty.Create(
        nameof(Title), typeof(string), typeof(StatCard), string.Empty,
        propertyChanged: (b, _, _) => ((StatCard)b).Update());

    public static readonly BindableProperty ValueProperty = BindableProperty.Create(
        nameof(Value), typeof(string), typeof(StatCard), string.Empty,
        propertyChanged: (b, _, _) => ((StatCard)b).Update());

    public static readonly BindableProperty IconProperty = BindableProperty.Create(
        nameof(Icon), typeof(string), typeof(StatCard), Icons.ChartColumn,
        propertyChanged: (b, _, n) => ((StatCard)b).IconView.Icon = (string)n);

    public static readonly BindableProperty IconToneProperty = BindableProperty.Create(
        nameof(IconTone), typeof(Tone), typeof(StatCard), Components.Tone.Primary,
        propertyChanged: (b, _, n) => ((StatCard)b).IconView.Tone = (Tone)n);

    public static readonly BindableProperty IconColorProperty = BindableProperty.Create(
        nameof(IconColor), typeof(Color), typeof(StatCard), null,
        propertyChanged: (b, _, n) => ((StatCard)b).IconView.AccentColor = (Color?)n);

    public static readonly BindableProperty ValueColorProperty = BindableProperty.Create(
        nameof(ValueColor), typeof(Color), typeof(StatCard), null,
        propertyChanged: (b, _, n) => ((StatCard)b).ValueLabel.SetColor(Label.TextColorProperty, (Color?)n, "TextPrimary"));

    public static readonly BindableProperty TrendProperty = BindableProperty.Create(
        nameof(Trend), typeof(string), typeof(StatCard), null,
        propertyChanged: (b, _, _) => ((StatCard)b).UpdateTrend());

    public static readonly BindableProperty TrendDirectionProperty = BindableProperty.Create(
        nameof(TrendDirection), typeof(StatTrend), typeof(StatCard), StatTrend.Neutral,
        propertyChanged: (b, _, _) => ((StatCard)b).UpdateTrend());

    public StatCard()
    {
        InitializeComponent();
        IconView.Icon = Icon;
    }

    public string Title { get => (string)GetValue(TitleProperty); set => SetValue(TitleProperty, value); }
    public string Value { get => (string)GetValue(ValueProperty); set => SetValue(ValueProperty, value); }
    public string Icon { get => (string)GetValue(IconProperty); set => SetValue(IconProperty, value); }
    public Tone IconTone { get => (Tone)GetValue(IconToneProperty); set => SetValue(IconToneProperty, value); }
    public Color? IconColor { get => (Color?)GetValue(IconColorProperty); set => SetValue(IconColorProperty, value); }
    public Color? ValueColor { get => (Color?)GetValue(ValueColorProperty); set => SetValue(ValueColorProperty, value); }
    public string? Trend { get => (string?)GetValue(TrendProperty); set => SetValue(TrendProperty, value); }
    public StatTrend TrendDirection { get => (StatTrend)GetValue(TrendDirectionProperty); set => SetValue(TrendDirectionProperty, value); }

    private void Update()
    {
        TitleLabel.Text = Title;
        ValueLabel.Text = Value;
        SemanticProperties.SetDescription(this, $"{Title}: {Value}{(Trend is null ? string.Empty : $", {Trend}")}");
    }

    private void UpdateTrend()
    {
        TrendBadge.IsVisible = !string.IsNullOrEmpty(Trend);
        TrendBadge.Text = Trend ?? string.Empty;
        (TrendBadge.Tone, TrendBadge.Icon) = TrendDirection switch
        {
            StatTrend.Up => (Components.Tone.Success, Icons.TrendingUp),
            StatTrend.Down => (Components.Tone.Danger, Icons.TrendingDown),
            _ => (Components.Tone.Neutral, (string?)null),
        };
        Update();
    }
}
