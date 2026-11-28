using Microsoft.Maui.Controls.Shapes;

namespace AppTemplate.Components.Atoms.Badges;

/// <summary>
/// ATOM - notification counter ("3", "99+") or a status dot. Hides itself at 0 unless ShowZero.
/// <code>
/// &lt;ui:CountBadge Count="{Binding Unread}" /&gt;
/// &lt;ui:CountBadge IsDot="True" Tone="Success" /&gt;   (online dot)
/// </code>
/// Customization: Tone · AccentColor · Size · Max · IsDot · ShowZero.
/// </summary>
public class CountBadge : Border
{
    public static readonly BindableProperty CountProperty = BindableProperty.Create(
        nameof(Count), typeof(int), typeof(CountBadge), 0,
        propertyChanged: (b, _, _) => ((CountBadge)b).Update());

    public static readonly BindableProperty MaxProperty = BindableProperty.Create(
        nameof(Max), typeof(int), typeof(CountBadge), 99,
        propertyChanged: (b, _, _) => ((CountBadge)b).Update());

    public static readonly BindableProperty IsDotProperty = BindableProperty.Create(
        nameof(IsDot), typeof(bool), typeof(CountBadge), false,
        propertyChanged: (b, _, _) => ((CountBadge)b).Update());

    public static readonly BindableProperty ShowZeroProperty = BindableProperty.Create(
        nameof(ShowZero), typeof(bool), typeof(CountBadge), false,
        propertyChanged: (b, _, _) => ((CountBadge)b).Update());

    public static readonly BindableProperty ToneProperty = BindableProperty.Create(
        nameof(Tone), typeof(Tone), typeof(CountBadge), Tone.Danger,
        propertyChanged: (b, _, _) => ((CountBadge)b).ApplyColors());

    public static readonly BindableProperty AccentColorProperty = BindableProperty.Create(
        nameof(AccentColor), typeof(Color), typeof(CountBadge), null,
        propertyChanged: (b, _, _) => ((CountBadge)b).ApplyColors());

    public static readonly BindableProperty SizeProperty = BindableProperty.Create(
        nameof(Size), typeof(ControlSize), typeof(CountBadge), ControlSize.Md,
        propertyChanged: (b, _, _) => ((CountBadge)b).Update());

    private readonly Label _label = new() { HorizontalTextAlignment = TextAlignment.Center, VerticalTextAlignment = TextAlignment.Center };

    public CountBadge()
    {
        StrokeThickness = 0;
        HorizontalOptions = LayoutOptions.Start;
        VerticalOptions = LayoutOptions.Start;
        _label.SetDynamicResource(Label.FontFamilyProperty, "FontSemibold");
        Content = _label;
        ApplyColors();
        Update();
    }

    public int Count { get => (int)GetValue(CountProperty); set => SetValue(CountProperty, value); }
    public int Max { get => (int)GetValue(MaxProperty); set => SetValue(MaxProperty, value); }
    public bool IsDot { get => (bool)GetValue(IsDotProperty); set => SetValue(IsDotProperty, value); }
    public bool ShowZero { get => (bool)GetValue(ShowZeroProperty); set => SetValue(ShowZeroProperty, value); }
    public Tone Tone { get => (Tone)GetValue(ToneProperty); set => SetValue(ToneProperty, value); }
    public Color? AccentColor { get => (Color?)GetValue(AccentColorProperty); set => SetValue(AccentColorProperty, value); }
    public ControlSize Size { get => (ControlSize)GetValue(SizeProperty); set => SetValue(SizeProperty, value); }

    private void Update()
    {
        var height = IsDot ? Size.Pick(8d, 10d, 12d) : Size.Pick(16d, 20d, 24d);
        HeightRequest = height;
        MinimumWidthRequest = height;
        WidthRequest = IsDot ? height : -1;
        StrokeShape = new RoundRectangle { CornerRadius = height / 2 };
        Padding = IsDot ? 0 : new Thickness(Size.Pick(4d, 6d, 7d), 0);

        _label.IsVisible = !IsDot;
        _label.FontSize = Size.Pick(10d, 11d, 13d);
        _label.Text = Count > Max ? $"{Max}+" : Count.ToString();
        IsVisible = IsDot || Count > 0 || ShowZero;
        SemanticProperties.SetDescription(this, IsDot ? "Status" : $"{Count} new");
    }

    private void ApplyColors()
    {
        var keys = Tone.Keys();
        this.SetColor(BackgroundColorProperty, AccentColor, keys.Solid);
        _label.SetColor(Label.TextColorProperty, AccentColor is null ? null : Buttons.AppButton.ReadableOn(AccentColor), keys.OnSolid);
    }
}
