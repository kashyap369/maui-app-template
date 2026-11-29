using System.Windows.Input;

namespace AppTemplate.Components.Atoms.Inputs;

/// <summary>
/// ATOM - checkbox with its label. Tapping the label toggles it too (bigger target).
/// <code>&lt;ui:AppCheckBox Text="Remember me" IsChecked="{Binding RememberMe}" /&gt;</code>
/// <see cref="Command"/> runs only when the user toggles it, not when IsChecked changes from a binding
/// (safe in list rows, memory.md G26).
/// Customization: AccentColor (check color) · TextColor · IsInvalid (danger color) · FontSize.
/// </summary>
public class AppCheckBox : ContentView
{
    public static readonly BindableProperty TextProperty = BindableProperty.Create(
        nameof(Text), typeof(string), typeof(AppCheckBox), string.Empty,
        propertyChanged: (b, _, n) =>
        {
            var self = (AppCheckBox)b;
            self._label.Text = (string)n;
            SemanticProperties.SetDescription(self._box, (string)n);
        });

    public static readonly BindableProperty IsCheckedProperty = BindableProperty.Create(
        nameof(IsChecked), typeof(bool), typeof(AppCheckBox), false, BindingMode.TwoWay,
        propertyChanged: (b, _, n) =>
        {
            // A value pushed in (binding / code) updates the box but is NOT a user action: no Command (G26).
            var self = (AppCheckBox)b;
            if (self._box.IsChecked == (bool)n) return;
            self._fromProperty = true;
            self._box.IsChecked = (bool)n;
            self._fromProperty = false;
        });

    public static readonly BindableProperty AccentColorProperty = BindableProperty.Create(
        nameof(AccentColor), typeof(Color), typeof(AppCheckBox), null,
        propertyChanged: (b, _, _) => ((AppCheckBox)b).ApplyColors());

    public static readonly BindableProperty TextColorProperty = BindableProperty.Create(
        nameof(TextColor), typeof(Color), typeof(AppCheckBox), null,
        propertyChanged: (b, _, n) => ((AppCheckBox)b)._label.SetColor(Label.TextColorProperty, (Color?)n, "TextPrimary"));

    public static readonly BindableProperty FontSizeProperty = BindableProperty.Create(
        nameof(FontSize), typeof(double), typeof(AppCheckBox), 16d,
        propertyChanged: (b, _, n) => ((AppCheckBox)b)._label.FontSize = (double)n);

    public static readonly BindableProperty IsInvalidProperty = BindableProperty.Create(
        nameof(IsInvalid), typeof(bool), typeof(AppCheckBox), false,
        propertyChanged: (b, _, _) => ((AppCheckBox)b).ApplyColors());

    public static readonly BindableProperty CommandProperty = BindableProperty.Create(nameof(Command), typeof(ICommand), typeof(AppCheckBox));

    private readonly CheckBox _box = new() { VerticalOptions = LayoutOptions.Center };
    private readonly Label _label = new() { VerticalOptions = LayoutOptions.Center };
    private bool _fromProperty;

    public AppCheckBox()
    {
        var grid = new Grid { ColumnSpacing = 4, ColumnDefinitions = [new(GridLength.Auto), new(GridLength.Star)] };
        grid.Add(_box, 0);
        grid.Add(_label, 1);
        Content = grid;

        _box.CheckedChanged += (_, e) =>
        {
            IsChecked = e.Value;
            CheckedChanged?.Invoke(this, e);
            if (!_fromProperty) Command.TryExecute(e.Value);   // only when the user toggled it
        };
        _label.GestureRecognizers.Add(new TapGestureRecognizer { Command = new Command(() => _box.IsChecked = !_box.IsChecked) });
        _label.SetDynamicResource(Label.TextColorProperty, "TextPrimary");
        ApplyColors();
    }

    public event EventHandler<CheckedChangedEventArgs>? CheckedChanged;

    public string Text { get => (string)GetValue(TextProperty); set => SetValue(TextProperty, value); }
    public bool IsChecked { get => (bool)GetValue(IsCheckedProperty); set => SetValue(IsCheckedProperty, value); }
    public Color? AccentColor { get => (Color?)GetValue(AccentColorProperty); set => SetValue(AccentColorProperty, value); }
    public Color? TextColor { get => (Color?)GetValue(TextColorProperty); set => SetValue(TextColorProperty, value); }
    public double FontSize { get => (double)GetValue(FontSizeProperty); set => SetValue(FontSizeProperty, value); }
    public bool IsInvalid { get => (bool)GetValue(IsInvalidProperty); set => SetValue(IsInvalidProperty, value); }
    public ICommand? Command { get => (ICommand?)GetValue(CommandProperty); set => SetValue(CommandProperty, value); }

    private void ApplyColors()
    {
        if (IsInvalid) _box.SetDynamicResource(CheckBox.ColorProperty, "Danger");
        else _box.SetColor(CheckBox.ColorProperty, AccentColor, "Primary");
    }
}
