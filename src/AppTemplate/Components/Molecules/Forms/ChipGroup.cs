using System.Windows.Input;
using AppTemplate.Components.Atoms.Badges;

namespace AppTemplate.Components.Molecules.Forms;

public enum ChipSelectionMode { None, Single, Multiple }

/// <summary>
/// MOLECULE - a set of AppChips from a list of strings: filters, categories, tags, interests.
/// <code>
/// &lt;ui:ChipGroup ItemsSource="{Binding Categories}" SelectedItem="{Binding Category}" /&gt;                  (single)
/// &lt;ui:ChipGroup ItemsSource="{Binding Tags}" SelectionMode="Multiple" SelectedItems="{Binding Tags}" /&gt;  (multi)
/// &lt;ui:ChipGroup ItemsSource="{Binding Filters}" IsScrollable="True" /&gt;                                  (one scrolling row)
/// </code>
/// Customization: SelectionMode · IsScrollable (row) vs wrap · Size · AccentColor · Spacing.
/// </summary>
public class ChipGroup : ContentView
{
    public static readonly BindableProperty ItemsSourceProperty = BindableProperty.Create(
        nameof(ItemsSource), typeof(IEnumerable<string>), typeof(ChipGroup), null,
        propertyChanged: (b, _, _) => ((ChipGroup)b).Build());

    public static readonly BindableProperty SelectionModeProperty = BindableProperty.Create(
        nameof(SelectionMode), typeof(ChipSelectionMode), typeof(ChipGroup), ChipSelectionMode.Single,
        propertyChanged: (b, _, _) => ((ChipGroup)b).ApplySelection());

    public static readonly BindableProperty SelectedItemProperty = BindableProperty.Create(
        nameof(SelectedItem), typeof(string), typeof(ChipGroup), null, BindingMode.TwoWay,
        propertyChanged: (b, _, _) => ((ChipGroup)b).ApplySelection());

    /// <summary>Multiple mode. A NEW list is assigned on every change (bind it two-way).</summary>
    public static readonly BindableProperty SelectedItemsProperty = BindableProperty.Create(
        nameof(SelectedItems), typeof(IReadOnlyList<string>), typeof(ChipGroup), Array.Empty<string>(), BindingMode.TwoWay,
        propertyChanged: (b, _, _) => ((ChipGroup)b).ApplySelection());

    public static readonly BindableProperty IsScrollableProperty = BindableProperty.Create(
        nameof(IsScrollable), typeof(bool), typeof(ChipGroup), false,
        propertyChanged: (b, _, _) => ((ChipGroup)b).Build());

    public static readonly BindableProperty SizeProperty = BindableProperty.Create(
        nameof(Size), typeof(ControlSize), typeof(ChipGroup), ControlSize.Md,
        propertyChanged: (b, _, _) => ((ChipGroup)b).Build());

    public static readonly BindableProperty AccentColorProperty = BindableProperty.Create(
        nameof(AccentColor), typeof(Color), typeof(ChipGroup), null,
        propertyChanged: (b, _, _) => ((ChipGroup)b).Build());

    public static readonly BindableProperty SpacingProperty = BindableProperty.Create(
        nameof(Spacing), typeof(double), typeof(ChipGroup), 8d,
        propertyChanged: (b, _, _) => ((ChipGroup)b).Build());

    public static readonly BindableProperty SelectionChangedCommandProperty = BindableProperty.Create(
        nameof(SelectionChangedCommand), typeof(ICommand), typeof(ChipGroup));

    private readonly List<AppChip> _chips = [];

    public ChipGroup() => Build();

    public IEnumerable<string>? ItemsSource { get => (IEnumerable<string>?)GetValue(ItemsSourceProperty); set => SetValue(ItemsSourceProperty, value); }
    public ChipSelectionMode SelectionMode { get => (ChipSelectionMode)GetValue(SelectionModeProperty); set => SetValue(SelectionModeProperty, value); }
    public string? SelectedItem { get => (string?)GetValue(SelectedItemProperty); set => SetValue(SelectedItemProperty, value); }
    public IReadOnlyList<string> SelectedItems { get => (IReadOnlyList<string>)GetValue(SelectedItemsProperty); set => SetValue(SelectedItemsProperty, value); }
    public bool IsScrollable { get => (bool)GetValue(IsScrollableProperty); set => SetValue(IsScrollableProperty, value); }
    public ControlSize Size { get => (ControlSize)GetValue(SizeProperty); set => SetValue(SizeProperty, value); }
    public Color? AccentColor { get => (Color?)GetValue(AccentColorProperty); set => SetValue(AccentColorProperty, value); }
    public double Spacing { get => (double)GetValue(SpacingProperty); set => SetValue(SpacingProperty, value); }
    public ICommand? SelectionChangedCommand { get => (ICommand?)GetValue(SelectionChangedCommandProperty); set => SetValue(SelectionChangedCommandProperty, value); }

    private void Build()
    {
        _chips.Clear();
        foreach (var item in ItemsSource ?? [])
        {
            var chip = new AppChip { Text = item, IsToggle = false, Size = Size, AccentColor = AccentColor };
            chip.Tapped += (_, _) => Toggle(item);
            _chips.Add(chip);
        }

        if (IsScrollable)
        {
            var row = new HorizontalStackLayout { Spacing = Spacing };
            foreach (var chip in _chips) row.Add(chip);
            Content = new ScrollView { Orientation = ScrollOrientation.Horizontal, HorizontalScrollBarVisibility = ScrollBarVisibility.Never, Content = row };
        }
        else
        {
            // Gaps come from a padded wrapper, NOT chip.Margin: FlexLayout mis-measures child margins on Android
            // (one extra gap of height, first row pushed up ~4dp), which clipped the chips' tops inside
            // BottomSheet's ScrollView (memory.md G15).
            var wrap = new FlexLayout
            {
                Wrap = Microsoft.Maui.Layouts.FlexWrap.Wrap,
                AlignContent = Microsoft.Maui.Layouts.FlexAlignContent.Start,
                AlignItems = Microsoft.Maui.Layouts.FlexAlignItems.Start,
            };
            foreach (var chip in _chips)
                wrap.Add(new ContentView { Padding = new Thickness(0, 0, Spacing, Spacing), Content = chip });
            Content = wrap;
        }
        ApplySelection();
    }

    private void Toggle(string item)
    {
        switch (SelectionMode)
        {
            case ChipSelectionMode.Single:
                SelectedItem = SelectedItem == item ? null : item;
                SelectionChangedCommand.TryExecute(SelectedItem);
                break;
            case ChipSelectionMode.Multiple:
                var set = SelectedItems.ToList();
                if (!set.Remove(item)) set.Add(item);
                SelectedItems = set;
                SelectionChangedCommand.TryExecute(set);
                break;
            default:
                SelectionChangedCommand.TryExecute(item);
                break;
        }
    }

    private void ApplySelection()
    {
        foreach (var chip in _chips)
        {
            chip.IsSelected = SelectionMode switch
            {
                ChipSelectionMode.Single => chip.Text == SelectedItem,
                ChipSelectionMode.Multiple => SelectedItems.Contains(chip.Text),
                _ => false,
            };
        }
    }
}
