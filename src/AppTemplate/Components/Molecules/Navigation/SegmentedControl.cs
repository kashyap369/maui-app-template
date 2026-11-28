using System.Windows.Input;
using AppTemplate.Animations;
using Microsoft.Maui.Controls.Shapes;

namespace AppTemplate.Components.Molecules.Navigation;

/// <summary>
/// MOLECULE - 2 to 5 mutually exclusive options in one pill (view switchers, theme picker, filters).
/// Customization: Size · AccentColor (selected text) · SelectedColor (selected fill) · TrackColor.
/// <code>
/// &lt;ui:SegmentedControl SelectedIndex="{Binding ThemeIndex}"&gt;
///     &lt;ui:SegmentedControl.ItemsSource&gt;
///         &lt;x:Array Type="{x:Type x:String}"&gt;&lt;x:String&gt;System&lt;/x:String&gt;&lt;x:String&gt;Light&lt;/x:String&gt;&lt;/x:Array&gt;
///     &lt;/ui:SegmentedControl.ItemsSource&gt;
/// &lt;/ui:SegmentedControl&gt;
/// </code>
/// </summary>
public class SegmentedControl : Border
{
    public static readonly BindableProperty ItemsSourceProperty = BindableProperty.Create(
        nameof(ItemsSource), typeof(IEnumerable<string>), typeof(SegmentedControl), null,
        propertyChanged: (b, _, _) => ((SegmentedControl)b).Build());

    public static readonly BindableProperty SelectedIndexProperty = BindableProperty.Create(
        nameof(SelectedIndex), typeof(int), typeof(SegmentedControl), 0, BindingMode.TwoWay,
        propertyChanged: (b, _, _) => ((SegmentedControl)b).ApplySelection());

    public static readonly BindableProperty SelectionChangedCommandProperty = BindableProperty.Create(
        nameof(SelectionChangedCommand), typeof(ICommand), typeof(SegmentedControl));

    /// <summary>Selected text color. Null = TextPrimary.</summary>
    public static readonly BindableProperty AccentColorProperty = BindableProperty.Create(
        nameof(AccentColor), typeof(Color), typeof(SegmentedControl), null,
        propertyChanged: (b, _, _) => ((SegmentedControl)b).ApplySelection());

    /// <summary>Selected segment fill. Null = Surface.</summary>
    public static readonly BindableProperty SelectedColorProperty = BindableProperty.Create(
        nameof(SelectedColor), typeof(Color), typeof(SegmentedControl), null,
        propertyChanged: (b, _, _) => ((SegmentedControl)b).ApplySelection());

    /// <summary>Track fill. Null = SurfaceMuted.</summary>
    public static readonly BindableProperty TrackColorProperty = BindableProperty.Create(
        nameof(TrackColor), typeof(Color), typeof(SegmentedControl), null,
        propertyChanged: (b, _, n) => ((SegmentedControl)b).SetColor(BackgroundColorProperty, (Color?)n, "SurfaceMuted"));

    public static readonly BindableProperty SizeProperty = BindableProperty.Create(
        nameof(Size), typeof(ControlSize), typeof(SegmentedControl), ControlSize.Md,
        propertyChanged: (b, _, _) => ((SegmentedControl)b).Build());

    public Color? AccentColor { get => (Color?)GetValue(AccentColorProperty); set => SetValue(AccentColorProperty, value); }
    public Color? SelectedColor { get => (Color?)GetValue(SelectedColorProperty); set => SetValue(SelectedColorProperty, value); }
    public Color? TrackColor { get => (Color?)GetValue(TrackColorProperty); set => SetValue(TrackColorProperty, value); }
    public ControlSize Size { get => (ControlSize)GetValue(SizeProperty); set => SetValue(SizeProperty, value); }

    private readonly Grid _grid = new() { ColumnSpacing = 4 };
    private readonly List<(Border Segment, Label Text)> _segments = [];

    public SegmentedControl()
    {
        Padding = 4;
        StrokeThickness = 0;
        StrokeShape = new RoundRectangle { CornerRadius = 12 };
        SetDynamicResource(BackgroundColorProperty, "SurfaceMuted");
        Content = _grid;
    }

    public IEnumerable<string>? ItemsSource { get => (IEnumerable<string>?)GetValue(ItemsSourceProperty); set => SetValue(ItemsSourceProperty, value); }
    public int SelectedIndex { get => (int)GetValue(SelectedIndexProperty); set => SetValue(SelectedIndexProperty, value); }
    public ICommand? SelectionChangedCommand { get => (ICommand?)GetValue(SelectionChangedCommandProperty); set => SetValue(SelectionChangedCommandProperty, value); }

    private void Build()
    {
        _grid.Children.Clear();
        _grid.ColumnDefinitions.Clear();
        _segments.Clear();
        var items = ItemsSource?.ToList() ?? [];

        for (var i = 0; i < items.Count; i++)
        {
            var index = i;
            var text = new Label
            {
                Text = items[i],
                HorizontalTextAlignment = TextAlignment.Center,
                VerticalTextAlignment = TextAlignment.Center,
                FontSize = Size.Pick(12d, 14d, 16d),
                LineBreakMode = LineBreakMode.TailTruncation,
            };
            text.SetDynamicResource(Label.FontFamilyProperty, "FontSemibold");

            var segment = new Border
            {
                StrokeThickness = 0,
                HeightRequest = Size.Pick(30d, 36d, 44d),
                StrokeShape = new RoundRectangle { CornerRadius = 9 },
                Content = text,
            };
            segment.GestureRecognizers.Add(new TapGestureRecognizer { Command = new Command(() => Select(index)) });

            _grid.ColumnDefinitions.Add(new ColumnDefinition(GridLength.Star));
            _grid.Add(segment, i);
            _segments.Add((segment, text));
        }
        ApplySelection();
    }

    private void Select(int index)
    {
        if (index == SelectedIndex) return;
        SelectedIndex = index;
        if (SelectionChangedCommand?.CanExecute(index) == true) SelectionChangedCommand.Execute(index);
        _ = _segments[index].Segment.PulseAsync();
    }

    private void ApplySelection()
    {
        for (var i = 0; i < _segments.Count; i++)
        {
            var (segment, text) = _segments[i];
            var selected = i == SelectedIndex;
            if (selected) segment.SetColor(BackgroundColorProperty, SelectedColor, "Surface");
            else segment.BackgroundColor = Colors.Transparent;
            segment.Shadow = selected ? new Shadow { Brush = new SolidColorBrush(Colors.Black), Opacity = 0.08f, Radius = 6, Offset = new Point(0, 1) } : null!;
            if (selected) text.SetColor(Label.TextColorProperty, AccentColor, "TextPrimary");
            else text.SetDynamicResource(Label.TextColorProperty, "TextSecondary");
            SemanticProperties.SetDescription(segment, $"{text.Text}{(selected ? ", selected" : string.Empty)}");
        }
    }
}
