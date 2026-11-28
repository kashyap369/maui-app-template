using System.Windows.Input;
using AppTemplate.Components.Atoms.Surfaces;
using AppTemplate.Components.Molecules.Lists;

namespace AppTemplate.Components.Organisms.DataDisplay;

/// <summary>
/// ORGANISM - titled group of rows in a card (settings groups, "Recent activity", order lines).
/// <code>
/// &lt;ui:ListSection Title="Account" FooterText="Changes sync to all your devices."&gt;
///     &lt;VerticalStackLayout&gt;
///         &lt;ui:ListItem Title="Profile" ShowChevron="True" /&gt;  &lt;ui:AppDivider /&gt;
///         &lt;ui:SwitchRow Title="Notifications" /&gt;
///     &lt;/VerticalStackLayout&gt;
/// &lt;/ui:ListSection&gt;
/// </code>
/// Customization: IsCompactHeader · ActionText/ActionCommand · CardColor · CornerRadius · ContentPadding.
/// </summary>
[ContentProperty(nameof(Body))]
public class ListSection : ContentView
{
    public static readonly BindableProperty TitleProperty = BindableProperty.Create(
        nameof(Title), typeof(string), typeof(ListSection), null,
        propertyChanged: (b, _, n) => { var s = (ListSection)b; s._header.Title = (string?)n ?? string.Empty; s._header.IsVisible = !string.IsNullOrEmpty((string?)n); });

    public static readonly BindableProperty ActionTextProperty = BindableProperty.Create(
        nameof(ActionText), typeof(string), typeof(ListSection), null,
        propertyChanged: (b, _, n) => ((ListSection)b)._header.ActionText = (string?)n);

    public static readonly BindableProperty ActionCommandProperty = BindableProperty.Create(
        nameof(ActionCommand), typeof(ICommand), typeof(ListSection), null,
        propertyChanged: (b, _, n) => ((ListSection)b)._header.ActionCommand = (ICommand?)n);

    public static readonly BindableProperty IsCompactHeaderProperty = BindableProperty.Create(
        nameof(IsCompactHeader), typeof(bool), typeof(ListSection), true,
        propertyChanged: (b, _, n) => ((ListSection)b)._header.IsCompact = (bool)n);

    public static readonly BindableProperty BodyProperty = BindableProperty.Create(
        nameof(Body), typeof(View), typeof(ListSection), null,
        propertyChanged: (b, _, n) => ((ListSection)b)._card.Content = (View?)n);

    public static readonly BindableProperty FooterTextProperty = BindableProperty.Create(
        nameof(FooterText), typeof(string), typeof(ListSection), null,
        propertyChanged: (b, _, n) => { var s = (ListSection)b; s._footer.Text = (string?)n; s._footer.IsVisible = !string.IsNullOrEmpty((string?)n); });

    public static readonly BindableProperty CardColorProperty = BindableProperty.Create(
        nameof(CardColor), typeof(Color), typeof(ListSection), null,
        propertyChanged: (b, _, n) => ((ListSection)b)._card.CardColor = (Color?)n);

    public static readonly BindableProperty CornerRadiusProperty = BindableProperty.Create(
        nameof(CornerRadius), typeof(double), typeof(ListSection), -1d,
        propertyChanged: (b, _, n) => ((ListSection)b)._card.CornerRadius = (double)n);

    public static readonly BindableProperty ContentPaddingProperty = BindableProperty.Create(
        nameof(ContentPadding), typeof(Thickness), typeof(ListSection), new Thickness(16, 4),
        propertyChanged: (b, _, n) => ((ListSection)b)._card.Padding = (Thickness)n);

    private readonly SectionHeader _header = new() { IsCompact = true, IsVisible = false };
    private readonly Card _card = new() { Padding = new Thickness(16, 4) };
    private readonly Label _footer = new() { IsVisible = false, Margin = new Thickness(4, 0) };

    public ListSection()
    {
        _footer.SetDynamicResource(StyleProperty, "TextCaption");
        Content = new VerticalStackLayout { Spacing = 8, Children = { _header, _card, _footer } };
    }

    public string? Title { get => (string?)GetValue(TitleProperty); set => SetValue(TitleProperty, value); }
    public string? ActionText { get => (string?)GetValue(ActionTextProperty); set => SetValue(ActionTextProperty, value); }
    public ICommand? ActionCommand { get => (ICommand?)GetValue(ActionCommandProperty); set => SetValue(ActionCommandProperty, value); }
    public bool IsCompactHeader { get => (bool)GetValue(IsCompactHeaderProperty); set => SetValue(IsCompactHeaderProperty, value); }
    public View? Body { get => (View?)GetValue(BodyProperty); set => SetValue(BodyProperty, value); }
    public string? FooterText { get => (string?)GetValue(FooterTextProperty); set => SetValue(FooterTextProperty, value); }
    public Color? CardColor { get => (Color?)GetValue(CardColorProperty); set => SetValue(CardColorProperty, value); }
    public double CornerRadius { get => (double)GetValue(CornerRadiusProperty); set => SetValue(CornerRadiusProperty, value); }
    public Thickness ContentPadding { get => (Thickness)GetValue(ContentPaddingProperty); set => SetValue(ContentPaddingProperty, value); }
}
