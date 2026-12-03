using AppTemplate.Components;
using System.Windows.Input;
using AppTemplate.Components.Organisms.Navigation;
using AppTemplate.Components.Organisms.Overlays;

namespace AppTemplate.Layouts;

/// <summary>
/// LAYOUT - the standard app screen: header + (pull-to-refresh) scrollable body + optional sticky footer.
/// Layouts decide WHERE things go; they never fetch data or hold business state.
/// <code>
/// &lt;ui:ScreenLayout Title="Orders" ShowBack="True" RefreshCommand="{Binding RefreshCommand}" IsRefreshing="{Binding IsRefreshing}"&gt;
///     &lt;VerticalStackLayout&gt; ...page content... &lt;/VerticalStackLayout&gt;
///     &lt;ui:ScreenLayout.Footer&gt;&lt;ui:AppButton Text="Checkout" /&gt;&lt;/ui:ScreenLayout.Footer&gt;
/// &lt;/ui:ScreenLayout&gt;
/// </code>
/// Use IsScrollable="False" when the body is a CollectionView (it scrolls and virtualizes itself).
/// </summary>
[ContentProperty(nameof(Body))]
public class ScreenLayout : ContentView, IOverlayHost
{
    public static readonly BindableProperty TitleProperty = BindableProperty.Create(
        nameof(Title), typeof(string), typeof(ScreenLayout), null,
        propertyChanged: (b, _, n) => ((ScreenLayout)b).UpdateHeader());

    public static readonly BindableProperty SubtitleProperty = BindableProperty.Create(
        nameof(Subtitle), typeof(string), typeof(ScreenLayout), null,
        propertyChanged: (b, _, n) => ((ScreenLayout)b)._header.Subtitle = (string?)n);

    public static readonly BindableProperty ShowBackProperty = BindableProperty.Create(
        nameof(ShowBack), typeof(bool), typeof(ScreenLayout), false,
        propertyChanged: (b, _, n) =>
        {
            var self = (ScreenLayout)b;
            self._header.ShowBack = (bool)n;
            self._header.IsLargeTitle = !(bool)n; // pushed pages get a compact title
        });

    public static readonly BindableProperty TrailingIconProperty = BindableProperty.Create(
        nameof(TrailingIcon), typeof(string), typeof(ScreenLayout), null,
        propertyChanged: (b, _, n) => ((ScreenLayout)b)._header.TrailingIcon = (string?)n);

    public static readonly BindableProperty TrailingDescriptionProperty = BindableProperty.Create(
        nameof(TrailingDescription), typeof(string), typeof(ScreenLayout), null,
        propertyChanged: (b, _, n) => ((ScreenLayout)b)._header.TrailingDescription = (string?)n);

    public static readonly BindableProperty TrailingCommandProperty = BindableProperty.Create(
        nameof(TrailingCommand), typeof(ICommand), typeof(ScreenLayout), null,
        propertyChanged: (b, _, n) => ((ScreenLayout)b)._header.TrailingCommand = (ICommand?)n);

    public static readonly BindableProperty BodyProperty = BindableProperty.Create(
        nameof(Body), typeof(View), typeof(ScreenLayout), null,
        propertyChanged: (b, _, n) => ((ScreenLayout)b)._bodyHost.Content = (View?)n);

    public static readonly BindableProperty FooterProperty = BindableProperty.Create(
        nameof(Footer), typeof(View), typeof(ScreenLayout), null,
        propertyChanged: (b, _, n) =>
        {
            var self = (ScreenLayout)b;
            self._footerHost.Content = (View?)n;
            self._footerHost.IsVisible = n is not null;
        });

    public static readonly BindableProperty IsScrollableProperty = BindableProperty.Create(
        nameof(IsScrollable), typeof(bool), typeof(ScreenLayout), true,
        propertyChanged: (b, _, _) => ((ScreenLayout)b).Rebuild());

    public static readonly BindableProperty RefreshCommandProperty = BindableProperty.Create(
        nameof(RefreshCommand), typeof(ICommand), typeof(ScreenLayout), null,
        propertyChanged: (b, o, n) => { if ((o is null) != (n is null)) ((ScreenLayout)b).Rebuild(); else ((ScreenLayout)b).SyncRefresh(); });

    public static readonly BindableProperty IsRefreshingProperty = BindableProperty.Create(
        nameof(IsRefreshing), typeof(bool), typeof(ScreenLayout), false, BindingMode.TwoWay,
        propertyChanged: (b, _, _) => ((ScreenLayout)b).SyncRefresh());

    public static readonly BindableProperty ContentPaddingProperty = BindableProperty.Create(
        nameof(ContentPadding), typeof(Thickness), typeof(ScreenLayout), new Thickness(20, 8, 20, 24),
        propertyChanged: (b, _, n) => ((ScreenLayout)b)._bodyHost.Padding = (Thickness)n);

    /// <summary>
    /// Desktop / tablet: the screen (header, body, footer) stays at most this wide and is centered, so text lines and
    /// forms don't stretch across a 1440 px window. Default = the ContentMaxWidth token; 0 = full width
    /// (list + detail screens with <see cref="TabletSplitLayout"/>).
    /// </summary>
    public static readonly BindableProperty MaxContentWidthProperty = BindableProperty.Create(
        nameof(MaxContentWidth), typeof(double), typeof(ScreenLayout), -1d,
        propertyChanged: (b, _, _) => ((ScreenLayout)b).ApplyMaxWidth());

