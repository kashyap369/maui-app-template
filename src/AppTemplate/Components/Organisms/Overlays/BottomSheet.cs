using System.Windows.Input;
using AppTemplate.Animations;
using AppTemplate.Components.Atoms.Buttons;
using AppTemplate.Components.Atoms.Iconography;
using Microsoft.Maui.Controls.Shapes;

namespace AppTemplate.Components.Organisms.Overlays;

/// <summary>
/// ORGANISM - modal sheet that slides up over a dimmed scrim (filters, pickers, confirmations, share menus).
/// Place it as the LAST child of a Grid that fills the page, and bind IsOpen:
/// <code>
/// &lt;Grid&gt;
///     &lt;ui:ScreenLayout Title="Orders"&gt; ... &lt;/ui:ScreenLayout&gt;
///     &lt;ui:BottomSheet IsOpen="{Binding IsFilterOpen}" Title="Filters"&gt;
///         &lt;VerticalStackLayout&gt; ... &lt;/VerticalStackLayout&gt;
///     &lt;/ui:BottomSheet&gt;
/// &lt;/Grid&gt;
/// </code>
/// Customization: SheetColor · CornerRadius · MaxHeightRatio · ShowHandle · ShowClose · CloseOnScrimTap.
/// </summary>
[ContentProperty(nameof(Body))]
public class BottomSheet : ContentView
{
    public static readonly BindableProperty IsOpenProperty = BindableProperty.Create(
        nameof(IsOpen), typeof(bool), typeof(BottomSheet), false, BindingMode.TwoWay,
        propertyChanged: async (b, _, n) => await ((BottomSheet)b).AnimateAsync((bool)n));

    public static readonly BindableProperty TitleProperty = BindableProperty.Create(
        nameof(Title), typeof(string), typeof(BottomSheet), null,
        propertyChanged: (b, _, n) => { var s = (BottomSheet)b; s._title.Text = (string?)n; s.UpdateHeader(); });

    public static readonly BindableProperty BodyProperty = BindableProperty.Create(
        nameof(Body), typeof(View), typeof(BottomSheet), null,
        propertyChanged: (b, _, n) => ((BottomSheet)b)._bodyHost.Content = (View?)n);

    public static readonly BindableProperty ShowHandleProperty = BindableProperty.Create(
        nameof(ShowHandle), typeof(bool), typeof(BottomSheet), true,
        propertyChanged: (b, _, n) => ((BottomSheet)b)._handle.IsVisible = (bool)n);

    public static readonly BindableProperty ShowCloseProperty = BindableProperty.Create(
        nameof(ShowClose), typeof(bool), typeof(BottomSheet), true,
        propertyChanged: (b, _, _) => ((BottomSheet)b).UpdateHeader());

    public static readonly BindableProperty CloseOnScrimTapProperty = BindableProperty.Create(
        nameof(CloseOnScrimTap), typeof(bool), typeof(BottomSheet), true);

    public static readonly BindableProperty SheetColorProperty = BindableProperty.Create(
        nameof(SheetColor), typeof(Color), typeof(BottomSheet), null,
        propertyChanged: (b, _, n) => ((BottomSheet)b)._sheet.SetColor(BackgroundColorProperty, (Color?)n, "Surface"));

    public static readonly BindableProperty CornerRadiusProperty = BindableProperty.Create(
        nameof(CornerRadius), typeof(double), typeof(BottomSheet), 24d,
        propertyChanged: (b, _, n) => ((BottomSheet)b).ApplyShape());

    /// <summary>Max sheet height as a fraction of the available height (0..1). Content scrolls beyond it.</summary>
    public static readonly BindableProperty MaxHeightRatioProperty = BindableProperty.Create(
        nameof(MaxHeightRatio), typeof(double), typeof(BottomSheet), 0.85d);

    public static readonly BindableProperty ClosedCommandProperty = BindableProperty.Create(
        nameof(ClosedCommand), typeof(ICommand), typeof(BottomSheet));

    private readonly BoxView _scrim = new() { Opacity = 0 };
    private readonly Border _sheet = new() { StrokeThickness = 0, VerticalOptions = LayoutOptions.End, Padding = new Thickness(20, 8, 20, 24) };
    private readonly BoxView _handle = new() { WidthRequest = 40, HeightRequest = 4, CornerRadius = 2, HorizontalOptions = LayoutOptions.Center, Margin = new Thickness(0, 0, 0, 8) };
    private readonly Label _title = new() { VerticalOptions = LayoutOptions.Center };
    private readonly IconButton _close = new() { Icon = Icons.X, Description = "Close", Size = ControlSize.Sm };
    private readonly Grid _header = new() { ColumnDefinitions = [new(GridLength.Star), new(GridLength.Auto)], Margin = new Thickness(0, 0, 0, 12) };
    private readonly ContentView _bodyHost = new();
    private readonly ScrollView _scroll = new();
    private bool _animating;

