using System.Collections;
using AppTemplate.Components.Atoms.Iconography;

namespace AppTemplate.Components.Atoms.Inputs;

/// <summary>
/// ATOM - dropdown/select control in the same frame as AppEntry (native picker sheet on each platform).
/// <code>
/// &lt;ui:AppPicker ItemsSource="{Binding Countries}" SelectedItem="{Binding Country}" Placeholder="Choose a country" /&gt;
/// &lt;ui:AppPicker ItemsSource="{Binding Users}" ItemDisplayBinding="{Binding Name}" SelectedIndex="{Binding UserIndex}" /&gt;
/// </code>
/// Customization: Size · CornerRadius · FieldColor · BorderColor · AccentColor · LeadingIcon (from FramedInputBase).
/// </summary>
public class AppPicker : FramedInputBase
{
    public static readonly BindableProperty ItemsSourceProperty = BindableProperty.Create(
        nameof(ItemsSource), typeof(IList), typeof(AppPicker), null,
        propertyChanged: (b, _, n) => ((AppPicker)b)._picker.ItemsSource = (IList?)n);

    public static readonly BindableProperty SelectedItemProperty = BindableProperty.Create(
        nameof(SelectedItem), typeof(object), typeof(AppPicker), null, BindingMode.TwoWay,
        propertyChanged: (b, _, n) => { var p = ((AppPicker)b)._picker; if (!Equals(p.SelectedItem, n)) p.SelectedItem = n; });

    public static readonly BindableProperty SelectedIndexProperty = BindableProperty.Create(
        nameof(SelectedIndex), typeof(int), typeof(AppPicker), -1, BindingMode.TwoWay,
        propertyChanged: (b, _, n) => { var p = ((AppPicker)b)._picker; if (p.SelectedIndex != (int)n) p.SelectedIndex = (int)n; });

    public static readonly BindableProperty PlaceholderProperty = BindableProperty.Create(
        nameof(Placeholder), typeof(string), typeof(AppPicker), "Select",
        propertyChanged: (b, _, n) => ((AppPicker)b)._picker.Title = (string)n);

    private readonly BorderlessPicker _picker = new();

    public AppPicker()
    {
        _picker.Title = Placeholder;
        _picker.SetDynamicResource(Picker.TitleColorProperty, "TextMuted");
        _picker.SelectedIndexChanged += (_, _) =>
        {
            SelectedIndex = _picker.SelectedIndex;
            SelectedItem = _picker.SelectedItem;
            SelectionChanged?.Invoke(this, EventArgs.Empty);
        };
        SetControl(_picker, Icons.ChevronDown);
    }

    public event EventHandler? SelectionChanged;

    public IList? ItemsSource { get => (IList?)GetValue(ItemsSourceProperty); set => SetValue(ItemsSourceProperty, value); }
    public object? SelectedItem { get => GetValue(SelectedItemProperty); set => SetValue(SelectedItemProperty, value); }
    public int SelectedIndex { get => (int)GetValue(SelectedIndexProperty); set => SetValue(SelectedIndexProperty, value); }
    public string Placeholder { get => (string)GetValue(PlaceholderProperty); set => SetValue(PlaceholderProperty, value); }

    /// <summary>How to display objects, e.g. ItemDisplayBinding="{Binding Name}".</summary>
    public BindingBase? ItemDisplayBinding { get => _picker.ItemDisplayBinding; set => _picker.ItemDisplayBinding = value; }

    protected override void ApplyFontSize(double size) => _picker.FontSize = size;
}
