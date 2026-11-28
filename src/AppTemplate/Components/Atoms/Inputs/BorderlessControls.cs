using Microsoft.Maui.Handlers;

namespace AppTemplate.Components.Atoms.Inputs;

/// <summary>An Entry with the native underline/border removed. Only used inside the kit's framed inputs.</summary>
public class BorderlessEntry : Entry;

/// <summary>
/// A borderless Entry for one-time codes. Only used inside OtpInput. The platform mapping gives it a plain
/// digits keypad (Keyboard.Numeric on Android adds "-" and "." keys) and the OS one-time-code autofill hint
/// (Android "smsOTPCode", iOS UITextContentType.OneTimeCode = the SMS code suggestion above the keyboard).
/// </summary>
public class OneTimeCodeEntry : BorderlessEntry;

/// <summary>An Editor with the native border removed. Only used inside AppTextArea.</summary>
public class BorderlessEditor : Editor;

/// <summary>A Picker with the native border removed. Only used inside AppPicker.</summary>
public class BorderlessPicker : Picker;

/// <summary>A DatePicker with the native border removed. Only used inside AppDatePicker.</summary>
public class BorderlessDatePicker : DatePicker;

/// <summary>A TimePicker with the native border removed. Only used inside AppTimePicker.</summary>
public class BorderlessTimePicker : TimePicker;

/// <summary>
/// Platform tweaks for the borderless controls. Called once from MauiProgram.
/// This is the pattern for ANY native customization: append to a handler mapper,
/// filter on your own subclass so stock controls stay untouched.
/// </summary>
public static class BorderlessHandlers
{
    public static void Register()
    {
        EntryHandler.Mapper.AppendToMapping("Borderless", (h, v) => { if (v is BorderlessEntry) Strip(h.PlatformView); });
        EditorHandler.Mapper.AppendToMapping("Borderless", (h, v) => { if (v is BorderlessEditor) Strip(h.PlatformView); });
        PickerHandler.Mapper.AppendToMapping("Borderless", (h, v) => { if (v is BorderlessPicker) Strip(h.PlatformView); });
        DatePickerHandler.Mapper.AppendToMapping("Borderless", (h, v) => { if (v is BorderlessDatePicker) Strip(h.PlatformView); });
        TimePickerHandler.Mapper.AppendToMapping("Borderless", (h, v) => { if (v is BorderlessTimePicker) Strip(h.PlatformView); });
        // Appended to the Keyboard key so it runs again whenever MAUI re-applies the keyboard type.
        EntryHandler.Mapper.AppendToMapping(nameof(IEntry.Keyboard), (h, v) => { if (v is OneTimeCodeEntry) ApplyOneTimeCode(h.PlatformView); });
#if WINDOWS
        // MAUI maps Picker.Title to the ComboBox HEADER (a label above the box, making it taller);
        // inside the framed AppPicker it must be the placeholder instead.
        PickerHandler.Mapper.AppendToMapping(nameof(IPicker.Title), (h, v) => { if (v is BorderlessPicker) TitleAsPlaceholder(h.PlatformView, v); });
        PickerHandler.Mapper.AppendToMapping(nameof(IPicker.TitleColor), (h, v) => { if (v is BorderlessPicker) TitleAsPlaceholder(h.PlatformView, v); });
#endif
    }

    private static void ApplyOneTimeCode(object platformView)
    {
#if ANDROID
        if (platformView is Android.Widget.EditText edit)
        {
            edit.InputType = Android.Text.InputTypes.ClassNumber;
            if (OperatingSystem.IsAndroidVersionAtLeast(26))
                edit.SetAutofillHints("smsOTPCode");
        }
#elif IOS || MACCATALYST
        if (platformView is UIKit.UITextField field)
        {
            field.KeyboardType = UIKit.UIKeyboardType.NumberPad;
            field.TextContentType = UIKit.UITextContentType.OneTimeCode;
        }
#endif
    }

