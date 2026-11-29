using System.Windows.Input;
using AppTemplate.Animations;
using AppTemplate.Components.Atoms.Buttons;
using AppTemplate.Components.Atoms.Iconography;
using AppTemplate.Components.Atoms.Typography;
using Microsoft.Maui.Controls.Shapes;

namespace AppTemplate.Components.Molecules.Feedback;

/// <summary>
/// MOLECULE - inline banner = status icon + title + message on a tinted (or solid) surface, with an optional
/// action link and close button. It hides itself while it has no text, so you can bind it straight to an error string.
/// <code>
/// &lt;ui:InlineAlert Tone="Danger" Message="{Binding FormError}" /&gt;
/// &lt;ui:InlineAlert Tone="Primary" Icon="{x:Static ui:Icons.Gift}" Title="New" Message="..." AccentColor="#7C3AED" /&gt;
/// &lt;ui:InlineAlert Tone="Info" Message="Update ready" ActionText="Restart" ActionCommand="{Binding RestartCommand}"
///                 IsDismissible="True" IsDismissed="{Binding UpdateHidden}" /&gt;
/// </code>
/// Customization: Tone · IsSolid · Icon (override) · AccentColor (icon + tint, or fill when solid) · CornerRadius.
/// </summary>
public class InlineAlert : Border
{
    public static readonly BindableProperty ToneProperty = BindableProperty.Create(
        nameof(Tone), typeof(Tone), typeof(InlineAlert), Tone.Info,
        propertyChanged: (b, _, _) => ((InlineAlert)b).ApplyTone());

    /// <summary>False (default) = soft tint; true = solid fill with inverse text.</summary>
    public static readonly BindableProperty IsSolidProperty = BindableProperty.Create(
        nameof(IsSolid), typeof(bool), typeof(InlineAlert), false,
        propertyChanged: (b, _, _) => ((InlineAlert)b).ApplyTone());

    public static readonly BindableProperty TitleProperty = BindableProperty.Create(
        nameof(Title), typeof(string), typeof(InlineAlert), null,
        propertyChanged: (b, _, _) => ((InlineAlert)b).UpdateText());

    public static readonly BindableProperty MessageProperty = BindableProperty.Create(
        nameof(Message), typeof(string), typeof(InlineAlert), null,
        propertyChanged: (b, _, _) => ((InlineAlert)b).UpdateText());

    /// <summary>Overrides the tone's default icon.</summary>
    public static readonly BindableProperty IconProperty = BindableProperty.Create(
        nameof(Icon), typeof(string), typeof(InlineAlert), null,
        propertyChanged: (b, _, _) => ((InlineAlert)b).ApplyTone());

    public static readonly BindableProperty AccentColorProperty = BindableProperty.Create(
        nameof(AccentColor), typeof(Color), typeof(InlineAlert), null,
        propertyChanged: (b, _, _) => ((InlineAlert)b).ApplyTone());

    public static readonly BindableProperty CornerRadiusProperty = BindableProperty.Create(
        nameof(CornerRadius), typeof(double), typeof(InlineAlert), 12d,
        propertyChanged: (b, _, n) => ((InlineAlert)b).StrokeShape = new RoundRectangle { CornerRadius = (double)n });

    /// <summary>Text of the trailing action link (hidden while empty).</summary>
    public static readonly BindableProperty ActionTextProperty = BindableProperty.Create(
        nameof(ActionText), typeof(string), typeof(InlineAlert), null,
        propertyChanged: (b, _, n) =>
        {
            var alert = (InlineAlert)b;
            alert._action.Text = (string?)n;
            alert._action.IsVisible = !string.IsNullOrEmpty((string?)n);
        });

    public static readonly BindableProperty ActionCommandProperty = BindableProperty.Create(
        nameof(ActionCommand), typeof(ICommand), typeof(InlineAlert), null,
        propertyChanged: (b, _, n) => ((InlineAlert)b)._action.Command = (ICommand?)n);

    /// <summary>Shows a close button. Tapping it sets <see cref="IsDismissed"/> and runs <see cref="DismissCommand"/>.</summary>
    public static readonly BindableProperty IsDismissibleProperty = BindableProperty.Create(
        nameof(IsDismissible), typeof(bool), typeof(InlineAlert), false,
        propertyChanged: (b, _, n) => ((InlineAlert)b)._close.IsVisible = (bool)n);

    /// <summary>Two-way: true after the user closed it. Bind it to keep the alert closed (or set false to show it again).</summary>
    public static readonly BindableProperty IsDismissedProperty = BindableProperty.Create(
        nameof(IsDismissed), typeof(bool), typeof(InlineAlert), false, BindingMode.TwoWay,
        propertyChanged: (b, _, _) => ((InlineAlert)b).UpdateVisibility());

    public static readonly BindableProperty DismissCommandProperty = BindableProperty.Create(
        nameof(DismissCommand), typeof(ICommand), typeof(InlineAlert));

    private readonly AppIcon _icon = new() { IconSize = 18, VerticalOptions = LayoutOptions.Start, Margin = new Thickness(0, 1, 0, 0) };
    private readonly Label _title = new() { IsVisible = false };
    private readonly Label _message = new() { IsVisible = false };
    private readonly VerticalStackLayout _text;
    private readonly AppLink _action = new() { IsVisible = false, VerticalOptions = LayoutOptions.Center, IsUnderlined = false };
    private readonly IconButton _close = new()
    {
        Icon = Icons.X, Size = ControlSize.Sm, IconSize = 16, Description = "Dismiss",
        IsVisible = false, VerticalOptions = LayoutOptions.Start, Margin = new Thickness(0, -8, -8, -8),
    };

