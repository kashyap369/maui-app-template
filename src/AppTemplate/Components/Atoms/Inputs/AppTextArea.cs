namespace AppTemplate.Components.Atoms.Inputs;

/// <summary>
/// ATOM - multi-line text input with the same frame as <see cref="AppEntry"/>. Grows with its content.
/// <code>&lt;ui:AppTextArea Text="{Binding Notes}" Placeholder="Add a note" MinHeight="120" /&gt;</code>
/// Customization: MinHeight · CornerRadius · FieldColor · BorderColor · AccentColor (focus).
/// </summary>
public class AppTextArea : ContentView
{
    public static readonly BindableProperty TextProperty = BindableProperty.Create(
        nameof(Text), typeof(string), typeof(AppTextArea), string.Empty, BindingMode.TwoWay,
        propertyChanged: (b, _, n) =>
        {
            var self = (AppTextArea)b;
            if (self._editor.Text != (string?)n) self._editor.Text = (string?)n;
        });

    public static readonly BindableProperty PlaceholderProperty = BindableProperty.Create(
        nameof(Placeholder), typeof(string), typeof(AppTextArea), string.Empty,
        propertyChanged: (b, _, n) => ((AppTextArea)b)._editor.Placeholder = (string?)n);

    public static readonly BindableProperty IsInvalidProperty = BindableProperty.Create(
        nameof(IsInvalid), typeof(bool), typeof(AppTextArea), false,
        propertyChanged: (b, _, _) => ((AppTextArea)b).UpdateStroke());

    public static readonly BindableProperty MaxLengthProperty = BindableProperty.Create(
        nameof(MaxLength), typeof(int), typeof(AppTextArea), int.MaxValue,
        propertyChanged: (b, _, n) => ((AppTextArea)b)._editor.MaxLength = (int)n);

    public static readonly BindableProperty MinHeightProperty = BindableProperty.Create(
        nameof(MinHeight), typeof(double), typeof(AppTextArea), 96d,
        propertyChanged: (b, _, n) => ((AppTextArea)b)._editor.MinimumHeightRequest = (double)n);

    public static readonly BindableProperty CornerRadiusProperty = BindableProperty.Create(
        nameof(CornerRadius), typeof(double), typeof(AppTextArea), 12d,
        propertyChanged: (b, _, n) => ((AppTextArea)b)._container.StrokeShape = new Microsoft.Maui.Controls.Shapes.RoundRectangle { CornerRadius = (double)n });

    public static readonly BindableProperty FieldColorProperty = BindableProperty.Create(
        nameof(FieldColor), typeof(Color), typeof(AppTextArea), null,
        propertyChanged: (b, _, n) => ((AppTextArea)b)._container.SetColor(BackgroundColorProperty, (Color?)n, "Surface"));

    public static readonly BindableProperty BorderColorProperty = BindableProperty.Create(
        nameof(BorderColor), typeof(Color), typeof(AppTextArea), null,
        propertyChanged: (b, _, _) => ((AppTextArea)b).UpdateStroke());

    public static readonly BindableProperty AccentColorProperty = BindableProperty.Create(
        nameof(AccentColor), typeof(Color), typeof(AppTextArea), null,
        propertyChanged: (b, _, _) => ((AppTextArea)b).UpdateStroke());

    public static readonly BindableProperty DescriptionProperty = BindableProperty.Create(
        nameof(Description), typeof(string), typeof(AppTextArea), null,
        propertyChanged: (b, _, n) => SemanticProperties.SetDescription(((AppTextArea)b)._editor, (string?)n));

    private readonly BorderlessEditor _editor = new() { AutoSize = EditorAutoSizeOption.TextChanges, MinimumHeightRequest = 96 };
    private readonly Border _container;

    public AppTextArea()
    {
        _container = new Border
        {
            Padding = new Thickness(12, 8),
            StrokeThickness = 1,
            StrokeShape = new Microsoft.Maui.Controls.Shapes.RoundRectangle { CornerRadius = 12 },
            Content = _editor,
        };
        _container.SetDynamicResource(BackgroundColorProperty, "Surface");
        Content = _container;

        _editor.TextChanged += (_, e) =>
        {
            Text = e.NewTextValue;
            TextChanged?.Invoke(this, e);
        };
        _editor.Focused += (_, _) => UpdateStroke();
        _editor.Unfocused += (_, _) => UpdateStroke();
        UpdateStroke();
    }

    public event EventHandler<TextChangedEventArgs>? TextChanged;

    public string Text { get => (string)GetValue(TextProperty); set => SetValue(TextProperty, value); }
    public string Placeholder { get => (string)GetValue(PlaceholderProperty); set => SetValue(PlaceholderProperty, value); }
    public bool IsInvalid { get => (bool)GetValue(IsInvalidProperty); set => SetValue(IsInvalidProperty, value); }
    public int MaxLength { get => (int)GetValue(MaxLengthProperty); set => SetValue(MaxLengthProperty, value); }
    public double MinHeight { get => (double)GetValue(MinHeightProperty); set => SetValue(MinHeightProperty, value); }
    public double CornerRadius { get => (double)GetValue(CornerRadiusProperty); set => SetValue(CornerRadiusProperty, value); }
    public Color? FieldColor { get => (Color?)GetValue(FieldColorProperty); set => SetValue(FieldColorProperty, value); }
    public Color? BorderColor { get => (Color?)GetValue(BorderColorProperty); set => SetValue(BorderColorProperty, value); }
    public Color? AccentColor { get => (Color?)GetValue(AccentColorProperty); set => SetValue(AccentColorProperty, value); }
    public string? Description { get => (string?)GetValue(DescriptionProperty); set => SetValue(DescriptionProperty, value); }

    private void UpdateStroke()
    {
        if (IsInvalid) _container.SetDynamicResource(Border.StrokeProperty, "Danger");
        else if (_editor.IsFocused) _container.SetColor(Border.StrokeProperty, AccentColor, "Focus");
        else _container.SetColor(Border.StrokeProperty, BorderColor, "BorderStrong");
    }
}
