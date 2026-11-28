using System.Windows.Input;
using AppTemplate.Animations;
using Microsoft.Maui.Controls.Shapes;

namespace AppTemplate.Components.Atoms.Inputs;

/// <summary>
/// ATOM - one-time-code input: N boxes backed by ONE hidden native entry (so paste, autofill
/// and the numeric keyboard work). Runs <see cref="CompletedCommand"/> when every box is filled.
/// <code>&lt;ui:OtpInput Code="{Binding Code}" Length="6" CompletedCommand="{Binding VerifyCommand}" /&gt;</code>
/// Customization: Length · BoxSize · CornerRadius · AccentColor (active box) · IsPassword · IsInvalid.
/// </summary>
public class OtpInput : ContentView
{
    public static readonly BindableProperty CodeProperty = BindableProperty.Create(
        nameof(Code), typeof(string), typeof(OtpInput), string.Empty, BindingMode.TwoWay,
        propertyChanged: (b, _, n) => { var s = (OtpInput)b; if (s._entry.Text != (string)n) s._entry.Text = (string)n; s.Render(); });

    public static readonly BindableProperty LengthProperty = BindableProperty.Create(
        nameof(Length), typeof(int), typeof(OtpInput), 6,
        propertyChanged: (b, _, _) => ((OtpInput)b).Build());

    public static readonly BindableProperty BoxSizeProperty = BindableProperty.Create(
        nameof(BoxSize), typeof(double), typeof(OtpInput), 48d,
        propertyChanged: (b, _, _) => ((OtpInput)b).Build());

    public static readonly BindableProperty CornerRadiusProperty = BindableProperty.Create(
        nameof(CornerRadius), typeof(double), typeof(OtpInput), 12d,
        propertyChanged: (b, _, _) => ((OtpInput)b).Build());

    public static readonly BindableProperty AccentColorProperty = BindableProperty.Create(
        nameof(AccentColor), typeof(Color), typeof(OtpInput), null,
        propertyChanged: (b, _, _) => ((OtpInput)b).Render());

    public static readonly BindableProperty IsPasswordProperty = BindableProperty.Create(
        nameof(IsPassword), typeof(bool), typeof(OtpInput), false,
        propertyChanged: (b, _, _) => ((OtpInput)b).Render());

    public static readonly BindableProperty IsInvalidProperty = BindableProperty.Create(
        nameof(IsInvalid), typeof(bool), typeof(OtpInput), false,
        propertyChanged: async (b, _, n) =>
        {
            var self = (OtpInput)b;
            self.Render();
            if ((bool)n) await self._boxes.ShakeAsync();
        });

    public static readonly BindableProperty CompletedCommandProperty = BindableProperty.Create(
        nameof(CompletedCommand), typeof(ICommand), typeof(OtpInput));

    private readonly HorizontalStackLayout _boxes = new() { Spacing = 8, HorizontalOptions = LayoutOptions.Center };
    private readonly List<(Border Box, Label Digit)> _cells = [];
    private readonly OneTimeCodeEntry _entry = new()
    {
        Keyboard = Keyboard.Numeric,
        Opacity = 0.02,               // invisible but focusable (opacity 0 can refuse focus on some platforms)
        TextColor = Colors.Transparent,
        HorizontalOptions = LayoutOptions.Fill,
        VerticalOptions = LayoutOptions.Fill,
    };

    public OtpInput()
    {
        _entry.TextChanged += OnTextChanged;
        _entry.Focused += (_, _) => Render();
        _entry.Unfocused += (_, _) => Render();
        SemanticProperties.SetDescription(_entry, "Verification code");
        Content = new Grid { Children = { _boxes, _entry } };
        Build();
    }

    public string Code { get => (string)GetValue(CodeProperty); set => SetValue(CodeProperty, value); }
    public int Length { get => (int)GetValue(LengthProperty); set => SetValue(LengthProperty, value); }
    public double BoxSize { get => (double)GetValue(BoxSizeProperty); set => SetValue(BoxSizeProperty, value); }
    public double CornerRadius { get => (double)GetValue(CornerRadiusProperty); set => SetValue(CornerRadiusProperty, value); }
    public Color? AccentColor { get => (Color?)GetValue(AccentColorProperty); set => SetValue(AccentColorProperty, value); }
    public bool IsPassword { get => (bool)GetValue(IsPasswordProperty); set => SetValue(IsPasswordProperty, value); }
    public bool IsInvalid { get => (bool)GetValue(IsInvalidProperty); set => SetValue(IsInvalidProperty, value); }
    public ICommand? CompletedCommand { get => (ICommand?)GetValue(CompletedCommandProperty); set => SetValue(CompletedCommandProperty, value); }

    public new bool Focus() => _entry.Focus();

    private void OnTextChanged(object? sender, TextChangedEventArgs e)
    {
        var digits = new string((e.NewTextValue ?? string.Empty).Where(char.IsDigit).Take(Length).ToArray());
        if (digits != e.NewTextValue)
        {
            _entry.Text = digits; // re-enters with the cleaned value
            return;
        }
        Code = digits;
        Render();
        if (digits.Length == Length) CompletedCommand.TryExecute(digits);
    }

    private void Build()
    {
        _boxes.Children.Clear();
        _cells.Clear();
        _entry.MaxLength = Length;
        for (var i = 0; i < Length; i++)
        {
            var digit = new Label { HorizontalTextAlignment = TextAlignment.Center, VerticalTextAlignment = TextAlignment.Center, FontSize = Math.Round(BoxSize * 0.45) };
            digit.SetDynamicResource(Label.FontFamilyProperty, "FontSemibold");
            digit.SetDynamicResource(Label.TextColorProperty, "TextPrimary");
            var box = new Border
            {
                WidthRequest = BoxSize,
                HeightRequest = BoxSize * 1.15,
                StrokeThickness = 1.5,
                StrokeShape = new RoundRectangle { CornerRadius = CornerRadius },
                Content = digit,
            };
            box.SetDynamicResource(BackgroundColorProperty, "Surface");
            _cells.Add((box, digit));
            _boxes.Add(box);
        }
        Render();
    }

    private void Render()
    {
        var code = Code ?? string.Empty;
        for (var i = 0; i < _cells.Count; i++)
        {
            var (box, digit) = _cells[i];
            digit.Text = i < code.Length ? (IsPassword ? "•" : code[i].ToString()) : string.Empty;
            var active = _entry.IsFocused && (i == code.Length || (code.Length == Length && i == Length - 1));
            if (IsInvalid) box.SetDynamicResource(Border.StrokeProperty, "Danger");
            else if (active) box.SetColor(Border.StrokeProperty, AccentColor, "Focus");
            else box.SetDynamicResource(Border.StrokeProperty, i < code.Length ? "BorderStrong" : "Border");
        }
    }
}
