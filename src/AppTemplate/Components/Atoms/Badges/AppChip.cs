using System.Windows.Input;
using AppTemplate.Animations;
using AppTemplate.Components.Atoms.Iconography;
using Microsoft.Maui.Controls.Shapes;

namespace AppTemplate.Components.Atoms.Badges;

/// <summary>
/// ATOM - selectable pill for filters and tags. Tapping toggles <see cref="IsSelected"/> (two-way)
/// and runs <see cref="Command"/> with <see cref="CommandParameter"/>.
/// <code>
/// &lt;ui:AppChip Text="Open" IsSelected="{Binding ShowOpen}" /&gt;
/// &lt;ui:AppChip Text="Vegan" AccentColor="#16A34A" Size="Sm" /&gt;
/// </code>
/// Customization: Size · AccentColor (selected fill/border) · IsToggle.
/// </summary>
public class AppChip : Border
{
    public static readonly BindableProperty TextProperty = BindableProperty.Create(
        nameof(Text), typeof(string), typeof(AppChip), string.Empty,
        propertyChanged: (b, _, n) => ((AppChip)b)._label.Text = (string?)n);

    public static readonly BindableProperty IconProperty = BindableProperty.Create(
        nameof(Icon), typeof(string), typeof(AppChip), null,
        propertyChanged: (b, _, n) =>
        {
            var self = (AppChip)b;
            self._icon.Glyph = (string?)n ?? string.Empty;
            self._icon.IsVisible = !string.IsNullOrEmpty((string?)n);
        });

    public static readonly BindableProperty IsSelectedProperty = BindableProperty.Create(
        nameof(IsSelected), typeof(bool), typeof(AppChip), false, BindingMode.TwoWay,
        propertyChanged: (b, _, _) => ((AppChip)b).ApplyState());

    /// <summary>False = the chip does not toggle itself (single-select groups driven by a parent).</summary>
    public static readonly BindableProperty IsToggleProperty = BindableProperty.Create(
        nameof(IsToggle), typeof(bool), typeof(AppChip), true);

    public static readonly BindableProperty SizeProperty = BindableProperty.Create(
        nameof(Size), typeof(ControlSize), typeof(AppChip), ControlSize.Md,
        propertyChanged: (b, _, _) => ((AppChip)b).ApplySize());

    public static readonly BindableProperty AccentColorProperty = BindableProperty.Create(
        nameof(AccentColor), typeof(Color), typeof(AppChip), null,
        propertyChanged: (b, _, _) => ((AppChip)b).ApplyState());

    public static readonly BindableProperty CommandProperty = BindableProperty.Create(nameof(Command), typeof(ICommand), typeof(AppChip));
    public static readonly BindableProperty CommandParameterProperty = BindableProperty.Create(nameof(CommandParameter), typeof(object), typeof(AppChip));

    private readonly Label _label = new() { VerticalTextAlignment = TextAlignment.Center, LineBreakMode = LineBreakMode.NoWrap };
    private readonly AppIcon _icon = new() { IsVisible = false };

    public AppChip()
    {
        StrokeThickness = 1;
        StrokeShape = new RoundRectangle { CornerRadius = 999 };
        HorizontalOptions = LayoutOptions.Start;
        _label.SetDynamicResource(Label.FontFamilyProperty, "FontSemibold");
        Content = new HorizontalStackLayout { Spacing = 6, VerticalOptions = LayoutOptions.Center, Children = { _icon, _label } };
        GestureRecognizers.Add(new TapGestureRecognizer { Command = new Command(OnTapped) });
        SemanticProperties.SetHint(this, "Double tap to toggle");
        ApplySize();
        ApplyState();
    }

    public event EventHandler? Tapped;

    public string Text { get => (string)GetValue(TextProperty); set => SetValue(TextProperty, value); }
    public string? Icon { get => (string?)GetValue(IconProperty); set => SetValue(IconProperty, value); }
    public bool IsSelected { get => (bool)GetValue(IsSelectedProperty); set => SetValue(IsSelectedProperty, value); }
    public bool IsToggle { get => (bool)GetValue(IsToggleProperty); set => SetValue(IsToggleProperty, value); }
    public ControlSize Size { get => (ControlSize)GetValue(SizeProperty); set => SetValue(SizeProperty, value); }
    public Color? AccentColor { get => (Color?)GetValue(AccentColorProperty); set => SetValue(AccentColorProperty, value); }
    public ICommand? Command { get => (ICommand?)GetValue(CommandProperty); set => SetValue(CommandProperty, value); }
    public object? CommandParameter { get => GetValue(CommandParameterProperty); set => SetValue(CommandParameterProperty, value); }

    private async void OnTapped()
    {
        if (IsToggle) IsSelected = !IsSelected;
        Tapped?.Invoke(this, EventArgs.Empty);
        Command.TryExecute(CommandParameter);
        await this.PressAsync(0.95);
        await this.ReleaseAsync();
    }

    private void ApplySize()
    {
        Padding = Size.Pick(new Thickness(10, 0), new Thickness(14, 0), new Thickness(18, 0));
        MinimumHeightRequest = HeightRequest = Size.Pick(30d, 36d, 44d);
        _label.FontSize = Size.Pick(12d, 14d, 16d);
        _icon.IconSize = Size.Pick(12d, 14d, 16d);
    }

    private void ApplyState()
    {
        var accent = AccentColor;
        if (IsSelected)
        {
            this.SetColor(BackgroundColorProperty, accent, "Primary");
            this.SetColor(StrokeProperty, accent, "Primary");
            var on = accent is null ? null : Buttons.AppButton.ReadableOn(accent);
            _label.SetColor(Label.TextColorProperty, on, "OnPrimary");
            _icon.SetColor(Label.TextColorProperty, on, "OnPrimary");
        }
        else
        {
            SetDynamicResource(BackgroundColorProperty, "Surface");
            SetDynamicResource(StrokeProperty, "BorderStrong");
            _label.SetDynamicResource(Label.TextColorProperty, "TextPrimary");
            _icon.SetColor(Label.TextColorProperty, accent, "TextSecondary");
        }
        SemanticProperties.SetDescription(this, $"{Text}{(IsSelected ? ", selected" : string.Empty)}");
    }
}
