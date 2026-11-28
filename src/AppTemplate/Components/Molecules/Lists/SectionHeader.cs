using System.Windows.Input;
using AppTemplate.Components.Atoms.Typography;

namespace AppTemplate.Components.Molecules.Lists;

/// <summary>
/// MOLECULE - section title + optional subtitle + optional action link ("Recent orders · See all").
/// <code>
/// &lt;ui:SectionHeader Title="Recent orders" ActionText="See all" ActionCommand="{Binding SeeAllCommand}" /&gt;
/// &lt;ui:SectionHeader Title="Appearance" IsCompact="True" /&gt;   (small caps overline style)
/// </code>
/// Customization: IsCompact · TitleColor · ActionColor.
/// </summary>
public class SectionHeader : ContentView
{
    public static readonly BindableProperty TitleProperty = BindableProperty.Create(
        nameof(Title), typeof(string), typeof(SectionHeader), string.Empty,
        propertyChanged: (b, _, n) => ((SectionHeader)b)._title.Text = (string)n);

    public static readonly BindableProperty SubtitleProperty = BindableProperty.Create(
        nameof(Subtitle), typeof(string), typeof(SectionHeader), null,
        propertyChanged: (b, _, n) => { var s = (SectionHeader)b; s._subtitle.Text = (string?)n; s._subtitle.IsVisible = !string.IsNullOrEmpty((string?)n); });

    public static readonly BindableProperty ActionTextProperty = BindableProperty.Create(
        nameof(ActionText), typeof(string), typeof(SectionHeader), null,
        propertyChanged: (b, _, n) => { var s = (SectionHeader)b; s._action.Text = (string?)n; s._action.IsVisible = !string.IsNullOrEmpty((string?)n); });

    public static readonly BindableProperty ActionCommandProperty = BindableProperty.Create(
        nameof(ActionCommand), typeof(ICommand), typeof(SectionHeader), null,
        propertyChanged: (b, _, n) => ((SectionHeader)b)._action.Command = (ICommand?)n);

    public static readonly BindableProperty IsCompactProperty = BindableProperty.Create(
        nameof(IsCompact), typeof(bool), typeof(SectionHeader), false,
        propertyChanged: (b, _, n) => ((SectionHeader)b)._title.SetDynamicResource(StyleProperty, (bool)n ? "TextOverline" : "TextTitle3"));

    public static readonly BindableProperty TitleColorProperty = BindableProperty.Create(
        nameof(TitleColor), typeof(Color), typeof(SectionHeader), null,
        propertyChanged: (b, _, n) => { var t = ((SectionHeader)b)._title; if (n is Color c) t.TextColor = c; else t.ClearValue(Label.TextColorProperty); });

    public static readonly BindableProperty ActionColorProperty = BindableProperty.Create(
        nameof(ActionColor), typeof(Color), typeof(SectionHeader), null,
        propertyChanged: (b, _, n) => { var a = ((SectionHeader)b)._action; if (n is Color c) a.TextColor = c; else a.ClearValue(Label.TextColorProperty); });

    private readonly Label _title = new();
    private readonly Label _subtitle = new() { IsVisible = false };
    private readonly AppLink _action = new() { IsVisible = false, HorizontalOptions = LayoutOptions.End };

    public SectionHeader()
    {
        _title.SetDynamicResource(StyleProperty, "TextTitle3");
        _subtitle.SetDynamicResource(StyleProperty, "TextSecondary");
        var texts = new VerticalStackLayout { Spacing = 2, VerticalOptions = LayoutOptions.Center, Children = { _title, _subtitle } };
        var grid = new Grid { ColumnDefinitions = [new(GridLength.Star), new(GridLength.Auto)] };
        grid.Add(texts, 0);
        grid.Add(_action, 1);
        Content = grid;
    }

    public string Title { get => (string)GetValue(TitleProperty); set => SetValue(TitleProperty, value); }
    public string? Subtitle { get => (string?)GetValue(SubtitleProperty); set => SetValue(SubtitleProperty, value); }
    public string? ActionText { get => (string?)GetValue(ActionTextProperty); set => SetValue(ActionTextProperty, value); }
    public ICommand? ActionCommand { get => (ICommand?)GetValue(ActionCommandProperty); set => SetValue(ActionCommandProperty, value); }
    public bool IsCompact { get => (bool)GetValue(IsCompactProperty); set => SetValue(IsCompactProperty, value); }
    public Color? TitleColor { get => (Color?)GetValue(TitleColorProperty); set => SetValue(TitleColorProperty, value); }
    public Color? ActionColor { get => (Color?)GetValue(ActionColorProperty); set => SetValue(ActionColorProperty, value); }
}
