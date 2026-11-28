using AppTemplate.Components.Atoms.Iconography;

namespace AppTemplate.Components.Molecules.Data;

/// <summary>
/// MOLECULE - "label ........ value" row for details screens, receipts and summaries.
/// <code>
/// &lt;ui:KeyValueRow Key="Subtotal" Value="$120.00" /&gt;
/// &lt;ui:KeyValueRow Key="Total" Value="$132.40" IsEmphasized="True" /&gt;
/// &lt;ui:KeyValueRow Key="Status" Value="Overdue" ValueTone="Danger" Icon="{x:Static ui:Icons.Clock}" /&gt;
/// </code>
/// Customization: Icon · IsEmphasized (bigger, bold) · ValueTone · ValueColor.
/// </summary>
public class KeyValueRow : ContentView
{
    public static readonly BindableProperty KeyProperty = BindableProperty.Create(
        nameof(Key), typeof(string), typeof(KeyValueRow), string.Empty,
        propertyChanged: (b, _, _) => ((KeyValueRow)b).UpdateText());

    public static readonly BindableProperty ValueProperty = BindableProperty.Create(
        nameof(Value), typeof(string), typeof(KeyValueRow), string.Empty,
        propertyChanged: (b, _, _) => ((KeyValueRow)b).UpdateText());

    public static readonly BindableProperty IconProperty = BindableProperty.Create(
        nameof(Icon), typeof(string), typeof(KeyValueRow), null,
        propertyChanged: (b, _, n) => { var s = (KeyValueRow)b; s._icon.Glyph = (string?)n ?? string.Empty; s._icon.IsVisible = !string.IsNullOrEmpty((string?)n); });

    public static readonly BindableProperty IsEmphasizedProperty = BindableProperty.Create(
        nameof(IsEmphasized), typeof(bool), typeof(KeyValueRow), false,
        propertyChanged: (b, _, _) => ((KeyValueRow)b).ApplyStyle());

    public static readonly BindableProperty ValueToneProperty = BindableProperty.Create(
        nameof(ValueTone), typeof(Tone?), typeof(KeyValueRow), null,
        propertyChanged: (b, _, _) => ((KeyValueRow)b).ApplyStyle());

    public static readonly BindableProperty ValueColorProperty = BindableProperty.Create(
        nameof(ValueColor), typeof(Color), typeof(KeyValueRow), null,
        propertyChanged: (b, _, _) => ((KeyValueRow)b).ApplyStyle());

    private readonly AppIcon _icon = new() { IconSize = 16, IsVisible = false, VerticalOptions = LayoutOptions.Center };
    private readonly Label _key = new() { VerticalOptions = LayoutOptions.Center };
    private readonly Label _value = new() { HorizontalTextAlignment = TextAlignment.End, VerticalOptions = LayoutOptions.Center };

    public KeyValueRow()
    {
        _icon.SetDynamicResource(Label.TextColorProperty, "TextMuted");
        var grid = new Grid
        {
            Padding = new Thickness(0, 6),
            ColumnSpacing = 8,
            ColumnDefinitions = [new(GridLength.Auto), new(GridLength.Star), new(GridLength.Auto)],
        };
        grid.Add(_icon, 0);
        grid.Add(_key, 1);
        grid.Add(_value, 2);
        Content = grid;
        ApplyStyle();
    }

    public string Key { get => (string)GetValue(KeyProperty); set => SetValue(KeyProperty, value); }
    public string Value { get => (string)GetValue(ValueProperty); set => SetValue(ValueProperty, value); }
    public string? Icon { get => (string?)GetValue(IconProperty); set => SetValue(IconProperty, value); }
    public bool IsEmphasized { get => (bool)GetValue(IsEmphasizedProperty); set => SetValue(IsEmphasizedProperty, value); }
    public Tone? ValueTone { get => (Tone?)GetValue(ValueToneProperty); set => SetValue(ValueToneProperty, value); }
    public Color? ValueColor { get => (Color?)GetValue(ValueColorProperty); set => SetValue(ValueColorProperty, value); }

    private void UpdateText()
    {
        _key.Text = Key;
        _value.Text = Value;
        SemanticProperties.SetDescription(this, $"{Key}: {Value}");
    }

    private void ApplyStyle()
    {
        _key.SetDynamicResource(StyleProperty, IsEmphasized ? "TextBodyStrong" : "TextSecondary");
        _value.SetDynamicResource(StyleProperty, IsEmphasized ? "TextTitle3" : "TextBodyStrong");
        var toneKey = ValueTone is { } tone ? (tone == Tone.Primary ? "Primary" : tone.Keys().OnSoft) : "TextPrimary";
        _value.SetColor(Label.TextColorProperty, ValueColor, toneKey);
    }
}