    private readonly AppHeader _header = new() { IsVisible = false };
    private readonly ContentView _bodyHost = new();
    private readonly ContentView _footerHost = new() { IsVisible = false, Padding = new Thickness(20, 12, 20, 16) };
    private RefreshView? _refresh;
    private readonly Grid _root = new();
    private readonly OverlayLayer _overlays;
    private Grid? _main;

    public ScreenLayout()
    {
        _overlays = new OverlayLayer(_root, toasts =>
        {
            // Toasts sit over the body row: below the header, above the footer (and above the tab bar).
            _main?.Add(toasts, 0, 1);
        });
        _bodyHost.Padding = ContentPadding;
        _footerHost.SetDynamicResource(BackgroundColorProperty, "Background");
        Rebuild();
    }

    public string? Title { get => (string?)GetValue(TitleProperty); set => SetValue(TitleProperty, value); }
    public string? Subtitle { get => (string?)GetValue(SubtitleProperty); set => SetValue(SubtitleProperty, value); }
    public bool ShowBack { get => (bool)GetValue(ShowBackProperty); set => SetValue(ShowBackProperty, value); }
    public string? TrailingIcon { get => (string?)GetValue(TrailingIconProperty); set => SetValue(TrailingIconProperty, value); }
    public string? TrailingDescription { get => (string?)GetValue(TrailingDescriptionProperty); set => SetValue(TrailingDescriptionProperty, value); }
    public ICommand? TrailingCommand { get => (ICommand?)GetValue(TrailingCommandProperty); set => SetValue(TrailingCommandProperty, value); }
    public View? Body { get => (View?)GetValue(BodyProperty); set => SetValue(BodyProperty, value); }
    public View? Footer { get => (View?)GetValue(FooterProperty); set => SetValue(FooterProperty, value); }
    public bool IsScrollable { get => (bool)GetValue(IsScrollableProperty); set => SetValue(IsScrollableProperty, value); }
    public ICommand? RefreshCommand { get => (ICommand?)GetValue(RefreshCommandProperty); set => SetValue(RefreshCommandProperty, value); }
    public bool IsRefreshing { get => (bool)GetValue(IsRefreshingProperty); set => SetValue(IsRefreshingProperty, value); }
    public double MaxContentWidth { get => (double)GetValue(MaxContentWidthProperty); set => SetValue(MaxContentWidthProperty, value); }
    public Thickness ContentPadding { get => (Thickness)GetValue(ContentPaddingProperty); set => SetValue(ContentPaddingProperty, value); }

    /// <inheritdoc />
    public ToastHost Toasts => _overlays.Toasts;

    /// <inheritdoc />
    public void AddOverlay(View overlay) => _overlays.Add(overlay);

    /// <inheritdoc />
    public void RemoveOverlay(View overlay) => _overlays.Remove(overlay);

    private void UpdateHeader()
    {
        _header.Title = Title ?? string.Empty;
        _header.IsVisible = !string.IsNullOrEmpty(Title);
    }

    /// <summary>Builds header / body / footer rows. Runs at construction and when scroll or refresh mode changes.</summary>
    private void Rebuild()
    {
        DetachFromParent(_header);
        DetachFromParent(_bodyHost);
        DetachFromParent(_footerHost);

        View body = _bodyHost;
        if (IsScrollable) body = new ScrollView { Content = _bodyHost };

        if (RefreshCommand is not null)
        {
            _refresh = new RefreshView { Content = body, Command = RefreshCommand, IsRefreshing = IsRefreshing };
            _refresh.PropertyChanged += (_, e) =>
            {
                if (e.PropertyName == RefreshView.IsRefreshingProperty.PropertyName && _refresh is not null)
                    IsRefreshing = _refresh.IsRefreshing;
            };
            body = _refresh;
        }
        else
        {
            _refresh = null;
        }

        var grid = new Grid { RowDefinitions = [new(GridLength.Auto), new(GridLength.Star), new(GridLength.Auto)] };
        grid.Add(_header, 0, 0);
        grid.Add(body, 0, 1);
        grid.Add(_footerHost, 0, 2);

        if (_main is not null) _root.Remove(_main);
        _main = grid;
        _root.Insert(0, grid);
        Content ??= _root;
        _overlays.Reattach();
        ApplyMaxWidth();
    }

    private void ApplyMaxWidth()
    {
        if (_main is null) return;
        var max = MaxContentWidth < 0 ? Tokens.Double("ContentMaxWidth", 840) : MaxContentWidth;
        _main.MaximumWidthRequest = max > 0 ? max : double.PositiveInfinity;
        _main.HorizontalOptions = max > 0 ? LayoutOptions.Center : LayoutOptions.Fill;
    }

    private void SyncRefresh()
    {
        if (_refresh is null) return;
        _refresh.Command = RefreshCommand;
        _refresh.IsRefreshing = IsRefreshing;
    }

    private static void DetachFromParent(View view)
    {
        switch (view.Parent)
        {
            case Layout layout: layout.Remove(view); break;
            case ContentView cv: cv.Content = null; break;
            case ScrollView sv: sv.Content = null; break;
        }
    }
}
