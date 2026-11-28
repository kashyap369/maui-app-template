using System.Windows.Input;
using AppTemplate.Components.Atoms.Avatars;
using AppTemplate.Components.Atoms.Badges;
using AppTemplate.Components.Atoms.Buttons;

namespace AppTemplate.Components.Organisms.Sections;

/// <summary>One number in the profile header's stats row.</summary>
public sealed record ProfileStat(string Value, string Label);

/// <summary>
/// ORGANISM - profile / account header: avatar, name, subtitle, role badge, action button, stats row.
/// <code>
/// &lt;ui:ProfileHeader Name="{Binding User.DisplayName}" Subtitle="{Binding User.Email}" BadgeText="Pro"
///                   ActionText="Edit profile" ActionCommand="{Binding EditCommand}" Stats="{Binding Stats}" /&gt;
/// </code>
/// Customization: AvatarSize · AvatarColor · BadgeTone · ActionVariant · IsCentered.
/// </summary>
public class ProfileHeader : ContentView
{
    public static readonly BindableProperty NameProperty = BindableProperty.Create(
        nameof(Name), typeof(string), typeof(ProfileHeader), string.Empty,
        propertyChanged: (b, _, n) => { var s = (ProfileHeader)b; s._name.Text = (string)n; s._avatar.Name = (string)n; });

    public static readonly BindableProperty SubtitleProperty = BindableProperty.Create(
        nameof(Subtitle), typeof(string), typeof(ProfileHeader), null,
        propertyChanged: (b, _, n) => { var s = (ProfileHeader)b; s._subtitle.Text = (string?)n; s._subtitle.IsVisible = !string.IsNullOrEmpty((string?)n); });

    public static readonly BindableProperty AvatarSourceProperty = BindableProperty.Create(
        nameof(AvatarSource), typeof(ImageSource), typeof(ProfileHeader), null,
        propertyChanged: (b, _, n) => ((ProfileHeader)b)._avatar.Source = (ImageSource?)n);

    public static readonly BindableProperty AvatarSizeProperty = BindableProperty.Create(
        nameof(AvatarSize), typeof(double), typeof(ProfileHeader), 88d,
        propertyChanged: (b, _, n) => ((ProfileHeader)b)._avatar.AvatarSize = (double)n);

    public static readonly BindableProperty AvatarColorProperty = BindableProperty.Create(
        nameof(AvatarColor), typeof(Color), typeof(ProfileHeader), null,
        propertyChanged: (b, _, n) => ((ProfileHeader)b)._avatar.AccentColor = (Color?)n);

    public static readonly BindableProperty BadgeTextProperty = BindableProperty.Create(
        nameof(BadgeText), typeof(string), typeof(ProfileHeader), null,
        propertyChanged: (b, _, n) => { var s = (ProfileHeader)b; s._badge.Text = (string?)n ?? string.Empty; s._badge.IsVisible = !string.IsNullOrEmpty((string?)n); });

    public static readonly BindableProperty BadgeToneProperty = BindableProperty.Create(
        nameof(BadgeTone), typeof(Tone), typeof(ProfileHeader), Tone.Primary,
        propertyChanged: (b, _, n) => ((ProfileHeader)b)._badge.Tone = (Tone)n);

    public static readonly BindableProperty ActionTextProperty = BindableProperty.Create(
        nameof(ActionText), typeof(string), typeof(ProfileHeader), null,
        propertyChanged: (b, _, n) => { var s = (ProfileHeader)b; s._action.Text = (string?)n ?? string.Empty; s._action.IsVisible = !string.IsNullOrEmpty((string?)n); });

    public static readonly BindableProperty ActionCommandProperty = BindableProperty.Create(
        nameof(ActionCommand), typeof(ICommand), typeof(ProfileHeader), null,
        propertyChanged: (b, _, n) => ((ProfileHeader)b)._action.Command = (ICommand?)n);

    public static readonly BindableProperty ActionVariantProperty = BindableProperty.Create(
        nameof(ActionVariant), typeof(ButtonVariant), typeof(ProfileHeader), ButtonVariant.Outline,
        propertyChanged: (b, _, n) => ((ProfileHeader)b)._action.Variant = (ButtonVariant)n);

