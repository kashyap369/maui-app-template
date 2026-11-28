using System.Windows.Input;
using AppTemplate.Components.Atoms.Buttons;
using AppTemplate.Components.Atoms.Iconography;
using Microsoft.Maui.Controls.Shapes;

namespace AppTemplate.Components.Molecules.Forms;

/// <summary>
/// MOLECULE - minus button + value + plus button (cart quantity, guests, servings).
/// <code>&lt;ui:QuantityStepper Value="{Binding Quantity}" Minimum="1" Maximum="10" /&gt;</code>
/// Customization: Minimum · Maximum · Step · Size · AccentColor · ValueFormat.
/// </summary>
public class QuantityStepper : ContentView
{
    public static readonly BindableProperty ValueProperty = BindableProperty.Create(
        nameof(Value), typeof(int), typeof(QuantityStepper), 0, BindingMode.TwoWay,
        coerceValue: (b, v) => Math.Clamp((int)v, ((QuantityStepper)b).Minimum, ((QuantityStepper)b).Maximum),
        propertyChanged: (b, _, _) => ((QuantityStepper)b).Update());

    public static readonly BindableProperty MinimumProperty = BindableProperty.Create(
        nameof(Minimum), typeof(int), typeof(QuantityStepper), 0,
        propertyChanged: (b, _, _) => ((QuantityStepper)b).Update());

    public static readonly BindableProperty MaximumProperty = BindableProperty.Create(
        nameof(Maximum), typeof(int), typeof(QuantityStepper), 99,
        propertyChanged: (b, _, _) => ((QuantityStepper)b).Update());

    public static readonly BindableProperty StepProperty = BindableProperty.Create(
        nameof(Step), typeof(int), typeof(QuantityStepper), 1);

    public static readonly BindableProperty SizeProperty = BindableProperty.Create(
        nameof(Size), typeof(ControlSize), typeof(QuantityStepper), ControlSize.Md,
        propertyChanged: (b, _, _) => ((QuantityStepper)b).ApplySize());

    public static readonly BindableProperty AccentColorProperty = BindableProperty.Create(
        nameof(AccentColor), typeof(Color), typeof(QuantityStepper), null,
        propertyChanged: (b, _, n) =>
        {
            var self = (QuantityStepper)b;
            self._minus.AccentColor = self._plus.AccentColor = (Color?)n;
        });

    /// <summary>e.g. "{0} kg". Default "{0}".</summary>
    public static readonly BindableProperty ValueFormatProperty = BindableProperty.Create(
        nameof(ValueFormat), typeof(string), typeof(QuantityStepper), "{0}",
        propertyChanged: (b, _, _) => ((QuantityStepper)b).Update());

    public static readonly BindableProperty ValueChangedCommandProperty = BindableProperty.Create(
        nameof(ValueChangedCommand), typeof(ICommand), typeof(QuantityStepper));

    private readonly IconButton _minus = new() { Icon = Icons.Minus, Variant = IconButtonVariant.Soft, Description = "Decrease" };
    private readonly IconButton _plus = new() { Icon = Icons.Plus, Variant = IconButtonVariant.Soft, Description = "Increase" };
    private readonly Label _value = new() { HorizontalTextAlignment = TextAlignment.Center, VerticalTextAlignment = TextAlignment.Center };

    public QuantityStepper()
    {
        HorizontalOptions = LayoutOptions.Start;
        _value.SetDynamicResource(StyleProperty, "TextBodyStrong");
        _minus.Clicked += (_, _) => Change(-Step);
        _plus.Clicked += (_, _) => Change(Step);

        var grid = new Grid { ColumnSpacing = 4, ColumnDefinitions = [new(GridLength.Auto), new(GridLength.Auto), new(GridLength.Auto)] };
        grid.Add(_minus, 0);
        grid.Add(_value, 1);
        grid.Add(_plus, 2);
        var frame = new Border { Padding = 4, StrokeThickness = 1, StrokeShape = new RoundRectangle { CornerRadius = 999 }, Content = grid };
        frame.SetDynamicResource(Border.StrokeProperty, "Border");
        frame.SetDynamicResource(BackgroundColorProperty, "Surface");
        Content = frame;
        ApplySize();
        Update();
    }

    public int Value { get => (int)GetValue(ValueProperty); set => SetValue(ValueProperty, value); }
    public int Minimum { get => (int)GetValue(MinimumProperty); set => SetValue(MinimumProperty, value); }
    public int Maximum { get => (int)GetValue(MaximumProperty); set => SetValue(MaximumProperty, value); }
    public int Step { get => (int)GetValue(StepProperty); set => SetValue(StepProperty, value); }
    public ControlSize Size { get => (ControlSize)GetValue(SizeProperty); set => SetValue(SizeProperty, value); }
    public Color? AccentColor { get => (Color?)GetValue(AccentColorProperty); set => SetValue(AccentColorProperty, value); }
    public string ValueFormat { get => (string)GetValue(ValueFormatProperty); set => SetValue(ValueFormatProperty, value); }
    public ICommand? ValueChangedCommand { get => (ICommand?)GetValue(ValueChangedCommandProperty); set => SetValue(ValueChangedCommandProperty, value); }

    private void Change(int delta)
    {
        var next = Math.Clamp(Value + delta, Minimum, Maximum);
        if (next == Value) return;
        Value = next;
        ValueChangedCommand.TryExecute(next);
    }

    private void ApplySize()
    {
        _minus.Size = _plus.Size = Size == ControlSize.Lg ? ControlSize.Md : ControlSize.Sm;
        _value.MinimumWidthRequest = Size.Pick(28d, 36d, 44d);
        _value.FontSize = Size.Pick(14d, 16d, 18d);
    }

    private void Update()
    {
        _value.Text = string.Format(ValueFormat, Value);
        _minus.IsEnabled = Value > Minimum;
        _plus.IsEnabled = Value < Maximum;
        SemanticProperties.SetDescription(_value, $"Quantity {Value}");
    }
}
