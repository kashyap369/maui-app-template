using System.Windows.Input;
using AppTemplate.Animations;
using Microsoft.Maui.Controls.Shapes;

namespace AppTemplate.Components.Atoms.Surfaces;

/// <summary>
/// ATOM - the surface everything sits on: background, hairline border, radius, optional shadow.
/// Set <see cref="Command"/> to make the whole card tappable (adds press feedback).
/// <code>
/// &lt;ui:Card IsElevated="True"&gt; ...content... &lt;/ui:Card&gt;
/// &lt;ui:Card Tone="Primary" CornerRadius="24" HasBorder="False" Padding="24"&gt; ... &lt;/ui:Card&gt;
/// </code>
/// Customization: Tone (tinted surface) · CardColor · BorderColor · HasBorder · CornerRadius · IsElevated · Padding.
/// </summary>
public class Card : Border
{
    public static readonly BindableProperty IsElevatedProperty = BindableProperty.Create(
        nameof(IsElevated), typeof(bool), typeof(Card), false,
        propertyChanged: (b, _, n) => ((Card)b).Shadow = (bool)n ? CreateShadow() : null!);

    /// <summary>Null = neutral surface. A tone gives a tinted (Soft) surface, e.g. a highlighted promo card.</summary>
    public static readonly BindableProperty ToneProperty = BindableProperty.Create(
        nameof(Tone), typeof(Tone?), typeof(Card), null,
        propertyChanged: (b, _, _) => ((Card)b).ApplyColors());

    public static readonly BindableProperty CardColorProperty = BindableProperty.Create(
        nameof(CardColor), typeof(Color), typeof(Card), null,
        propertyChanged: (b, _, _) => ((Card)b).ApplyColors());

    public static readonly BindableProperty BorderColorProperty = BindableProperty.Create(
        nameof(BorderColor), typeof(Color), typeof(Card), null,
        propertyChanged: (b, _, _) => ((Card)b).ApplyColors());

    public static readonly BindableProperty HasBorderProperty = BindableProperty.Create(
        nameof(HasBorder), typeof(bool), typeof(Card), true,
        propertyChanged: (b, _, n) => ((Card)b).StrokeThickness = (bool)n ? 1 : 0);

    public static readonly BindableProperty CornerRadiusProperty = BindableProperty.Create(
        nameof(CornerRadius), typeof(double), typeof(Card), -1d,
        propertyChanged: (b, _, _) => ((Card)b).ApplyShape());

    public static readonly BindableProperty CommandProperty = BindableProperty.Create(
        nameof(Command), typeof(ICommand), typeof(Card), null,
        propertyChanged: (b, _, n) => ((Card)b).UpdateTap((ICommand?)n));

    public static readonly BindableProperty CommandParameterProperty = BindableProperty.Create(
        nameof(CommandParameter), typeof(object), typeof(Card));

    private TapGestureRecognizer? _tap;

    public Card()
    {
        Padding = Tokens.Get("CardPadding", new Thickness(16));
        StrokeThickness = 1;
        ApplyShape();
        ApplyColors();
    }

    public bool IsElevated { get => (bool)GetValue(IsElevatedProperty); set => SetValue(IsElevatedProperty, value); }
    public Tone? Tone { get => (Tone?)GetValue(ToneProperty); set => SetValue(ToneProperty, value); }
    public Color? CardColor { get => (Color?)GetValue(CardColorProperty); set => SetValue(CardColorProperty, value); }
    public Color? BorderColor { get => (Color?)GetValue(BorderColorProperty); set => SetValue(BorderColorProperty, value); }
    public bool HasBorder { get => (bool)GetValue(HasBorderProperty); set => SetValue(HasBorderProperty, value); }

    /// <summary>-1 = RadiusLg token (16).</summary>
    public double CornerRadius { get => (double)GetValue(CornerRadiusProperty); set => SetValue(CornerRadiusProperty, value); }

    public ICommand? Command { get => (ICommand?)GetValue(CommandProperty); set => SetValue(CommandProperty, value); }
    public object? CommandParameter { get => GetValue(CommandParameterProperty); set => SetValue(CommandParameterProperty, value); }

    private void ApplyShape() =>
        StrokeShape = new RoundRectangle { CornerRadius = CornerRadius >= 0 ? CornerRadius : Tokens.Double("RadiusLg", 16) };

    private void ApplyColors()
    {
        var soft = Tone?.Keys().Soft;
        this.SetColor(BackgroundColorProperty, CardColor, soft ?? "Surface");
        this.SetColor(StrokeProperty, BorderColor, soft ?? "Border");
    }

    private static Shadow CreateShadow() => new()
    {
        Brush = new SolidColorBrush(Colors.Black),
        Opacity = 0.08f,
        Radius = 16,
        Offset = new Point(0, 4),
    };

    private void UpdateTap(ICommand? command)
    {
        if (_tap is not null) GestureRecognizers.Remove(_tap);
        _tap = null;
        if (command is null) return;

        _tap = new TapGestureRecognizer();
        _tap.Tapped += async (_, _) =>
        {
            await this.PressAsync(0.98);
            await this.ReleaseAsync();
            Command.TryExecute(CommandParameter);
        };
        GestureRecognizers.Add(_tap);
    }
}
