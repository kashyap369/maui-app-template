using AppTemplate.Components.Atoms.Buttons;
using AppTemplate.Components.Atoms.Iconography;
using Microsoft.Maui.Controls.Shapes;

namespace AppTemplate.Components.Molecules.Messaging;

/// <summary>Delivery state of an outgoing message (shown as a small glyph next to the time).</summary>
public enum MessageStatus { None, Sending, Sent, Delivered, Read }

/// <summary>
/// MOLECULE - one chat message: text in a bubble + time (+ delivery status for your own messages, author name in
/// group chats). Outgoing bubbles sit at the end side in the brand color; incoming at the start side, muted.
/// The "tail" corner follows the side, also in right-to-left layouts.
/// <code>
/// &lt;ui:ChatBubble Text="Hi! Is the order on its way?" Time="09:41" /&gt;
/// &lt;ui:ChatBubble IsOutgoing="True" Text="Yes, arriving today." Time="09:42" Status="Read" /&gt;
/// &lt;ui:ChatBubble Author="Priya" Text="Group message" AccentColor="#0EA5E9" /&gt;
/// </code>
/// Customization: AccentColor (bubble fill) · ContentColor (text) · CornerRadius · MaxWidthRatio (0.78).
/// </summary>
public class ChatBubble : ContentView
{
    public static readonly BindableProperty TextProperty = BindableProperty.Create(
        nameof(Text), typeof(string), typeof(ChatBubble), null,
        propertyChanged: (b, _, _) => ((ChatBubble)b).UpdateText());

    public static readonly BindableProperty TimeProperty = BindableProperty.Create(
        nameof(Time), typeof(string), typeof(ChatBubble), null,
        propertyChanged: (b, _, _) => ((ChatBubble)b).UpdateText());

    /// <summary>Sender name above the text (group chats). Shown on incoming bubbles only.</summary>
    public static readonly BindableProperty AuthorProperty = BindableProperty.Create(
        nameof(Author), typeof(string), typeof(ChatBubble), null,
        propertyChanged: (b, _, _) => ((ChatBubble)b).UpdateText());

    public static readonly BindableProperty IsOutgoingProperty = BindableProperty.Create(
        nameof(IsOutgoing), typeof(bool), typeof(ChatBubble), false,
        propertyChanged: (b, _, _) => { ((ChatBubble)b).Apply(); ((ChatBubble)b).UpdateText(); });

    public static readonly BindableProperty StatusProperty = BindableProperty.Create(
        nameof(Status), typeof(MessageStatus), typeof(ChatBubble), MessageStatus.None,
        propertyChanged: (b, _, _) => { ((ChatBubble)b).Apply(); ((ChatBubble)b).UpdateText(); });

    public static readonly BindableProperty AccentColorProperty = BindableProperty.Create(
        nameof(AccentColor), typeof(Color), typeof(ChatBubble), null,
        propertyChanged: (b, _, _) => ((ChatBubble)b).Apply());

    public static readonly BindableProperty ContentColorProperty = BindableProperty.Create(
        nameof(ContentColor), typeof(Color), typeof(ChatBubble), null,
        propertyChanged: (b, _, _) => ((ChatBubble)b).Apply());

    public static readonly BindableProperty CornerRadiusProperty = BindableProperty.Create(
        nameof(CornerRadius), typeof(double), typeof(ChatBubble), 18d,
        propertyChanged: (b, _, _) => ((ChatBubble)b).ApplyShape());

    /// <summary>Bubble width limit as a share of the available width.</summary>
    public static readonly BindableProperty MaxWidthRatioProperty = BindableProperty.Create(
        nameof(MaxWidthRatio), typeof(double), typeof(ChatBubble), 0.78,
        propertyChanged: (b, _, _) => ((ChatBubble)b).ApplyMaxWidth());

    private readonly Border _bubble = new() { StrokeThickness = 0, Padding = new Thickness(12, 8) };
    private readonly Label _author = new() { IsVisible = false, FontSize = 12 };
    private readonly Label _text = new();
    private readonly Label _time = new() { FontSize = 11, VerticalOptions = LayoutOptions.Center };
    private readonly AppIcon _status = new() { IconSize = 14, IsVisible = false, VerticalOptions = LayoutOptions.Center };
    private readonly HorizontalStackLayout _meta;

