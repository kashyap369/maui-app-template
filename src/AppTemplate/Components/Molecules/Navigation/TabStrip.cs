using System.Windows.Input;
using AppTemplate.Animations;

namespace AppTemplate.Components.Molecules.Navigation;

/// <summary>
/// MOLECULE - text tabs with an animated underline (switch content inside a page: "Overview · Activity · Files").
/// For app-level sections use Shell tabs; for 2-3 compact options SegmentedControl.
/// <code>&lt;ui:TabStrip ItemsSource="{Binding Tabs}" SelectedIndex="{Binding TabIndex}" /&gt;</code>
/// Customization: AccentColor (active text + indicator) · IndicatorHeight · FontSize.
/// </summary>
public class TabStrip : ContentView
{
    public static readonly BindableProperty ItemsSourceProperty = BindableProperty.Create(
        nameof(ItemsSource), typeof(IEnumerable<string>), typeof(TabStrip), null,
        propertyChanged: (b, _, _) => ((TabStrip)b).Build());

    public static readonly BindableProperty SelectedIndexProperty = BindableProperty.Create(
        nameof(SelectedIndex), typeof(int), typeof(TabStrip), 0, BindingMode.TwoWay,
        propertyChanged: (b, _, _) => ((TabStrip)b).ApplySelection(animate: true));

    public static readonly BindableProperty AccentColorProperty = BindableProperty.Create(
        nameof(AccentColor), typeof(Color), typeof(TabStrip), null,
        propertyChanged: (b, _, _) => ((TabStrip)b).ApplySelection(animate: false));

    public static readonly BindableProperty IndicatorHeightProperty = BindableProperty.Create(
        nameof(IndicatorHeight), typeof(double), typeof(TabStrip), 3d,
        propertyChanged: (b, _, n) => ((TabStrip)b)._indicator.HeightRequest = (double)n);

    public static readonly BindableProperty FontSizeProperty = BindableProperty.Create(
        nameof(FontSize), typeof(double), typeof(TabStrip), 15d,
        propertyChanged: (b, _, _) => ((TabStrip)b).Build());

    public static readonly BindableProperty SelectionChangedCommandProperty = BindableProperty.Create(
        nameof(SelectionChangedCommand), typeof(ICommand), typeof(TabStrip));

    private readonly Grid _tabs = new();
    private readonly BoxView _indicator = new() { HeightRequest = 3, CornerRadius = 2, HorizontalOptions = LayoutOptions.Start, VerticalOptions = LayoutOptions.End };
    private readonly List<Label> _labels = [];

    public TabStrip()
    {
        var divider = new BoxView { HeightRequest = 1, VerticalOptions = LayoutOptions.End };
        divider.SetDynamicResource(BoxView.ColorProperty, "Border");
        Content = new Grid { HeightRequest = 44, Children = { divider, _tabs, _indicator } };
        SizeChanged += (_, _) => ApplySelection(animate: false);
    }

    public IEnumerable<string>? ItemsSource { get => (IEnumerable<string>?)GetValue(ItemsSourceProperty); set => SetValue(ItemsSourceProperty, value); }
    public int SelectedIndex { get => (int)GetValue(SelectedIndexProperty); set => SetValue(SelectedIndexProperty, value); }
    public Color? AccentColor { get => (Color?)GetValue(AccentColorProperty); set => SetValue(AccentColorProperty, value); }
    public double IndicatorHeight { get => (double)GetValue(IndicatorHeightProperty); set => SetValue(IndicatorHeightProperty, value); }
    public double FontSize { get => (double)GetValue(FontSizeProperty); set => SetValue(FontSizeProperty, value); }
    public ICommand? SelectionChangedCommand { get => (ICommand?)GetValue(SelectionChangedCommandProperty); set => SetValue(SelectionChangedCommandProperty, value); }

    private void Build()
    {
        _tabs.Children.Clear();
        _tabs.ColumnDefinitions.Clear();
        _labels.Clear();
        var items = ItemsSource?.ToList() ?? [];
        for (var i = 0; i < items.Count; i++)
        {
            var index = i;
            var label = new Label
            {
                Text = items[i],
                FontSize = FontSize,
                HorizontalTextAlignment = TextAlignment.Center,
                VerticalTextAlignment = TextAlignment.Center,
                LineBreakMode = LineBreakMode.TailTruncation,
            };
            label.SetDynamicResource(Label.FontFamilyProperty, "FontSemibold");
            label.GestureRecognizers.Add(new TapGestureRecognizer { Command = new Command(() => Select(index)) });
            _tabs.ColumnDefinitions.Add(new ColumnDefinition(GridLength.Star));
            _tabs.Add(label, i);
            _labels.Add(label);
        }
        ApplySelection(animate: false);
    }

    private void Select(int index)
    {
        if (index == SelectedIndex) return;
        SelectedIndex = index;
        SelectionChangedCommand.TryExecute(index);
    }

    private void ApplySelection(bool animate)
    {
        for (var i = 0; i < _labels.Count; i++)
        {
            if (i == SelectedIndex) _labels[i].SetColor(Label.TextColorProperty, AccentColor, "Primary");
            else _labels[i].SetDynamicResource(Label.TextColorProperty, "TextSecondary");
            SemanticProperties.SetDescription(_labels[i], $"{_labels[i].Text} tab{(i == SelectedIndex ? ", selected" : string.Empty)}");
        }
        _indicator.SetColor(BoxView.ColorProperty, AccentColor, "Primary");

        if (_labels.Count == 0 || Width <= 0) return;
        var tabWidth = Width / _labels.Count;
        _indicator.WidthRequest = tabWidth;
        var x = tabWidth * Math.Clamp(SelectedIndex, 0, _labels.Count - 1);
        if (animate && Motion.IsEnabled) _ = _indicator.TranslateToAsync(x, 0, Motion.Normal, Motion.Standard);
        else _indicator.TranslationX = x;
    }
}
