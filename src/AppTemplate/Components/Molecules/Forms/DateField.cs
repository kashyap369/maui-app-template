using AppTemplate.Components.Atoms.Inputs;

namespace AppTemplate.Components.Molecules.Forms;

/// <summary>
/// MOLECULE - label + AppDatePicker + error/hint.
/// <code>&lt;ui:DateField Title="Date of birth" Date="{Binding BirthDate}" MaximumDate="{Binding Today}" Error="{Binding BirthDateError}" /&gt;</code>
/// </summary>
public class DateField : FieldBase
{
    public static readonly BindableProperty DateProperty = BindableProperty.Create(
        nameof(Date), typeof(DateTime), typeof(DateField), DateTime.Today, BindingMode.TwoWay,
        propertyChanged: (b, _, n) => ((DateField)b).Picker.Date = (DateTime)n);

    public static readonly BindableProperty MinimumDateProperty = BindableProperty.Create(
        nameof(MinimumDate), typeof(DateTime), typeof(DateField), new DateTime(1900, 1, 1),
        propertyChanged: (b, _, n) => ((DateField)b).Picker.MinimumDate = (DateTime)n);

    public static readonly BindableProperty MaximumDateProperty = BindableProperty.Create(
        nameof(MaximumDate), typeof(DateTime), typeof(DateField), new DateTime(2100, 12, 31),
        propertyChanged: (b, _, n) => ((DateField)b).Picker.MaximumDate = (DateTime)n);

    public static readonly BindableProperty FormatProperty = BindableProperty.Create(
        nameof(Format), typeof(string), typeof(DateField), "d MMM yyyy",
        propertyChanged: (b, _, n) => ((DateField)b).Picker.Format = (string)n);

    public DateField()
    {
        Picker.PropertyChanged += (_, e) =>
        {
            if (e.PropertyName == nameof(AppDatePicker.Date)) Date = Picker.Date;
        };
        SetControl(Picker);
    }

    public AppDatePicker Picker { get; } = new();

    public DateTime Date { get => (DateTime)GetValue(DateProperty); set => SetValue(DateProperty, value); }
    public DateTime MinimumDate { get => (DateTime)GetValue(MinimumDateProperty); set => SetValue(MinimumDateProperty, value); }
    public DateTime MaximumDate { get => (DateTime)GetValue(MaximumDateProperty); set => SetValue(MaximumDateProperty, value); }
    public string Format { get => (string)GetValue(FormatProperty); set => SetValue(FormatProperty, value); }

    protected override void OnInvalidChanged(bool isInvalid) => Picker.IsInvalid = isInvalid;
    protected override void OnTitleChanged(string? title) => Picker.Description = title;
}
