using AppTemplate.Components.Organisms.Overlays;
using AppTemplate.Animations;
using AppTemplate.Components;
using AppTemplate.Components.Atoms.Iconography;
using Microsoft.Maui.Controls.Shapes;

namespace AppTemplate.Layouts;

/// <summary>
/// LAYOUT - centered, width-limited column for sign-in / sign-up / forgot-password / onboarding.
/// Scrolls so the keyboard never hides the submit button; constrained width keeps it readable on tablets/desktop.
/// <code>
/// &lt;ui:AuthLayout Title="Welcome back" Subtitle="Sign in to continue"&gt;
///     &lt;ui:LoginForm ... /&gt;
/// &lt;/ui:AuthLayout&gt;
/// </code>
/// </summary>
[ContentProperty(nameof(Body))]
public class AuthLayout : ContentView, IOverlayHost
{
    public static readonly BindableProperty TitleProperty = BindableProperty.Create(
        nameof(Title), typeof(string), typeof(AuthLayout), string.Empty,
        propertyChanged: (b, _, n) => ((AuthLayout)b)._title.Text = (string)n);

    public static readonly BindableProperty SubtitleProperty = BindableProperty.Create(
        nameof(Subtitle), typeof(string), typeof(AuthLayout), null,
        propertyChanged: (b, _, n) =>
        {
            var self = (AuthLayout)b;
            self._subtitle.Text = (string?)n;
            self._subtitle.IsVisible = !string.IsNullOrEmpty((string?)n);
        });

    public static readonly BindableProperty LogoIconProperty = BindableProperty.Create(
        nameof(LogoIcon), typeof(string), typeof(AuthLayout), Icons.Sparkles,
        propertyChanged: (b, _, n) => ((AuthLayout)b)._logoIcon.Glyph = (string)n);

    public static readonly BindableProperty BodyProperty = BindableProperty.Create(
        nameof(Body), typeof(View), typeof(AuthLayout), null,
        propertyChanged: (b, _, n) => ((AuthLayout)b)._bodyHost.Content = (View?)n);

    public static readonly BindableProperty FooterProperty = BindableProperty.Create(
        nameof(Footer), typeof(View), typeof(AuthLayout), null,
        propertyChanged: (b, _, n) =>
        {
            var self = (AuthLayout)b;
            self._footerHost.Content = (View?)n;
            self._footerHost.IsVisible = n is not null;
        });

    private readonly Grid _root = new();
    private readonly OverlayLayer _overlays;
    private readonly Label _title = new() { HorizontalTextAlignment = TextAlignment.Center };
    private readonly Label _subtitle = new() { HorizontalTextAlignment = TextAlignment.Center, IsVisible = false };
    private readonly AppIcon _logoIcon = new() { IconSize = 28 };
    private readonly ContentView _bodyHost = new() { Margin = new Thickness(0, 24, 0, 0) };
    private readonly ContentView _footerHost = new() { IsVisible = false, Margin = new Thickness(0, 24, 0, 0) };
    private readonly VerticalStackLayout _column;

    public AuthLayout()
    {
        _title.SetDynamicResource(StyleProperty, "TextTitle1");
        _subtitle.SetDynamicResource(StyleProperty, "TextSecondary");
        _logoIcon.Glyph = LogoIcon;
        _logoIcon.SetDynamicResource(Label.TextColorProperty, "OnPrimary");

        var logo = new Border
        {
            WidthRequest = 64,
            HeightRequest = 64,
            StrokeThickness = 0,
            HorizontalOptions = LayoutOptions.Center,
            Margin = new Thickness(0, 0, 0, 16),
            StrokeShape = new RoundRectangle { CornerRadius = 20 },
            Content = _logoIcon,
        };
        logo.SetDynamicResource(BackgroundColorProperty, "Primary");

        _column = new VerticalStackLayout
        {
            Spacing = 6,
            Padding = new Thickness(24, 48, 24, 32),
            MaximumWidthRequest = Tokens.Double("FormMaxWidth", 420),
            VerticalOptions = LayoutOptions.Center,
            Children = { logo, _title, _subtitle, _bodyHost, _footerHost },
        };

        _root.Add(new ScrollView { Content = _column });
        _overlays = new OverlayLayer(_root, toasts => _root.Add(toasts));
        Content = _root;
        // .NET 10 draws edge-to-edge on Android 15+, where the window no longer shrinks for the keyboard.
        // Obeying ALL safe-area regions pads the layout above the keyboard (and out of the bars/notch),
        // so the ScrollView can reach the submit button while typing.
        SafeAreaEdges = SafeAreaEdges.All;
        // ...but only if the window RESIZES for the keyboard (with the default "pan" Android never reports the
        // keyboard inset). Resize is scoped to auth screens: app-wide it would lift the Shell tab bar above the
        // keyboard on every tab page (memory.md G14).
        Loaded += async (_, _) =>
        {
            SetResizeForKeyboard(true);
            await _column.FadeInUpAsync(Motion.Slow, 24);
        };
        Unloaded += (_, _) => SetResizeForKeyboard(false);
    }

    private static void SetResizeForKeyboard(bool resize) =>
        Microsoft.Maui.Controls.PlatformConfiguration.AndroidSpecific.Application.SetWindowSoftInputModeAdjust(
            Application.Current!,
            resize ? Microsoft.Maui.Controls.PlatformConfiguration.AndroidSpecific.WindowSoftInputModeAdjust.Resize
                   : Microsoft.Maui.Controls.PlatformConfiguration.AndroidSpecific.WindowSoftInputModeAdjust.Pan);

    public string Title { get => (string)GetValue(TitleProperty); set => SetValue(TitleProperty, value); }
    public string? Subtitle { get => (string?)GetValue(SubtitleProperty); set => SetValue(SubtitleProperty, value); }
    public string LogoIcon { get => (string)GetValue(LogoIconProperty); set => SetValue(LogoIconProperty, value); }
    public View? Body { get => (View?)GetValue(BodyProperty); set => SetValue(BodyProperty, value); }
    public View? Footer { get => (View?)GetValue(FooterProperty); set => SetValue(FooterProperty, value); }

    /// <inheritdoc />
    public ToastHost Toasts => _overlays.Toasts;

    /// <inheritdoc />
    public void AddOverlay(View overlay) => _overlays.Add(overlay);

    /// <inheritdoc />
    public void RemoveOverlay(View overlay) => _overlays.Remove(overlay);
}