    public InlineAlert()
    {
        Padding = new Thickness(14, 12);
        StrokeThickness = 1;
        StrokeShape = new RoundRectangle { CornerRadius = 12 };
        IsVisible = false;
        _title.SetDynamicResource(StyleProperty, "TextBodyStrong");
        _message.SetDynamicResource(StyleProperty, "TextSecondary");
        _action.SetDynamicResource(Label.FontFamilyProperty, "FontSemibold");
        _close.Clicked += async (_, _) => await DismissAsync();
        _text = new VerticalStackLayout { Spacing = 2, VerticalOptions = LayoutOptions.Center, Children = { _title, _message } };

        var grid = new Grid
        {
            ColumnSpacing = 10,
            ColumnDefinitions = [new(GridLength.Auto), new(GridLength.Star), new(GridLength.Auto), new(GridLength.Auto)],
        };
        grid.Add(_icon, 0);
        grid.Add(_text, 1);
        grid.Add(_action, 2);
        grid.Add(_close, 3);
        Content = grid;
        ApplyTone();
    }

    public Tone Tone { get => (Tone)GetValue(ToneProperty); set => SetValue(ToneProperty, value); }
    public bool IsSolid { get => (bool)GetValue(IsSolidProperty); set => SetValue(IsSolidProperty, value); }
    public string? Title { get => (string?)GetValue(TitleProperty); set => SetValue(TitleProperty, value); }
    public string? Message { get => (string?)GetValue(MessageProperty); set => SetValue(MessageProperty, value); }
    public string? Icon { get => (string?)GetValue(IconProperty); set => SetValue(IconProperty, value); }
    public Color? AccentColor { get => (Color?)GetValue(AccentColorProperty); set => SetValue(AccentColorProperty, value); }
    public double CornerRadius { get => (double)GetValue(CornerRadiusProperty); set => SetValue(CornerRadiusProperty, value); }
    public string? ActionText { get => (string?)GetValue(ActionTextProperty); set => SetValue(ActionTextProperty, value); }
    public ICommand? ActionCommand { get => (ICommand?)GetValue(ActionCommandProperty); set => SetValue(ActionCommandProperty, value); }
    public bool IsDismissible { get => (bool)GetValue(IsDismissibleProperty); set => SetValue(IsDismissibleProperty, value); }
    public bool IsDismissed { get => (bool)GetValue(IsDismissedProperty); set => SetValue(IsDismissedProperty, value); }
    public ICommand? DismissCommand { get => (ICommand?)GetValue(DismissCommandProperty); set => SetValue(DismissCommandProperty, value); }

    private void ApplyTone()
    {
        var keys = Tone.Keys();
        if (IsSolid)
        {
            var content = AccentColor is null ? null : AppButton.ReadableOn(AccentColor);
            this.SetColor(BackgroundColorProperty, AccentColor, keys.Solid);
            this.SetColor(StrokeProperty, AccentColor, keys.Solid);
            foreach (var label in new Label[] { _icon, _title, _message, _action })
                label.SetColor(Label.TextColorProperty, content, keys.OnSolid);
            _close.SetColor(Button.TextColorProperty, content, keys.OnSolid);
            _message.Opacity = 0.9;
        }
        else
        {
            var tint = AccentColor?.WithAlpha(0.12f);
            this.SetColor(BackgroundColorProperty, tint, keys.Soft);
            this.SetColor(StrokeProperty, tint, keys.Soft);
            _icon.SetColor(Label.TextColorProperty, AccentColor, keys.OnSoft);
            _action.SetColor(Label.TextColorProperty, AccentColor, keys.OnSoft);
            _close.SetColor(Button.TextColorProperty, null, "TextSecondary");
            // Explicit tokens, not ClearValue: ClearValue does not remove a DynamicResource set in the solid branch,
            // so a Banner switched to IsSolid=False kept its inverse (white) text.
            _title.SetDynamicResource(Label.TextColorProperty, "TextPrimary");
            _message.SetDynamicResource(Label.TextColorProperty, "TextSecondary");
            _message.Opacity = 1;
        }
        _icon.Glyph = Icon ?? Tone switch
        {
            Tone.Success => Icons.CircleCheck,
            Tone.Warning => Icons.TriangleAlert,
            Tone.Danger => Icons.CircleAlert,
            Tone.Primary => Icons.Sparkles,
            _ => Icons.Info,
        };
    }

    private async Task DismissAsync()
    {
        await this.FadeOutAsync();
        IsDismissed = true;
        Opacity = 1;
        DismissCommand.TryExecute(null);
    }

    /// <summary>Whether the alert shows. Default: when it has text and was not dismissed. Subclasses add conditions (see <see cref="OfflineBanner"/>).</summary>
    protected virtual bool ShouldShow(bool hasText) => hasText;

    /// <summary>Re-evaluates <see cref="ShouldShow"/>; call when a subclass condition changes.</summary>
    protected void UpdateVisibility() => IsVisible = !IsDismissed && ShouldShow(_title.IsVisible || _message.IsVisible);

    private void UpdateText()
    {
        _title.Text = Title;
        _title.IsVisible = !string.IsNullOrEmpty(Title);
        _message.Text = Message;
        _message.IsVisible = !string.IsNullOrEmpty(Message);
        UpdateVisibility();
        // On the text block, not the Border: a description on a container hides its buttons from screen readers (G8).
        SemanticProperties.SetDescription(_text, string.Join(". ", new[] { Title, Message }.Where(s => !string.IsNullOrEmpty(s))));
    }
}