    private static void Strip(object platformView)
    {
#if ANDROID
        if (platformView is Android.Widget.EditText edit)
        {
            edit.Background = null;
            edit.SetPadding(0, 0, 0, 0);
            edit.BackgroundTintList = Android.Content.Res.ColorStateList.ValueOf(Android.Graphics.Color.Transparent);
        }
#elif IOS || MACCATALYST
        if (platformView is UIKit.UITextField field)
        {
            field.BorderStyle = UIKit.UITextBorderStyle.None;
            field.BackgroundColor = UIKit.UIColor.Clear;
        }
        else if (platformView is UIKit.UITextView textView)
        {
            textView.BackgroundColor = UIKit.UIColor.Clear;
            textView.TextContainerInset = UIKit.UIEdgeInsets.Zero;
        }
        else if (platformView is UIKit.UIView view)
        {
            view.BackgroundColor = UIKit.UIColor.Clear;
        }
#elif WINDOWS
        if (platformView is Microsoft.UI.Xaml.Controls.Control control) ClearWindowsControl(control);
#endif
    }

#if WINDOWS
    // WinUI controls draw their border/background from theme resources per visual state;
    // overriding those resources (locally on the control) removes them in every state.
    private static readonly string[] WindowsKeys =
    [
        "TextControlBackground", "TextControlBackgroundPointerOver", "TextControlBackgroundFocused", "TextControlBackgroundDisabled",
        "TextControlBorderBrush", "TextControlBorderBrushPointerOver", "TextControlBorderBrushFocused", "TextControlBorderBrushDisabled",
        "ComboBoxBackground", "ComboBoxBackgroundPointerOver", "ComboBoxBackgroundPressed", "ComboBoxBackgroundFocused", "ComboBoxBackgroundDisabled",
        "ComboBoxBorderBrush", "ComboBoxBorderBrushPointerOver", "ComboBoxBorderBrushPressed", "ComboBoxBorderBrushFocused", "ComboBoxBorderBrushDisabled",
        "CalendarDatePickerBackground", "CalendarDatePickerBackgroundPointerOver", "CalendarDatePickerBackgroundPressed", "CalendarDatePickerBackgroundFocused",
        "CalendarDatePickerBorderBrush", "CalendarDatePickerBorderBrushPointerOver", "CalendarDatePickerBorderBrushPressed",
        "TimePickerButtonBackground", "TimePickerButtonBackgroundPointerOver", "TimePickerButtonBackgroundPressed", "TimePickerButtonBackgroundFocused",
        "TimePickerButtonBorderBrush", "TimePickerButtonBorderBrushPointerOver", "TimePickerButtonBorderBrushPressed",
        // Native glyphs: the framed inputs draw their own chevron / leading icon (memory.md G18).
        "ComboBoxDropDownGlyphForeground", "ComboBoxDropDownGlyphForegroundDisabled", "ComboBoxDropDownGlyphForegroundFocused",
        "ComboBoxDropDownGlyphForegroundFocusedPressed",
        "CalendarDatePickerCalendarGlyphForeground", "CalendarDatePickerCalendarGlyphForegroundDisabled",
    ];

    private static void TitleAsPlaceholder(Microsoft.UI.Xaml.Controls.ComboBox combo, IPicker picker)
    {
        combo.Header = null;
        // Once the template has loaded its header row it keeps the space even with Header = null.
        CollapseTemplatePart(combo, "HeaderContentPresenter");
        combo.PlaceholderText = picker.Title ?? string.Empty;
        if (picker.TitleColor is { } c)
            combo.PlaceholderForeground = new Microsoft.UI.Xaml.Media.SolidColorBrush(
                Windows.UI.Color.FromArgb((byte)(c.Alpha * 255), (byte)(c.Red * 255), (byte)(c.Green * 255), (byte)(c.Blue * 255)));
    }

    /// <summary>Collapses a named element of a control's template, now if loaded, otherwise once it loads.</summary>
    private static void CollapseTemplatePart(Microsoft.UI.Xaml.Controls.Control control, string partName)
    {
        if (!TryCollapse(control, partName))
            control.Loaded += (_, _) => TryCollapse(control, partName);
    }

    private static bool TryCollapse(Microsoft.UI.Xaml.DependencyObject parent, string partName)
    {
        var count = Microsoft.UI.Xaml.Media.VisualTreeHelper.GetChildrenCount(parent);
        for (var i = 0; i < count; i++)
        {
            var child = Microsoft.UI.Xaml.Media.VisualTreeHelper.GetChild(parent, i);
            if (child is Microsoft.UI.Xaml.FrameworkElement fe && fe.Name == partName)
            {
                fe.Visibility = Microsoft.UI.Xaml.Visibility.Collapsed;
                return true;
            }
            if (TryCollapse(child, partName)) return true;
        }
        return false;
    }

    private static void ClearWindowsControl(Microsoft.UI.Xaml.Controls.Control control)
    {
        if (control is Microsoft.UI.Xaml.Controls.CalendarDatePicker) CollapseTemplatePart(control, "CalendarGlyph");
        var transparent = new Microsoft.UI.Xaml.Media.SolidColorBrush(Microsoft.UI.Colors.Transparent);
        var none = new Microsoft.UI.Xaml.Thickness(0);
        control.BorderThickness = none;
        control.Background = transparent;
        foreach (var key in WindowsKeys) control.Resources[key] = transparent;
        control.Resources["TextControlBorderThemeThickness"] = none;
        control.Resources["TextControlBorderThemeThicknessFocused"] = none;
        control.Resources["ComboBoxBorderThemeThickness"] = none;
        control.Resources["CalendarDatePickerBorderThemeThickness"] = none;
        control.Resources["TimePickerBorderThemeThickness"] = none;
    }
#endif
}
