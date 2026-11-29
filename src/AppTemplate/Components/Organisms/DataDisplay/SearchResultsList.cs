using System.ComponentModel;
using System.Windows.Input;
using AppTemplate.Components.Atoms.Feedback;
using AppTemplate.Core.Common;

namespace AppTemplate.Components.Organisms.DataDisplay;

/// <summary>
/// ORGANISM - the whole "search a list" screen body: <see cref="FilterBar"/> (search + filter chips) on top,
/// a <see cref="StateView"/> (loading / empty / error) around a virtualized CollectionView with infinite scrolling.
/// It scrolls by itself, so put it in <c>ScreenLayout IsScrollable="False"</c>.
/// <code>
/// &lt;ui:SearchResultsList ItemsSource="{Binding Orders}" State="{Binding State}"
///     SearchText="{Binding Query}" SearchCommand="{Binding SearchCommand}"
///     Filters="{Binding StatusFilters}" SelectedFilter="{Binding Status}"
///     LoadMoreCommand="{Binding LoadMoreCommand}" IsLoadingMore="{Binding IsLoadingMore}"
///     RetryCommand="{Binding LoadCommand}" EmptyTitle="No orders"&gt;
///     &lt;ui:SearchResultsList.ItemTemplate&gt;
///         &lt;DataTemplate x:DataType="m:OrderSummary"&gt;&lt;ui:ListItem Title="{Binding Number}" ... /&gt;&lt;/DataTemplate&gt;
///     &lt;/ui:SearchResultsList.ItemTemplate&gt;
/// &lt;/ui:SearchResultsList&gt;
/// </code>
/// Paging: <see cref="LoadMoreCommand"/> runs when the user is <see cref="RemainingItemsThreshold"/> items from the end
/// and <see cref="IsLoadingMore"/> is false; a spinner shows at the bottom while it is true.
/// Customization: ShowSearch · ItemSpacing · RemainingItemsThreshold · AccentColor (chips) · Header (view above the
/// items, scrolls with them) · all StateView texts.
/// </summary>
public class SearchResultsList : Grid
{
    // ── Items ───────────────────────────────────────────────────────────
    public static readonly BindableProperty ItemsSourceProperty = BindableProperty.Create(
        nameof(ItemsSource), typeof(System.Collections.IEnumerable), typeof(SearchResultsList), null,
        propertyChanged: (b, _, n) => ((SearchResultsList)b)._list.ItemsSource = (System.Collections.IEnumerable?)n);

    public static readonly BindableProperty ItemTemplateProperty = BindableProperty.Create(
        nameof(ItemTemplate), typeof(DataTemplate), typeof(SearchResultsList), null,
        propertyChanged: (b, _, n) => ((SearchResultsList)b)._list.ItemTemplate = (DataTemplate?)n);

    public static readonly BindableProperty ItemSpacingProperty = BindableProperty.Create(
        nameof(ItemSpacing), typeof(double), typeof(SearchResultsList), 8d,
        propertyChanged: (b, _, n) => ((SearchResultsList)b)._list.ItemsLayout = new LinearItemsLayout(ItemsLayoutOrientation.Vertical) { ItemSpacing = (double)n });

    /// <summary>A view above the items that scrolls with them (counts, a banner…).</summary>
    public static readonly BindableProperty HeaderProperty = BindableProperty.Create(
        nameof(Header), typeof(View), typeof(SearchResultsList), null,
        propertyChanged: (b, _, n) => ((SearchResultsList)b)._list.Header = n);

    public static readonly BindableProperty StateProperty = BindableProperty.Create(
        nameof(State), typeof(ScreenState), typeof(SearchResultsList), ScreenState.Content,
        propertyChanged: (b, _, n) => ((SearchResultsList)b)._state.State = (ScreenState)n);

    // ── Paging ──────────────────────────────────────────────────────────
    public static readonly BindableProperty LoadMoreCommandProperty = BindableProperty.Create(
        nameof(LoadMoreCommand), typeof(ICommand), typeof(SearchResultsList));

    public static readonly BindableProperty IsLoadingMoreProperty = BindableProperty.Create(
        nameof(IsLoadingMore), typeof(bool), typeof(SearchResultsList), false,
        propertyChanged: (b, _, n) => { var s = (SearchResultsList)b; s._moreSpinner.IsVisible = s._moreSpinner.IsRunning = (bool)n; });