    public ChatBubble()
    {
        _author.SetDynamicResource(Label.FontFamilyProperty, "FontSemibold");
        _text.SetDynamicResource(StyleProperty, "TextBody");
        _time.SetDynamicResource(Label.FontFamilyProperty, "FontRegular");
        _meta = new HorizontalStackLayout { Spacing = 4, HorizontalOptions = LayoutOptions.End, Children = { _time, _status } };
        _bubble.Content = new VerticalStackLayout { Spacing = 2, Children = { _author, _text, _meta } };
        Content = _bubble;
        Padding = new Thickness(0, 2);
        SizeChanged += (_, _) => ApplyMaxWidth();
        Loaded += (_, _) => ApplyShape();   // effective flow direction is known once attached
        Apply();
    }

    public string? Text { get => (string?)GetValue(TextProperty); set => SetValue(TextProperty, value); }
    public string? Time { get => (string?)GetValue(TimeProperty); set => SetValue(TimeProperty, value); }
    public string? Author { get => (string?)GetValue(AuthorProperty); set => SetValue(AuthorProperty, value); }
    public bool IsOutgoing { get => (bool)GetValue(IsOutgoingProperty); set => SetValue(IsOutgoingProperty, value); }
    public MessageStatus Status { get => (MessageStatus)GetValue(StatusProperty); set => SetValue(StatusProperty, value); }
    public Color? AccentColor { get => (Color?)GetValue(AccentColorProperty); set => SetValue(AccentColorProperty, value); }
    public Color? ContentColor { get => (Color?)GetValue(ContentColorProperty); set => SetValue(ContentColorProperty, value); }
    public double CornerRadius { get => (double)GetValue(CornerRadiusProperty); set => SetValue(CornerRadiusProperty, value); }
    public double MaxWidthRatio { get => (double)GetValue(MaxWidthRatioProperty); set => SetValue(MaxWidthRatioProperty, value); }

    private void ApplyMaxWidth()
    {
        if (Width > 0) _bubble.MaximumWidthRequest = Width * Math.Clamp(MaxWidthRatio, 0.3, 1);
    }

    private void ApplyShape()
    {
        var r = CornerRadius;
        var tail = Math.Min(4, r);
        var rtl = ((IVisualElementController)this).EffectiveFlowDirection.HasFlag(EffectiveFlowDirection.RightToLeft);
        // The tail is the bottom corner on the bubble's own side: end for outgoing, start for incoming.
        var tailOnRight = IsOutgoing != rtl;
        _bubble.StrokeShape = new RoundRectangle
        {
            CornerRadius = tailOnRight ? new CornerRadius(r, r, r, tail) : new CornerRadius(r, r, tail, r),
        };
    }

    private void Apply()
    {
        _bubble.HorizontalOptions = IsOutgoing ? LayoutOptions.End : LayoutOptions.Start;
        var fill = AccentColor;
        var content = ContentColor ?? (fill is null ? null : AppButton.ReadableOn(fill));
        _bubble.SetColor(BackgroundColorProperty, fill, IsOutgoing ? "Primary" : "SurfaceMuted");
        var textKey = IsOutgoing ? "OnPrimary" : "TextPrimary";
        _text.SetColor(Label.TextColorProperty, content, textKey);
        _time.SetColor(Label.TextColorProperty, content, IsOutgoing ? "OnPrimary" : "TextSecondary");
        _time.Opacity = IsOutgoing ? 0.8 : 1;
        _author.SetColor(Label.TextColorProperty, content, "Primary");
        _status.SetColor(Label.TextColorProperty, content, textKey);
        _status.Opacity = Status == MessageStatus.Read ? 1 : 0.8;
        _status.IsVisible = IsOutgoing && Status != MessageStatus.None;
        _status.Glyph = Status switch
        {
            MessageStatus.Sending => Icons.Clock,
            MessageStatus.Sent => Icons.Check,
            _ => Icons.CheckCheck,
        };
        ApplyShape();
    }

    private void UpdateText()
    {
        _text.Text = Text;
        _time.Text = Time;
        _time.IsVisible = !string.IsNullOrEmpty(Time);
        _author.Text = Author;
        _author.IsVisible = !IsOutgoing && !string.IsNullOrEmpty(Author);
        _meta.IsVisible = _time.IsVisible || _status.IsVisible;
        var who = IsOutgoing ? "You" : Author ?? "Message";
        var status = IsOutgoing && Status != MessageStatus.None ? Status.ToString().ToLowerInvariant() : null;
        SemanticProperties.SetDescription(this,
            string.Join(", ", new[] { who, Text, Time, status }.Where(s => !string.IsNullOrEmpty(s))));
    }
}
