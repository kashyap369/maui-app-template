using AppTemplate.Animations;
using AppTemplate.Components;

namespace AppTemplate.Layouts;

/// <summary>
/// LAYOUT - list + detail. Wide windows (tablet, desktop; width ≥ <see cref="SplitBreakpoint"/>) show both side by side
/// with a divider; phones show one pane at a time: the list, or the detail while <see cref="IsDetailOpen"/> is true.
/// The ViewModel decides what "open" means (usually: an item was selected) and closes it on back.
/// <code>
/// &lt;ui:ScreenLayout Title="Orders" IsScrollable="False" MaxContentWidth="0"&gt;
///     &lt;ui:TabletSplitLayout IsDetailOpen="{Binding HasSelection}" IsSplit="{Binding IsWide}"&gt;
///         &lt;ui:TabletSplitLayout.List&gt; ...list... &lt;/ui:TabletSplitLayout.List&gt;
///         &lt;ui:TabletSplitLayout.Detail&gt; ...detail of the selection... &lt;/ui:TabletSplitLayout.Detail&gt;
///     &lt;/ui:TabletSplitLayout&gt;
/// &lt;/ui:ScreenLayout&gt;
/// </code>
/// <see cref="IsSplit"/> is reported back (OneWayToSource) so the ViewModel can, e.g., show a back button only on phones.
/// Customization: SplitBreakpoint (720) · ListWidth (360) · ShowDivider · DividerColor · DetailPlaceholder (shown in
/// the detail pane on wide screens while nothing is open).
/// </summary>
public class TabletSplitLayout : Grid
{
    public static readonly BindableProperty ListProperty = BindableProperty.Create(
        nameof(List), typeof(View), typeof(TabletSplitLayout), null,
        propertyChanged: (b, _, n) => ((TabletSplitLayout)b)._listHost.Content = (View?)n);

    public static readonly BindableProperty DetailProperty = BindableProperty.Create(
        nameof(Detail), typeof(View), typeof(TabletSplitLayout), null,
        propertyChanged: (b, _, _) => ((TabletSplitLayout)b).Apply(animate: false));

    /// <summary>Shown in the detail pane on wide screens while <see cref="IsDetailOpen"/> is false.</summary>
    public static readonly BindableProperty DetailPlaceholderProperty = BindableProperty.Create(
        nameof(DetailPlaceholder), typeof(View), typeof(TabletSplitLayout), null,
        propertyChanged: (b, _, _) => ((TabletSplitLayout)b).Apply(animate: false));

    /// <summary>Two-way: phones show the detail pane while true. Wide screens always show both panes.</summary>
    public static readonly BindableProperty IsDetailOpenProperty = BindableProperty.Create(
        nameof(IsDetailOpen), typeof(bool), typeof(TabletSplitLayout), false, BindingMode.TwoWay,
        propertyChanged: (b, _, _) => ((TabletSplitLayout)b).Apply(animate: true));

    /// <summary>Reported to the ViewModel: true while both panes are shown.</summary>
    public static readonly BindableProperty IsSplitProperty = BindableProperty.Create(
        nameof(IsSplit), typeof(bool), typeof(TabletSplitLayout), false, BindingMode.OneWayToSource);

    public static readonly BindableProperty SplitBreakpointProperty = BindableProperty.Create(
        nameof(SplitBreakpoint), typeof(double), typeof(TabletSplitLayout), 720d,
        propertyChanged: (b, _, _) => ((TabletSplitLayout)b).Apply(animate: false));

    public static readonly BindableProperty ListWidthProperty = BindableProperty.Create(
        nameof(ListWidth), typeof(double), typeof(TabletSplitLayout), 360d,
        propertyChanged: (b, _, _) => ((TabletSplitLayout)b).Apply(animate: false));

    public static readonly BindableProperty ShowDividerProperty = BindableProperty.Create(
        nameof(ShowDivider), typeof(bool), typeof(TabletSplitLayout), true,
        propertyChanged: (b, _, _) => ((TabletSplitLayout)b).Apply(animate: false));

    public static readonly BindableProperty DividerColorProperty = BindableProperty.Create(
        nameof(DividerColor), typeof(Color), typeof(TabletSplitLayout), null,
        propertyChanged: (b, _, n) => ((TabletSplitLayout)b)._divider.SetColor(BoxView.ColorProperty, (Color?)n, "Border"));

    private readonly ContentView _listHost = new();
    private readonly ContentView _detailHost = new();
    private readonly BoxView _divider = new() { WidthRequest = 1 };
    private bool? _wasSplit;

    public TabletSplitLayout()
    {
        _divider.SetDynamicResource(BoxView.ColorProperty, "Border");
        this.Add(_listHost, 0);
        this.Add(_divider, 1);
        this.Add(_detailHost, 2);
        SizeChanged += (_, _) => { if ((Width >= SplitBreakpoint) != _wasSplit) Apply(animate: false); };
        Apply(animate: false);
    }

    public View? List { get => (View?)GetValue(ListProperty); set => SetValue(ListProperty, value); }
    public View? Detail { get => (View?)GetValue(DetailProperty); set => SetValue(DetailProperty, value); }
    public View? DetailPlaceholder { get => (View?)GetValue(DetailPlaceholderProperty); set => SetValue(DetailPlaceholderProperty, value); }
    public bool IsDetailOpen { get => (bool)GetValue(IsDetailOpenProperty); set => SetValue(IsDetailOpenProperty, value); }
    public bool IsSplit { get => (bool)GetValue(IsSplitProperty); set => SetValue(IsSplitProperty, value); }
    public double SplitBreakpoint { get => (double)GetValue(SplitBreakpointProperty); set => SetValue(SplitBreakpointProperty, value); }
    public double ListWidth { get => (double)GetValue(ListWidthProperty); set => SetValue(ListWidthProperty, value); }
    public bool ShowDivider { get => (bool)GetValue(ShowDividerProperty); set => SetValue(ShowDividerProperty, value); }
    public Color? DividerColor { get => (Color?)GetValue(DividerColorProperty); set => SetValue(DividerColorProperty, value); }

    private void Apply(bool animate)
    {
        // Before the first layout pass the width is unknown: assume a phone (single pane).
        var split = Width >= SplitBreakpoint;
        if (_wasSplit != split) { _wasSplit = split; IsSplit = split; }

        var detail = IsDetailOpen || DetailPlaceholder is null ? Detail : DetailPlaceholder;
        if (!ReferenceEquals(_detailHost.Content, detail)) _detailHost.Content = detail;

        if (split)
        {
            ColumnDefinitions = [new(ListWidth), new(ShowDivider ? 1 : 0), new(GridLength.Star)];
            _listHost.IsVisible = true;
            _divider.IsVisible = ShowDivider;
            _detailHost.IsVisible = true;
            SetColumn((IView)_detailHost, 2);
        }
        else
        {
            // One column; list and detail swap in it.
            ColumnDefinitions = [new(GridLength.Star), new(0), new(0)];
            _divider.IsVisible = false;
            SetColumn((IView)_detailHost, 0);
            var showDetail = IsDetailOpen && Detail is not null;
            _listHost.IsVisible = !showDetail;
            _detailHost.IsVisible = showDetail;
            if (animate) _ = (showDetail ? _detailHost : (View)_listHost).FadeInAsync();
        }
    }
}
