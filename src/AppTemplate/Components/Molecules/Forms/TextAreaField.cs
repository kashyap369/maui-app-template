using AppTemplate.Components.Atoms.Inputs;

namespace AppTemplate.Components.Molecules.Forms;

/// <summary>
/// MOLECULE - label + AppTextArea + character counter + error/hint.
/// <code>&lt;ui:TextAreaField Title="Bio" Text="{Binding Bio}" MaxLength="200" Placeholder="Tell us about you" /&gt;</code>
/// The counter appears automatically when MaxLength is set and turns red at the limit.
/// </summary>
public class TextAreaField : FieldBase
{
    public static readonly BindableProperty TextProperty = BindableProperty.Create(
        nameof(Text), typeof(string), typeof(TextAreaField), string.Empty, BindingMode.TwoWay,
        propertyChanged: (b, _, n) => { var s = (TextAreaField)b; s.Area.Text = (string)n; s.UpdateCounter(); });

    public static readonly BindableProperty PlaceholderProperty = BindableProperty.Create(
        nameof(Placeholder), typeof(string), typeof(TextAreaField), string.Empty,
        propertyChanged: (b, _, n) => ((TextAreaField)b).Area.Placeholder = (string)n);

    public static readonly BindableProperty MaxLengthProperty = BindableProperty.Create(
        nameof(MaxLength), typeof(int), typeof(TextAreaField), int.MaxValue,
        propertyChanged: (b, _, n) => { var s = (TextAreaField)b; s.Area.MaxLength = (int)n; s.UpdateCounter(); });

    public static readonly BindableProperty MinHeightProperty = BindableProperty.Create(
        nameof(MinHeight), typeof(double), typeof(TextAreaField), 96d,
        propertyChanged: (b, _, n) => ((TextAreaField)b).Area.MinHeight = (double)n);

    private readonly Label _counter = new() { HorizontalOptions = LayoutOptions.End, IsVisible = false };

    public TextAreaField()
    {
        _counter.SetDynamicResource(StyleProperty, "TextCaption");
        Area.TextChanged += (_, e) => Text = e.NewTextValue ?? string.Empty;
        var grid = new Grid { RowSpacing = 4, RowDefinitions = [new(GridLength.Auto), new(GridLength.Auto)] };
        grid.Add(Area, 0, 0);
        grid.Add(_counter, 0, 1);
        SetControl(grid);
    }

    public AppTextArea Area { get; } = new();

    public string Text { get => (string)GetValue(TextProperty); set => SetValue(TextProperty, value); }
    public string Placeholder { get => (string)GetValue(PlaceholderProperty); set => SetValue(PlaceholderProperty, value); }
    public int MaxLength { get => (int)GetValue(MaxLengthProperty); set => SetValue(MaxLengthProperty, value); }
    public double MinHeight { get => (double)GetValue(MinHeightProperty); set => SetValue(MinHeightProperty, value); }

    protected override void OnInvalidChanged(bool isInvalid) => Area.IsInvalid = isInvalid;
    protected override void OnTitleChanged(string? title) => Area.Description = title;

    private void UpdateCounter()
    {
        var limited = MaxLength < int.MaxValue;
        _counter.IsVisible = limited;
        if (!limited) return;
        var length = Text?.Length ?? 0;
        _counter.Text = $"{length}/{MaxLength}";
        _counter.SetDynamicResource(Label.TextColorProperty, length >= MaxLength ? "Danger" : "TextSecondary");
    }
}