    public static readonly BindableProperty StatsProperty = BindableProperty.Create(
        nameof(Stats), typeof(IEnumerable<ProfileStat>), typeof(ProfileHeader), null,
        propertyChanged: (b, _, _) => ((ProfileHeader)b).BuildStats());

    private readonly AppAvatar _avatar = new() { AvatarSize = 88, HorizontalOptions = LayoutOptions.Center };
    private readonly Label _name = new() { HorizontalTextAlignment = TextAlignment.Center };
    private readonly Label _subtitle = new() { HorizontalTextAlignment = TextAlignment.Center, IsVisible = false };
    private readonly AppBadge _badge = new() { Tone = Tone.Primary, IsVisible = false, HorizontalOptions = LayoutOptions.Center };
    private readonly AppButton _action = new() { Variant = ButtonVariant.Outline, Size = ControlSize.Sm, IsVisible = false, HorizontalOptions = LayoutOptions.Center };
    private readonly Grid _stats = new() { IsVisible = false, Margin = new Thickness(0, 12, 0, 0) };

    public ProfileHeader()
    {
        _name.SetDynamicResource(StyleProperty, "TextTitle2");
        _subtitle.SetDynamicResource(StyleProperty, "TextSecondary");
        Content = new VerticalStackLayout
        {
            Spacing = 6,
            Children = { _avatar, new BoxView { HeightRequest = 4, Color = Colors.Transparent }, _name, _subtitle, _badge, _action, _stats },
        };
    }

    public string Name { get => (string)GetValue(NameProperty); set => SetValue(NameProperty, value); }
    public string? Subtitle { get => (string?)GetValue(SubtitleProperty); set => SetValue(SubtitleProperty, value); }
    public ImageSource? AvatarSource { get => (ImageSource?)GetValue(AvatarSourceProperty); set => SetValue(AvatarSourceProperty, value); }
    public double AvatarSize { get => (double)GetValue(AvatarSizeProperty); set => SetValue(AvatarSizeProperty, value); }
    public Color? AvatarColor { get => (Color?)GetValue(AvatarColorProperty); set => SetValue(AvatarColorProperty, value); }
    public string? BadgeText { get => (string?)GetValue(BadgeTextProperty); set => SetValue(BadgeTextProperty, value); }
    public Tone BadgeTone { get => (Tone)GetValue(BadgeToneProperty); set => SetValue(BadgeToneProperty, value); }
    public string? ActionText { get => (string?)GetValue(ActionTextProperty); set => SetValue(ActionTextProperty, value); }
    public ICommand? ActionCommand { get => (ICommand?)GetValue(ActionCommandProperty); set => SetValue(ActionCommandProperty, value); }
    public ButtonVariant ActionVariant { get => (ButtonVariant)GetValue(ActionVariantProperty); set => SetValue(ActionVariantProperty, value); }
    public IEnumerable<ProfileStat>? Stats { get => (IEnumerable<ProfileStat>?)GetValue(StatsProperty); set => SetValue(StatsProperty, value); }

    private void BuildStats()
    {
        _stats.Children.Clear();
        _stats.ColumnDefinitions.Clear();
        var stats = Stats?.ToList() ?? [];
        _stats.IsVisible = stats.Count > 0;
        for (var i = 0; i < stats.Count; i++)
        {
            var value = new Label { Text = stats[i].Value, HorizontalTextAlignment = TextAlignment.Center };
            value.SetDynamicResource(StyleProperty, "TextTitle3");
            var label = new Label { Text = stats[i].Label, HorizontalTextAlignment = TextAlignment.Center };
            label.SetDynamicResource(StyleProperty, "TextCaption");
            var cell = new VerticalStackLayout { Spacing = 2, Children = { value, label } };
            SemanticProperties.SetDescription(cell, $"{stats[i].Value} {stats[i].Label}");
            _stats.ColumnDefinitions.Add(new ColumnDefinition(GridLength.Star));
            _stats.Add(cell, i);
        }
    }
}
