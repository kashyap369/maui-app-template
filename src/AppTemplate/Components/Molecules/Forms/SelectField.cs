using System.Collections;
using AppTemplate.Components.Atoms.Inputs;

namespace AppTemplate.Components.Molecules.Forms;

/// <summary>
/// MOLECULE - label + AppPicker + error/hint.
/// <code>
/// &lt;ui:SelectField Title="Country" ItemsSource="{Binding Countries}" SelectedItem="{Binding Country}"
///                 Error="{Binding CountryError}" Placeholder="Choose a country" /&gt;
/// </code>
/// Customization: Picker exposes every AppPicker property (Size, CornerRadius, FieldColor, AccentColor, LeadingIcon…).
/// </summary>
public class SelectField : FieldBase
{
    public static readonly BindableProperty ItemsSourceProperty = BindableProperty.Create(
        nameof(ItemsSource), typeof(IList), typeof(SelectField), null,
        propertyChanged: (b, _, n) => ((SelectField)b).Picker.ItemsSource = (IList?)n);

    public static readonly BindableProperty SelectedItemProperty = BindableProperty.Create(
        nameof(SelectedItem), typeof(object), typeof(SelectField), null, BindingMode.TwoWay,
        propertyChanged: (b, _, n) => ((SelectField)b).Picker.SelectedItem = n);

    public static readonly BindableProperty SelectedIndexProperty = BindableProperty.Create(
        nameof(SelectedIndex), typeof(int), typeof(SelectField), -1, BindingMode.TwoWay,
        propertyChanged: (b, _, n) => ((SelectField)b).Picker.SelectedIndex = (int)n);

    public static readonly BindableProperty PlaceholderProperty = BindableProperty.Create(
        nameof(Placeholder), typeof(string), typeof(SelectField), "Select",
        propertyChanged: (b, _, n) => ((SelectField)b).Picker.Placeholder = (string)n);

    public static readonly BindableProperty LeadingIconProperty = BindableProperty.Create(
        nameof(LeadingIcon), typeof(string), typeof(SelectField), null,
        propertyChanged: (b, _, n) => ((SelectField)b).Picker.LeadingIcon = (string?)n);

    public SelectField()
    {
        Picker.SelectionChanged += (_, _) =>
        {
            SelectedIndex = Picker.SelectedIndex;
            SelectedItem = Picker.SelectedItem;
        };
        SetControl(Picker);
    }

    /// <summary>The inner atom, for advanced customization from code.</summary>
    public AppPicker Picker { get; } = new();

    public IList? ItemsSource { get => (IList?)GetValue(ItemsSourceProperty); set => SetValue(ItemsSourceProperty, value); }
    public object? SelectedItem { get => GetValue(SelectedItemProperty); set => SetValue(SelectedItemProperty, value); }
    public int SelectedIndex { get => (int)GetValue(SelectedIndexProperty); set => SetValue(SelectedIndexProperty, value); }
    public string Placeholder { get => (string)GetValue(PlaceholderProperty); set => SetValue(PlaceholderProperty, value); }
    public string? LeadingIcon { get => (string?)GetValue(LeadingIconProperty); set => SetValue(LeadingIconProperty, value); }
    public BindingBase? ItemDisplayBinding { get => Picker.ItemDisplayBinding; set => Picker.ItemDisplayBinding = value; }

    protected override void OnInvalidChanged(bool isInvalid) => Picker.IsInvalid = isInvalid;
    protected override void OnTitleChanged(string? title) => Picker.Description = title;
}
