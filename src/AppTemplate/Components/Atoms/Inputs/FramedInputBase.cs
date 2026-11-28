using AppTemplate.Components.Atoms.Iconography;
using Microsoft.Maui.Controls.Shapes;

namespace AppTemplate.Components.Atoms.Inputs;

/// <summary>
/// Shared frame for input atoms that wrap a native control (AppPicker, AppDatePicker, AppTimePicker):
/// same border, radius, colors, focus and invalid behavior as <see cref="AppEntry"/>.
/// Derived classes call <see cref="SetControl"/> once with their borderless native control.
/// </summary>
public abstract class FramedInputBase : ContentView
{
    public static readonly BindableProperty SizeProperty = BindableProperty.Create(
        nameof(Size), typeof(ControlSize), typeof(FramedInputBase), ControlSize.Md,
        propertyChanged: (b, _, _) => ((FramedInputBase)b).ApplySize());

    public static readonly BindableProperty CornerRadiusProperty = BindableProperty.Create(
        nameof(CornerRadius), typeof(double), typeof(FramedInputBase), 12d,
        propertyChanged: (b, _, n) => ((FramedInputBase)b).FieldFrame.StrokeShape = new RoundRectangle { CornerRadius = (double)n });

    public static readonly BindableProperty FieldColorProperty = BindableProperty.Create(
        nameof(FieldColor), typeof(Color), typeof(FramedInputBase), null,
        propertyChanged: (b, _, n) => ((FramedInputBase)b).FieldFrame.SetColor(BackgroundColorProperty, (Color?)n, "Surface"));

    public static readonly BindableProperty BorderColorProperty = BindableProperty.Create(
        nameof(BorderColor), typeof(Color), typeof(FramedInputBase), null,
        propertyChanged: (b, _, _) => ((FramedInputBase)b).UpdateStroke());

    public static readonly BindableProperty AccentColorProperty = BindableProperty.Create(
        nameof(AccentColor), typeof(Color), typeof(FramedInputBase), null,
        propertyChanged: (b, _, _) => ((FramedInputBase)b).UpdateStroke());

    public static readonly BindableProperty IsInvalidProperty = BindableProperty.Create(
        nameof(IsInvalid), typeof(bool), typeof(FramedInputBase), false,
        propertyChanged: (b, _, _) => ((FramedInputBase)b).UpdateStroke());

    public static readonly BindableProperty LeadingIconProperty = BindableProperty.Create(
        nameof(LeadingIcon), typeof(string), typeof(FramedInputBase), null,
        propertyChanged: (b, _, n) =>
        {
            var self = (FramedInputBase)b;
            self.Leading.Glyph = (string?)n ?? string.Empty;
            self.Leading.IsVisible = !string.IsNullOrEmpty((string?)n);
        });

    public static readonly BindableProperty DescriptionProperty = BindableProperty.Create(
        nameof(Description), typeof(string), typeof(FramedInputBase), null,
        propertyChanged: (b, _, n) => { if (((FramedInputBase)b)._control is { } c) SemanticProperties.SetDescription(c, (string?)n); });

    protected readonly Border FieldFrame;
    protected readonly AppIcon Leading = new() { IconSize = 18, IsVisible = false, VerticalOptions = LayoutOptions.Center };
    protected readonly AppIcon Trailing = new() { IconSize = 18, VerticalOptions = LayoutOptions.Center, InputTransparent = true };
    private readonly Grid _grid = new() { ColumnSpacing = 10, ColumnDefinitions = [new(GridLength.Auto), new(GridLength.Star), new(GridLength.Auto)] };
    private View? _control;

    protected FramedInputBase()
    {
        Leading.SetDynamicResource(Label.TextColorProperty, "TextMuted");
        Trailing.SetDynamicResource(Label.TextColorProperty, "TextSecondary");
        _grid.Add(Leading, 0);
        _grid.Add(Trailing, 2);
        FieldFrame = new Border
        {
            Padding = new Thickness(14, 0),
            StrokeThickness = 1,
            StrokeShape = new RoundRectangle { CornerRadius = 12 },
            Content = _grid,
        };
        FieldFrame.SetDynamicResource(BackgroundColorProperty, "Surface");
        Content = FieldFrame;
        ApplySize();
        UpdateStroke();
    }

    public ControlSize Size { get => (ControlSize)GetValue(SizeProperty); set => SetValue(SizeProperty, value); }
    public double CornerRadius { get => (double)GetValue(CornerRadiusProperty); set => SetValue(CornerRadiusProperty, value); }
    public Color? FieldColor { get => (Color?)GetValue(FieldColorProperty); set => SetValue(FieldColorProperty, value); }
    public Color? BorderColor { get => (Color?)GetValue(BorderColorProperty); set => SetValue(BorderColorProperty, value); }
    public Color? AccentColor { get => (Color?)GetValue(AccentColorProperty); set => SetValue(AccentColorProperty, value); }
    public bool IsInvalid { get => (bool)GetValue(IsInvalidProperty); set => SetValue(IsInvalidProperty, value); }
    public string? LeadingIcon { get => (string?)GetValue(LeadingIconProperty); set => SetValue(LeadingIconProperty, value); }
    public string? Description { get => (string?)GetValue(DescriptionProperty); set => SetValue(DescriptionProperty, value); }

    protected void SetControl(View control, string trailingGlyph)
    {
        _control = control;
        control.VerticalOptions = LayoutOptions.Center;
        _grid.Add(control, 1);
        Trailing.Glyph = trailingGlyph;
        control.Focused += (_, _) => UpdateStroke();
        control.Unfocused += (_, _) => UpdateStroke();
        FieldFrame.GestureRecognizers.Add(new TapGestureRecognizer { Command = new Command(() => control.Focus()) });
        ApplySize();
    }

    protected virtual void ApplyFontSize(double size) { }

    private void ApplySize()
    {
        FieldFrame.MinimumHeightRequest = Size.Pick(40d, 48d, 56d);
        ApplyFontSize(Size.Pick(14d, 16d, 18d));
    }

    private void UpdateStroke()
    {
        if (IsInvalid) FieldFrame.SetDynamicResource(Border.StrokeProperty, "Danger");
        else if (_control?.IsFocused == true) FieldFrame.SetColor(Border.StrokeProperty, AccentColor, "Focus");
        else FieldFrame.SetColor(Border.StrokeProperty, BorderColor, "BorderStrong");
    }
}