    public static readonly BindableProperty RemainingItemsThresholdProperty = BindableProperty.Create(
        nameof(RemainingItemsThreshold), typeof(int), typeof(SearchResultsList), 5,
        propertyChanged: (b, _, n) => ((SearchResultsList)b)._list.RemainingItemsThreshold = (int)n);

    // ── Search + filters (forwarded to FilterBar) ───────────────────────
    public static readonly BindableProperty SearchTextProperty = BindableProperty.Create(
        nameof(SearchText), typeof(string), typeof(SearchResultsList), string.Empty, BindingMode.TwoWay,
        propertyChanged: (b, _, n) => { var s = (SearchResultsList)b; if (s._filters.SearchText != (string?)n) s._filters.SearchText = (string)n; });

    public static readonly BindableProperty PlaceholderProperty = BindableProperty.Create(
        nameof(Placeholder), typeof(string), typeof(SearchResultsList), "Search",
        propertyChanged: (b, _, n) => ((SearchResultsList)b)._filters.Placeholder = (string)n);

    public static readonly BindableProperty SearchCommandProperty = BindableProperty.Create(
        nameof(SearchCommand), typeof(ICommand), typeof(SearchResultsList), null,
        propertyChanged: (b, _, n) => ((SearchResultsList)b)._filters.SearchCommand = (ICommand?)n);

    public static readonly BindableProperty ShowSearchProperty = BindableProperty.Create(
        nameof(ShowSearch), typeof(bool), typeof(SearchResultsList), true,
        propertyChanged: (b, _, n) => ((SearchResultsList)b)._filters.ShowSearch = (bool)n);

    public static readonly BindableProperty FiltersProperty = BindableProperty.Create(
        nameof(Filters), typeof(IEnumerable<string>), typeof(SearchResultsList), null,
        propertyChanged: (b, _, n) => ((SearchResultsList)b)._filters.Filters = (IEnumerable<string>?)n);

    public static readonly BindableProperty SelectedFilterProperty = BindableProperty.Create(
        nameof(SelectedFilter), typeof(string), typeof(SearchResultsList), null, BindingMode.TwoWay,
        propertyChanged: (b, _, n) => { var s = (SearchResultsList)b; if (s._filters.SelectedFilter != (string?)n) s._filters.SelectedFilter = (string?)n; });

    public static readonly BindableProperty FilterChangedCommandProperty = BindableProperty.Create(
        nameof(FilterChangedCommand), typeof(ICommand), typeof(SearchResultsList), null,
        propertyChanged: (b, _, n) => ((SearchResultsList)b)._filters.FilterChangedCommand = (ICommand?)n);

    public static readonly BindableProperty AccentColorProperty = BindableProperty.Create(
        nameof(AccentColor), typeof(Color), typeof(SearchResultsList), null,
        propertyChanged: (b, _, n) => ((SearchResultsList)b)._filters.AccentColor = (Color?)n);

    // ── States (forwarded to StateView) ─────────────────────────────────
    public static readonly BindableProperty EmptyTitleProperty = BindableProperty.Create(
        nameof(EmptyTitle), typeof(string), typeof(SearchResultsList), "Nothing found",
        propertyChanged: (b, _, n) => ((SearchResultsList)b)._state.EmptyTitle = (string?)n ?? string.Empty);

    public static readonly BindableProperty EmptyMessageProperty = BindableProperty.Create(
        nameof(EmptyMessage), typeof(string), typeof(SearchResultsList), "Try another search or filter.",
        propertyChanged: (b, _, n) => ((SearchResultsList)b)._state.EmptyMessage = (string?)n ?? string.Empty);

    public static readonly BindableProperty ErrorMessageProperty = BindableProperty.Create(
        nameof(ErrorMessage), typeof(string), typeof(SearchResultsList), null,
        propertyChanged: (b, _, n) => { if (n is not null) ((SearchResultsList)b)._state.ErrorMessage = (string)n; });

    public static readonly BindableProperty RetryCommandProperty = BindableProperty.Create(
        nameof(RetryCommand), typeof(ICommand), typeof(SearchResultsList), null,
        propertyChanged: (b, _, n) => ((SearchResultsList)b)._state.RetryCommand = (ICommand?)n);

    private readonly FilterBar _filters = new();
    private readonly StateView _state = new();
    private readonly CollectionView _list = new() { RemainingItemsThreshold = 5, SelectionMode = SelectionMode.None };
    private readonly AppSpinner _moreSpinner = new() { IsVisible = false, HorizontalOptions = LayoutOptions.Center, Margin = new Thickness(0, 12) };

