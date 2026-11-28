using System.Windows.Input;
using AppTemplate.Components.Molecules.Forms;

namespace AppTemplate.Components.Organisms.DataDisplay;

/// <summary>
/// ORGANISM - search box + one row of filter chips, the header of most list screens.
/// <code>
/// &lt;ui:FilterBar SearchCommand="{Binding SearchCommand}" Filters="{Binding StatusFilters}"
///               SelectedFilter="{Binding Status}" FilterChangedCommand="{Binding FilterCommand}" /&gt;
/// </code>
/// Customization: ShowSearch · Placeholder · AccentColor (chips) · ChipSize.
/// </summary>
public class FilterBar : ContentView
{
    public static readonly BindableProperty SearchTextProperty = BindableProperty.Create(
        nameof(SearchText), typeof(string), typeof(FilterBar), string.Empty, BindingMode.TwoWay,
        propertyChanged: (b, _, n) => ((FilterBar)b)._search.Text = (string)n);

    public static readonly BindableProperty PlaceholderProperty = BindableProperty.Create(
        nameof(Placeholder), typeof(string), typeof(FilterBar), "Search",
        propertyChanged: (b, _, n) => ((FilterBar)b)._search.Placeholder = (string)n);

    public static readonly BindableProperty SearchCommandProperty = BindableProperty.Create(
        nameof(SearchCommand), typeof(ICommand), typeof(FilterBar), null,
        propertyChanged: (b, _, n) => ((FilterBar)b)._search.SearchCommand = (ICommand?)n);

    public static readonly BindableProperty ShowSearchProperty = BindableProperty.Create(
        nameof(ShowSearch), typeof(bool), typeof(FilterBar), true,
        propertyChanged: (b, _, n) => ((FilterBar)b)._search.IsVisible = (bool)n);

    public static readonly BindableProperty FiltersProperty = BindableProperty.Create(
        nameof(Filters), typeof(IEnumerable<string>), typeof(FilterBar), null,
        propertyChanged: (b, _, n) => { var s = (FilterBar)b; s._chips.ItemsSource = (IEnumerable<string>?)n; s._chips.IsVisible = n is not null; });

    public static readonly BindableProperty SelectedFilterProperty = BindableProperty.Create(
        nameof(SelectedFilter), typeof(string), typeof(FilterBar), null, BindingMode.TwoWay,
        propertyChanged: (b, _, n) => ((FilterBar)b)._chips.SelectedItem = (string?)n);

    public static readonly BindableProperty FilterChangedCommandProperty = BindableProperty.Create(
        nameof(FilterChangedCommand), typeof(ICommand), typeof(FilterBar), null,
        propertyChanged: (b, _, n) => ((FilterBar)b)._chips.SelectionChangedCommand = (ICommand?)n);

    public static readonly BindableProperty AccentColorProperty = BindableProperty.Create(
        nameof(AccentColor), typeof(Color), typeof(FilterBar), null,
        propertyChanged: (b, _, n) => ((FilterBar)b)._chips.AccentColor = (Color?)n);

    public static readonly BindableProperty ChipSizeProperty = BindableProperty.Create(
        nameof(ChipSize), typeof(ControlSize), typeof(FilterBar), ControlSize.Sm,
        propertyChanged: (b, _, n) => ((FilterBar)b)._chips.Size = (ControlSize)n);

    private readonly SearchField _search = new();
    private readonly ChipGroup _chips = new() { IsScrollable = true, Size = ControlSize.Sm, SelectionMode = ChipSelectionMode.Single, IsVisible = false };

    public FilterBar()
    {
        _search.PropertyChanged += (_, e) => { if (e.PropertyName == nameof(SearchField.Text)) SearchText = _search.Text; };
        _chips.PropertyChanged += (_, e) => { if (e.PropertyName == nameof(ChipGroup.SelectedItem)) SelectedFilter = _chips.SelectedItem; };
        Content = new VerticalStackLayout { Spacing = 12, Children = { _search, _chips } };
    }

    public string SearchText { get => (string)GetValue(SearchTextProperty); set => SetValue(SearchTextProperty, value); }
    public string Placeholder { get => (string)GetValue(PlaceholderProperty); set => SetValue(PlaceholderProperty, value); }
    public ICommand? SearchCommand { get => (ICommand?)GetValue(SearchCommandProperty); set => SetValue(SearchCommandProperty, value); }
    public bool ShowSearch { get => (bool)GetValue(ShowSearchProperty); set => SetValue(ShowSearchProperty, value); }
    public IEnumerable<string>? Filters { get => (IEnumerable<string>?)GetValue(FiltersProperty); set => SetValue(FiltersProperty, value); }
    public string? SelectedFilter { get => (string?)GetValue(SelectedFilterProperty); set => SetValue(SelectedFilterProperty, value); }
    public ICommand? FilterChangedCommand { get => (ICommand?)GetValue(FilterChangedCommandProperty); set => SetValue(FilterChangedCommandProperty, value); }
    public Color? AccentColor { get => (Color?)GetValue(AccentColorProperty); set => SetValue(AccentColorProperty, value); }
    public ControlSize ChipSize { get => (ControlSize)GetValue(ChipSizeProperty); set => SetValue(ChipSizeProperty, value); }
}
