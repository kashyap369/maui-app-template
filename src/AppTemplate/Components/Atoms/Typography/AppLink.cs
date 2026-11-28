using System.Windows.Input;

namespace AppTemplate.Components.Atoms.Typography;

/// <summary>
/// ATOM - tappable text ("Forgot password?", "Terms", "See all"). 44pt tall touch area, press feedback.
/// <code>&lt;ui:AppLink Text="See all" Command="{Binding SeeAllCommand}" /&gt;</code>
/// Customization: TextColor · FontSize · IsUnderlined · any Label property.
/// </summary>
public class AppLink : Label
{
    public static readonly BindableProperty CommandProperty = BindableProperty.Create(nameof(Command), typeof(ICommand), typeof(AppLink));
    public static readonly BindableProperty CommandParameterProperty = BindableProperty.Create(nameof(CommandParameter), typeof(object), typeof(AppLink));

    public static readonly BindableProperty IsUnderlinedProperty = BindableProperty.Create(
        nameof(IsUnderlined), typeof(bool), typeof(AppLink), false,
        propertyChanged: (b, _, n) => ((AppLink)b).TextDecorations = (bool)n ? TextDecorations.Underline : TextDecorations.None);

    public AppLink()
    {
        SetDynamicResource(StyleProperty, "TextLink");
        MinimumHeightRequest = Tokens.Double("TouchTarget", 44);
        VerticalTextAlignment = TextAlignment.Center;
        var tap = new TapGestureRecognizer();
        tap.Tapped += async (_, _) =>
        {
            await this.FadeToAsync(0.5, 60);
            await this.FadeToAsync(1, 120);
            Clicked?.Invoke(this, EventArgs.Empty);
            Command.TryExecute(CommandParameter);
        };
        GestureRecognizers.Add(tap);
        SemanticProperties.SetHint(this, "Link");
    }

    public event EventHandler? Clicked;

    public ICommand? Command { get => (ICommand?)GetValue(CommandProperty); set => SetValue(CommandProperty, value); }
    public object? CommandParameter { get => GetValue(CommandParameterProperty); set => SetValue(CommandParameterProperty, value); }
    public bool IsUnderlined { get => (bool)GetValue(IsUnderlinedProperty); set => SetValue(IsUnderlinedProperty, value); }
}
