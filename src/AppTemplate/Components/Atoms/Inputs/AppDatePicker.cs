using AppTemplate.Components.Atoms.Iconography;

namespace AppTemplate.Components.Atoms.Inputs;

/// <summary>
/// ATOM - date input in the same frame as AppEntry (native calendar on each platform).
/// <code>&lt;ui:AppDatePicker Date="{Binding DueDate}" MinimumDate="{Binding Today}" Format="ddd, d MMM yyyy" /&gt;</code>
/// Customization: Format · Size · CornerRadius · FieldColor · BorderColor · AccentColor · LeadingIcon.
/// </summary>
public class AppDatePicker : FramedInputBase
{
    public static readonly BindableProperty DateProperty = BindableProperty.Create(
        nameof(Date), typeof(DateTime), typeof(AppDatePicker), DateTime.Today, BindingMode.TwoWay,
        propertyChanged: (b, _, n) => ((AppDatePicker)b)._picker.Date = (DateTime)n);

    public static readonly BindableProperty MinimumDateProperty = BindableProperty.Create(
        nameof(MinimumDate), typeof(DateTime), typeof(AppDatePicker), new DateTime(1900, 1, 1),
        propertyChanged: (b, _, n) => ((AppDatePicker)b)._picker.MinimumDate = (DateTime)n);

    public static readonly BindableProperty MaximumDateProperty = BindableProperty.Create(
        nameof(MaximumDate), typeof(DateTime), typeof(AppDatePicker), new DateTime(2100, 12, 31),
        propertyChanged: (b, _, n) => ((AppDatePicker)b)._picker.MaximumDate = (DateTime)n);

    public static readonly BindableProperty FormatProperty = BindableProperty.Create(
        nameof(Format), typeof(string), typeof(AppDatePicker), "d MMM yyyy",
        propertyChanged: (b, _, n) => ((AppDatePicker)b)._picker.Format = (string)n);

    private readonly BorderlessDatePicker _picker = new();

    public AppDatePicker()
    {
        _picker.Format = Format;
        _picker.Date = Date;
        _picker.DateSelected += (_, e) =>
        {
            var picked = (DateTime?)e.NewDate;
            if (picked is { } d) Date = d;
        };
        LeadingIcon = Icons.Calendar;
        SetControl(_picker, Icons.ChevronDown);
    }

    public DateTime Date { get => (DateTime)GetValue(DateProperty); set => SetValue(DateProperty, value); }
    public DateTime MinimumDate { get => (DateTime)GetValue(MinimumDateProperty); set => SetValue(MinimumDateProperty, value); }
    public DateTime MaximumDate { get => (DateTime)GetValue(MaximumDateProperty); set => SetValue(MaximumDateProperty, value); }
    public string Format { get => (string)GetValue(FormatProperty); set => SetValue(FormatProperty, value); }

    protected override void ApplyFontSize(double size) => _picker.FontSize = size;
}

/// <summary>
/// ATOM - time input in the same frame as AppEntry.
/// <code>&lt;ui:AppTimePicker Time="{Binding StartsAt}" Format="HH:mm" /&gt;</code>
/// </summary>
public class AppTimePicker : FramedInputBase
{
    public static readonly BindableProperty TimeProperty = BindableProperty.Create(
        nameof(Time), typeof(TimeSpan), typeof(AppTimePicker), new TimeSpan(9, 0, 0), BindingMode.TwoWay,
        propertyChanged: (b, _, n) => ((AppTimePicker)b)._picker.Time = (TimeSpan)n);

    public static readonly BindableProperty FormatProperty = BindableProperty.Create(
        nameof(Format), typeof(string), typeof(AppTimePicker), "t",
        propertyChanged: (b, _, n) => ((AppTimePicker)b)._picker.Format = (string)n);

    private readonly BorderlessTimePicker _picker = new();

    public AppTimePicker()
    {
        _picker.Format = Format;
        _picker.Time = Time;
        _picker.PropertyChanged += (_, e) =>
        {
            if (e.PropertyName == TimePicker.TimeProperty.PropertyName && (TimeSpan?)_picker.Time is { } t) Time = t;
        };
        LeadingIcon = Icons.Clock;
        SetControl(_picker, Icons.ChevronDown);
    }

    public TimeSpan Time { get => (TimeSpan)GetValue(TimeProperty); set => SetValue(TimeProperty, value); }
    public string Format { get => (string)GetValue(FormatProperty); set => SetValue(FormatProperty, value); }

    protected override void ApplyFontSize(double size) => _picker.FontSize = size;
}
