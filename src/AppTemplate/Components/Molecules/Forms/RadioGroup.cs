using System.Windows.Input;

namespace AppTemplate.Components.Molecules.Forms;

/// <summary>
/// MOLECULE - title + mutually exclusive options (native RadioButtons, so keyboard/screen readers work).
/// <code>
/// &lt;ui:RadioGroup Title="Delivery" ItemsSource="{Binding DeliveryOptions}" SelectedIndex="{Binding DeliveryIndex}" /&gt;
/// &lt;ui:RadioGroup ItemsSource="{Binding Sizes}" Orientation="Horizontal" /&gt;
/// </code>
/// Customization: Orientation · AccentColor · Spacing. Use SegmentedControl for 2-4 short options instead.
/// </summary>
public class RadioGroup : FieldBase
{
    public static readonly BindableProperty ItemsSourceProperty = BindableProperty.Create(
        nameof(ItemsSource), typeof(IEnumerable<string>), typeof(RadioGroup), null,
        propertyChanged: (b, _, _) => ((RadioGroup)b).Build());

    public static readonly BindableProperty SelectedIndexProperty = BindableProperty.Create(
        nameof(SelectedIndex), typeof(int), typeof(RadioGroup), -1, BindingMode.TwoWay,
        propertyChanged: (b, _, _) => ((RadioGroup)b).ApplySelection());

    public static readonly BindableProperty OrientationProperty = BindableProperty.Create(
        nameof(Orientation), typeof(StackOrientation), typeof(RadioGroup), StackOrientation.Vertical,
        propertyChanged: (b, _, n) => ((RadioGroup)b)._options.Orientation = (StackOrientation)n);

    public static readonly BindableProperty AccentColorProperty = BindableProperty.Create(
        nameof(AccentColor), typeof(Color), typeof(RadioGroup), null,
        propertyChanged: (b, _, _) => ((RadioGroup)b).Build());

    public static readonly BindableProperty SelectionChangedCommandProperty = BindableProperty.Create(
        nameof(SelectionChangedCommand), typeof(ICommand), typeof(RadioGroup));

    private readonly StackLayout _options = new() { Spacing = 4 };
    private readonly List<RadioButton> _buttons = [];
    private readonly string _group = $"radio-{Guid.NewGuid():N}";

    public RadioGroup() => SetControl(_options);

    public IEnumerable<string>? ItemsSource { get => (IEnumerable<string>?)GetValue(ItemsSourceProperty); set => SetValue(ItemsSourceProperty, value); }
    public int SelectedIndex { get => (int)GetValue(SelectedIndexProperty); set => SetValue(SelectedIndexProperty, value); }
    public StackOrientation Orientation { get => (StackOrientation)GetValue(OrientationProperty); set => SetValue(OrientationProperty, value); }
    public Color? AccentColor { get => (Color?)GetValue(AccentColorProperty); set => SetValue(AccentColorProperty, value); }
    public ICommand? SelectionChangedCommand { get => (ICommand?)GetValue(SelectionChangedCommandProperty); set => SetValue(SelectionChangedCommandProperty, value); }

    protected override void OnInvalidChanged(bool isInvalid) { /* message only; radio buttons keep their colors */ }

    private void Build()
    {
        _options.Children.Clear();
        _buttons.Clear();
        var index = 0;
        foreach (var item in ItemsSource ?? [])
        {
            var i = index++;
            var radio = new RadioButton { Content = item, GroupName = _group, Value = i };
            if (AccentColor is not null) radio.BorderColor = AccentColor;
            radio.CheckedChanged += (_, e) =>
            {
                if (!e.Value || SelectedIndex == i) return;
                SelectedIndex = i;
                SelectionChangedCommand.TryExecute(i);
            };
            _buttons.Add(radio);
            _options.Add(radio);
        }
        ApplySelection();
    }

    private void ApplySelection()
    {
        for (var i = 0; i < _buttons.Count; i++)
            _buttons[i].IsChecked = i == SelectedIndex;
    }
}