    public SearchResultsList()
    {
        RowSpacing = 12;
        RowDefinitions = [new(GridLength.Auto), new(GridLength.Star)];
        _list.ItemsLayout = new LinearItemsLayout(ItemsLayoutOrientation.Vertical) { ItemSpacing = 8 };
        _list.Footer = _moreSpinner;
        _list.RemainingItemsThresholdReached += (_, _) =>
        {
            if (!IsLoadingMore && State == ScreenState.Content) LoadMoreCommand.TryExecute(null);
        };
        _state.EmptyTitle = EmptyTitle ?? string.Empty;
        _state.EmptyMessage = EmptyMessage ?? string.Empty;
        _state.Body = _list;
        _state.State = State;   // StateView starts in Idle; our default (Content) never raises propertyChanged
        _filters.Placeholder = Placeholder;
        _filters.PropertyChanged += OnFilterBarChanged;

        this.Add(_filters, 0, 0);
        this.Add(_state, 0, 1);
    }

    public System.Collections.IEnumerable? ItemsSource { get => (System.Collections.IEnumerable?)GetValue(ItemsSourceProperty); set => SetValue(ItemsSourceProperty, value); }
    public DataTemplate? ItemTemplate { get => (DataTemplate?)GetValue(ItemTemplateProperty); set => SetValue(ItemTemplateProperty, value); }
    public double ItemSpacing { get => (double)GetValue(ItemSpacingProperty); set => SetValue(ItemSpacingProperty, value); }
    public View? Header { get => (View?)GetValue(HeaderProperty); set => SetValue(HeaderProperty, value); }
    public ScreenState State { get => (ScreenState)GetValue(StateProperty); set => SetValue(StateProperty, value); }
    public ICommand? LoadMoreCommand { get => (ICommand?)GetValue(LoadMoreCommandProperty); set => SetValue(LoadMoreCommandProperty, value); }
    public bool IsLoadingMore { get => (bool)GetValue(IsLoadingMoreProperty); set => SetValue(IsLoadingMoreProperty, value); }
    public int RemainingItemsThreshold { get => (int)GetValue(RemainingItemsThresholdProperty); set => SetValue(RemainingItemsThresholdProperty, value); }
    public string SearchText { get => (string)GetValue(SearchTextProperty); set => SetValue(SearchTextProperty, value); }
    public string Placeholder { get => (string)GetValue(PlaceholderProperty); set => SetValue(PlaceholderProperty, value); }
    public ICommand? SearchCommand { get => (ICommand?)GetValue(SearchCommandProperty); set => SetValue(SearchCommandProperty, value); }
    public bool ShowSearch { get => (bool)GetValue(ShowSearchProperty); set => SetValue(ShowSearchProperty, value); }
    public IEnumerable<string>? Filters { get => (IEnumerable<string>?)GetValue(FiltersProperty); set => SetValue(FiltersProperty, value); }
    public string? SelectedFilter { get => (string?)GetValue(SelectedFilterProperty); set => SetValue(SelectedFilterProperty, value); }
    public ICommand? FilterChangedCommand { get => (ICommand?)GetValue(FilterChangedCommandProperty); set => SetValue(FilterChangedCommandProperty, value); }
    public Color? AccentColor { get => (Color?)GetValue(AccentColorProperty); set => SetValue(AccentColorProperty, value); }
    public string? EmptyTitle { get => (string?)GetValue(EmptyTitleProperty); set => SetValue(EmptyTitleProperty, value); }
    public string? EmptyMessage { get => (string?)GetValue(EmptyMessageProperty); set => SetValue(EmptyMessageProperty, value); }
    public string? ErrorMessage { get => (string?)GetValue(ErrorMessageProperty); set => SetValue(ErrorMessageProperty, value); }
    public ICommand? RetryCommand { get => (ICommand?)GetValue(RetryCommandProperty); set => SetValue(RetryCommandProperty, value); }

    /// <summary>Two-way values typed / tapped in the FilterBar flow back out (no bindings inside components).</summary>
    private void OnFilterBarChanged(object? sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName == nameof(FilterBar.SearchText) && SearchText != _filters.SearchText) SearchText = _filters.SearchText ?? string.Empty;
        else if (e.PropertyName == nameof(FilterBar.SelectedFilter) && SelectedFilter != _filters.SelectedFilter) SelectedFilter = _filters.SelectedFilter;
    }
}
