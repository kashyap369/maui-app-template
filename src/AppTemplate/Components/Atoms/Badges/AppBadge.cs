using AppTemplate.Components.Atoms.Iconography;
using Microsoft.Maui.Controls.Shapes;

namespace AppTemplate.Components.Atoms.Badges;

/// <summary>
/// ATOM - small status pill: "Paid", "Overdue", "Beta", "3 new".
/// <code>
/// &lt;ui:AppBadge Text="Paid" Tone="Success" Icon="{x:Static ui:Icons.Check}" /&gt;
/// &lt;ui:AppBadge Text="PRO" IsSolid="True" AccentColor="#7C3AED" Size="Sm" /&gt;
/// </code>
/// Customization: Tone · IsSolid (filled vs tinted) · Size · AccentColor (background) · ContentColor (text/icon).
/// </summary>
public class AppBadge : Border
{
    public static readonly BindableProperty TextProperty = BindableProperty.Create(
        nameof(Text), typeof(string), typeof(AppBadge), string.Empty,
        propertyChanged: (b, _, n) => ((AppBadge)b)._label.Text = (string?)n);

    public static readonly BindableProperty ToneProperty = BindableProperty.Create(
        nameof(Tone), typeof(Tone), typeof(AppBadge), Tone.Neutral,
        propertyChanged: (b, _, _) => ((AppBadge)b).ApplyColors());

    public static readonly BindableProperty IsSolidProperty = BindableProperty.Create(
        nameof(IsSolid), typeof(bool), typeof(AppBadge), false,
        propertyChanged: (b, _, _) => ((AppBadge)b).ApplyColors());

    public static readonly BindableProperty SizeProperty = BindableProperty.Create(
        nameof(Size), typeof(ControlSize), typeof(AppBadge), ControlSize.Md,
        propertyChanged: (b, _, _) => ((AppBadge)b).ApplySize());

    public static readonly BindableProperty AccentColorProperty = BindableProperty.Create(
        nameof(AccentColor), typeof(Color), typeof(AppBadge), null,
        propertyChanged: (b, _, _) => ((AppBadge)b).ApplyColors());

    public static readonly BindableProperty ContentColorProperty = BindableProperty.Create(
        nameof(ContentColor), typeof(Color), typeof(AppBadge), null,
        propertyChanged: (b, _, _) => ((AppBadge)b).ApplyColors());

    public static readonly BindableProperty IconProperty = BindableProperty.Create(
        nameof(Icon), typeof(string), typeof(AppBadge), null,
        propertyChanged: (b, _, n) =>
        {
            var self = (AppBadge)b;
            self._icon.Glyph = (string?)n ?? string.Empty;
            self._icon.IsVisible = !string.IsNullOrEmpty((string?)n);
        });

    private readonly Label _label = new() { VerticalTextAlignment = TextAlignment.Center, LineBreakMode = LineBreakMode.NoWrap };
    private readonly AppIcon _icon = new() { IsVisible = false };

    public AppBadge()
    {
        StrokeThickness = 0;
        StrokeShape = new RoundRectangle { CornerRadius = 999 };
        HorizontalOptions = LayoutOptions.Start;
        VerticalOptions = LayoutOptions.Center;
        _label.SetDynamicResource(Label.FontFamilyProperty, "FontSemibold");
        Content = new HorizontalStackLayout { Spacing = 4, Children = { _icon, _label } };
        ApplySize();
        ApplyColors();
    }

    public string Text { get => (string)GetValue(TextProperty); set => SetValue(TextProperty, value); }
    public Tone Tone { get => (Tone)GetValue(ToneProperty); set => SetValue(ToneProperty, value); }
    public bool IsSolid { get => (bool)GetValue(IsSolidProperty); set => SetValue(IsSolidProperty, value); }
    public ControlSize Size { get => (ControlSize)GetValue(SizeProperty); set => SetValue(SizeProperty, value); }
    public Color? AccentColor { get => (Color?)GetValue(AccentColorProperty); set => SetValue(AccentColorProperty, value); }
    public Color? ContentColor { get => (Color?)GetValue(ContentColorProperty); set => SetValue(ContentColorProperty, value); }
    public string? Icon { get => (string?)GetValue(IconProperty); set => SetValue(IconProperty, value); }

    private void ApplySize()
    {
        Padding = Size.Pick(new Thickness(6, 1), new Thickness(8, 3), new Thickness(10, 5));
        _label.FontSize = Size.Pick(10d, 12d, 14d);
        _icon.IconSize = Size.Pick(10d, 12d, 14d);
    }

    private void ApplyColors()
    {
        var keys = Tone.Keys();
        var accent = AccentColor;
        Color? content;
        if (IsSolid)
        {
            this.SetColor(BackgroundColorProperty, accent, keys.Solid);
            content = ContentColor ?? (accent is null ? null : Buttons.AppButton.ReadableOn(accent));
            _label.SetColor(Label.TextColorProperty, content, keys.OnSolid);
            _icon.SetColor(Label.TextColorProperty, content, keys.OnSolid);
        }
        else
        {
            this.SetColor(BackgroundColorProperty, accent?.WithAlpha(0.15f), keys.Soft);
            content = ContentColor ?? accent;
            _label.SetColor(Label.TextColorProperty, content, keys.OnSoft);
            _icon.SetColor(Label.TextColorProperty, content, keys.OnSoft);
        }
    }
}