    public BottomSheet()
    {
        IsVisible = false;
        ZIndex = 100;
        _scrim.SetDynamicResource(BoxView.ColorProperty, "Overlay");
        _scrim.GestureRecognizers.Add(new TapGestureRecognizer { Command = new Command(() => { if (CloseOnScrimTap) IsOpen = false; }) });
        _sheet.SetDynamicResource(BackgroundColorProperty, "Surface");
        _handle.SetDynamicResource(BoxView.ColorProperty, "BorderStrong");
        _title.SetDynamicResource(StyleProperty, "TextTitle3");
        _close.Clicked += (_, _) => IsOpen = false;

        _header.Add(_title, 0);
        _header.Add(_close, 1);
        _scroll.Content = _bodyHost;
        _sheet.Content = new VerticalStackLayout { Children = { _handle, _header, _scroll } };
        ApplyShape();
        UpdateHeader();

        Content = new Grid { Children = { _scrim, _sheet } };
        SizeChanged += (_, _) => { if (Height > 0) _sheet.MaximumHeightRequest = Height * MaxHeightRatio; };
    }

    public bool IsOpen { get => (bool)GetValue(IsOpenProperty); set => SetValue(IsOpenProperty, value); }
    public string? Title { get => (string?)GetValue(TitleProperty); set => SetValue(TitleProperty, value); }
    public View? Body { get => (View?)GetValue(BodyProperty); set => SetValue(BodyProperty, value); }
    public bool ShowHandle { get => (bool)GetValue(ShowHandleProperty); set => SetValue(ShowHandleProperty, value); }
    public bool ShowClose { get => (bool)GetValue(ShowCloseProperty); set => SetValue(ShowCloseProperty, value); }
    public bool CloseOnScrimTap { get => (bool)GetValue(CloseOnScrimTapProperty); set => SetValue(CloseOnScrimTapProperty, value); }
    public Color? SheetColor { get => (Color?)GetValue(SheetColorProperty); set => SetValue(SheetColorProperty, value); }
    public double CornerRadius { get => (double)GetValue(CornerRadiusProperty); set => SetValue(CornerRadiusProperty, value); }
    public double MaxHeightRatio { get => (double)GetValue(MaxHeightRatioProperty); set => SetValue(MaxHeightRatioProperty, value); }
    public ICommand? ClosedCommand { get => (ICommand?)GetValue(ClosedCommandProperty); set => SetValue(ClosedCommandProperty, value); }

    /// <summary>Raised after the close animation finished (scrim tap, close button, or IsOpen=false).</summary>
    public event EventHandler? Closed;

    /// <summary>Called after the close animation; subclasses (ConfirmSheet, ActionSheet) complete their results here.</summary>
    protected virtual void OnClosed() => Closed?.Invoke(this, EventArgs.Empty);

    private void ApplyShape() =>
        _sheet.StrokeShape = new RoundRectangle { CornerRadius = new CornerRadius(CornerRadius, CornerRadius, 0, 0) };

    private void UpdateHeader()
    {
        _close.IsVisible = ShowClose;
        _title.IsVisible = !string.IsNullOrEmpty(Title);
        _header.IsVisible = _close.IsVisible || _title.IsVisible;
    }

    // The Shell tab bar is native and always drawn above page content, so a sheet inside the page can't cover
    // it. Hide it while the sheet is open (only if it was visible, and restore exactly what was there).
    private Page? _hostPage;
    private bool _hidTabBar;

    private void SetTabBarHidden(bool hide)
    {
        if (hide)
        {
            _hostPage = this.GetParentPage();
            if (_hostPage is null || _hidTabBar || !Shell.GetTabBarIsVisible(_hostPage)) return;
            Shell.SetTabBarIsVisible(_hostPage, false);
            _hidTabBar = true;
        }
        else if (_hidTabBar && _hostPage is not null)
        {
            Shell.SetTabBarIsVisible(_hostPage, true);
            _hidTabBar = false;
        }
    }

    private async Task AnimateAsync(bool open)
    {
        if (_animating) _sheet.AbortAnimation("TranslateTo");
        _animating = true;
        try
        {
            var distance = _sheet.Height > 0 ? _sheet.Height : 600;
            if (open)
            {
                SetTabBarHidden(true);
                IsVisible = true;
                _sheet.TranslationY = distance;
                if (!Motion.IsEnabled) { _scrim.Opacity = 1; _sheet.TranslationY = 0; return; }
                await Task.WhenAll(
                    _scrim.FadeToAsync(1, Motion.Normal, Motion.Enter),
                    _sheet.TranslateToAsync(0, 0, Motion.Normal, Motion.Enter));
                SemanticScreenReader.Announce(Title ?? "Sheet opened");
            }
            else if (IsVisible)
            {
                if (Motion.IsEnabled)
                {
                    await Task.WhenAll(
                        _scrim.FadeToAsync(0, Motion.Fast, Motion.Exit),
                        _sheet.TranslateToAsync(0, distance, Motion.Fast, Motion.Exit));
                }
                IsVisible = false;
                SetTabBarHidden(false);
                ClosedCommand.TryExecute(null);
                OnClosed();
            }
        }
        finally
        {
            _animating = false;
        }
    }
}
