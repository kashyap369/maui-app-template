using System.Windows.Input;
using AppTemplate.Components.Atoms.Iconography;

namespace AppTemplate.Components.Molecules.Lists;

/// <summary>
/// MOLECULE - settings row = optional icon tile + title/subtitle + switch. Tapping the row toggles it.
/// <code>&lt;ui:SwitchRow Icon="{x:Static ui:Icons.Bell}" Title="Notifications" Subtitle="Push and email" IsToggled="{Binding Notify}" /&gt;</code>
/// Customization: IconTone · IconColor · AccentColor (switch on-color).
/// </summary>
public class SwitchRow : ContentView
{
    public static readonly BindableProperty TitleProperty = BindableProperty.Create(
        nameof(Title), typeof(string), typeof(SwitchRow), string.Empty,
        propertyChanged: (b, _, n) => { var s = (SwitchRow)b; s._title.Text = (string)n; SemanticProperties.SetDescription(s._switch, (string)n); });

    public static readonly BindableProperty SubtitleProperty = BindableProperty.Create(
        nameof(Subtitle), typeof(string), typeof(SwitchRow), null,
        propertyChanged: (b, _, n) => { var s = (SwitchRow)b; s._subtitle.Text = (string?)n; s._subtitle.IsVisible = !string.IsNullOrEmpty((string?)n); });

    public static readonly BindableProperty IconProperty = BindableProperty.Create(
        nameof(Icon), typeof(string), typeof(SwitchRow), null,
        propertyChanged: (b, _, n) => { var s = (SwitchRow)b; s._tile.Icon = (string?)n ?? string.Empty; s._tile.IsVisible = !string.IsNullOrEmpty((string?)n); });

    public static readonly BindableProperty IconToneProperty = BindableProperty.Create(
        nameof(IconTone), typeof(Tone), typeof(SwitchRow), Tone.Neutral,
        propertyChanged: (b, _, n) => ((SwitchRow)b)._tile.Tone = (Tone)n);

    public static readonly BindableProperty IconColorProperty = BindableProperty.Create(
        nameof(IconColor), typeof(Color), typeof(SwitchRow), null,
        propertyChanged: (b, _, n) => ((SwitchRow)b)._tile.AccentColor = (Color?)n);

    public static readonly BindableProperty IsToggledProperty = BindableProperty.Create(
        nameof(IsToggled), typeof(bool), typeof(SwitchRow), false, BindingMode.TwoWay,
        propertyChanged: (b, _, n) => ((SwitchRow)b)._switch.IsToggled = (bool)n);

    public static readonly BindableProperty AccentColorProperty = BindableProperty.Create(
        nameof(AccentColor), typeof(Color), typeof(SwitchRow), null,
        propertyChanged: (b, _, n) => ((SwitchRow)b)._switch.SetColor(Switch.OnColorProperty, (Color?)n, "Primary"));

    public static readonly BindableProperty ToggledCommandProperty = BindableProperty.Create(
        nameof(ToggledCommand), typeof(ICommand), typeof(SwitchRow));

    private readonly IconTile _tile = new() { Tone = Tone.Neutral, IsVisible = false };
    private readonly Label _title = new();
    private readonly Label _subtitle = new() { IsVisible = false };
    private readonly Switch _switch = new() { VerticalOptions = LayoutOptions.Center };

    public SwitchRow()
    {
        _title.SetDynamicResource(StyleProperty, "TextBodyStrong");
        _subtitle.SetDynamicResource(StyleProperty, "TextSecondary");
        _switch.Toggled += (_, e) =>
        {
            IsToggled = e.Value;
            ToggledCommand.TryExecute(e.Value);
        };

        var texts = new VerticalStackLayout { Spacing = 2, VerticalOptions = LayoutOptions.Center, Children = { _title, _subtitle } };
        var grid = new Grid
        {
            Padding = new Thickness(0, 10),
            ColumnSpacing = 12,
            MinimumHeightRequest = 44,
            ColumnDefinitions = [new(GridLength.Auto), new(GridLength.Star), new(GridLength.Auto)],
        };
        grid.Add(_tile, 0);
        grid.Add(texts, 1);
        grid.Add(_switch, 2);
        texts.GestureRecognizers.Add(new TapGestureRecognizer { Command = new Command(() => _switch.IsToggled = !_switch.IsToggled) });
        Content = grid;
    }

    public string Title { get => (string)GetValue(TitleProperty); set => SetValue(TitleProperty, value); }
    public string? Subtitle { get => (string?)GetValue(SubtitleProperty); set => SetValue(SubtitleProperty, value); }
    public string? Icon { get => (string?)GetValue(IconProperty); set => SetValue(IconProperty, value); }
    public Tone IconTone { get => (Tone)GetValue(IconToneProperty); set => SetValue(IconToneProperty, value); }
    public Color? IconColor { get => (Color?)GetValue(IconColorProperty); set => SetValue(IconColorProperty, value); }
    public bool IsToggled { get => (bool)GetValue(IsToggledProperty); set => SetValue(IsToggledProperty, value); }
    public Color? AccentColor { get => (Color?)GetValue(AccentColorProperty); set => SetValue(AccentColorProperty, value); }
    public ICommand? ToggledCommand { get => (ICommand?)GetValue(ToggledCommandProperty); set => SetValue(ToggledCommandProperty, value); }
}
