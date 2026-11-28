using System.Windows.Input;

namespace AppTemplate.Components.Molecules.Lists;

/// <summary>
/// Customization: IconTone · IconColor · TitleColor · AvatarName/AvatarSource.
/// <code>
/// &lt;ui:ListItem Title="Notifications" Subtitle="Push and email" Icon="{x:Static ui:Icons.Bell}"
///              ShowChevron="True" Command="{Binding OpenNotificationsCommand}" /&gt;
/// &lt;ui:ListItem Title="Alex Morgan" Subtitle="Admin" AvatarName="Alex Morgan" TrailingText="2m" /&gt;
/// </code>
/// </summary>
public partial class ListItem : ContentView
{
    public static readonly BindableProperty TitleProperty = BindableProperty.Create(
        nameof(Title), typeof(string), typeof(ListItem), string.Empty,
        propertyChanged: (b, _, n) => ((ListItem)b).UpdateText());

    public static readonly BindableProperty SubtitleProperty = BindableProperty.Create(
        nameof(Subtitle), typeof(string), typeof(ListItem), null,
        propertyChanged: (b, _, n) => ((ListItem)b).UpdateText());

    public static readonly BindableProperty IconProperty = BindableProperty.Create(
        nameof(Icon), typeof(string), typeof(ListItem), null,
        propertyChanged: (b, _, _) => ((ListItem)b).UpdateLeading());

    /// <summary>Color family of the icon tile (Neutral by default).</summary>
    public static readonly BindableProperty IconToneProperty = BindableProperty.Create(
        nameof(IconTone), typeof(Tone), typeof(ListItem), Tone.Neutral,
        propertyChanged: (b, _, n) => ((ListItem)b).IconTile.Tone = (Tone)n);

    public static readonly BindableProperty IconColorProperty = BindableProperty.Create(
        nameof(IconColor), typeof(Color), typeof(ListItem), null,
        propertyChanged: (b, _, n) => ((ListItem)b).IconTile.AccentColor = (Color?)n);

    public static readonly BindableProperty TitleColorProperty = BindableProperty.Create(
        nameof(TitleColor), typeof(Color), typeof(ListItem), null,
        propertyChanged: (b, _, n) => ((ListItem)b).TitleLabel.SetColor(Label.TextColorProperty, (Color?)n, "TextPrimary"));

    public static readonly BindableProperty AvatarNameProperty = BindableProperty.Create(
        nameof(AvatarName), typeof(string), typeof(ListItem), null,
        propertyChanged: (b, _, _) => ((ListItem)b).UpdateLeading());

    public static readonly BindableProperty AvatarSourceProperty = BindableProperty.Create(
        nameof(AvatarSource), typeof(ImageSource), typeof(ListItem), null,
        propertyChanged: (b, _, _) => ((ListItem)b).UpdateLeading());

    public static readonly BindableProperty TrailingTextProperty = BindableProperty.Create(
        nameof(TrailingText), typeof(string), typeof(ListItem), null,
        propertyChanged: (b, _, n) =>
        {
            var self = (ListItem)b;
            self.TrailingLabel.Text = (string?)n;
            self.TrailingLabel.IsVisible = !string.IsNullOrEmpty((string?)n);
        });

    public static readonly BindableProperty ShowChevronProperty = BindableProperty.Create(
        nameof(ShowChevron), typeof(bool), typeof(ListItem), false,
        propertyChanged: (b, _, n) => ((ListItem)b).Chevron.IsVisible = (bool)n);

    public static readonly BindableProperty CommandProperty = BindableProperty.Create(
        nameof(Command), typeof(ICommand), typeof(ListItem));

    public static readonly BindableProperty CommandParameterProperty = BindableProperty.Create(
        nameof(CommandParameter), typeof(object), typeof(ListItem));

    public ListItem()
    {
        InitializeComponent();
        var tap = new TapGestureRecognizer();
        tap.Tapped += async (_, _) =>
        {
            if (Command is null) return;
            await Root.FadeToAsync(0.6, 60);
            await Root.FadeToAsync(1, 120);
            if (Command.CanExecute(CommandParameter)) Command.Execute(CommandParameter);
        };
        Root.GestureRecognizers.Add(tap);
    }

    public string Title { get => (string)GetValue(TitleProperty); set => SetValue(TitleProperty, value); }
    public string? Subtitle { get => (string?)GetValue(SubtitleProperty); set => SetValue(SubtitleProperty, value); }
    public string? Icon { get => (string?)GetValue(IconProperty); set => SetValue(IconProperty, value); }
    public Tone IconTone { get => (Tone)GetValue(IconToneProperty); set => SetValue(IconToneProperty, value); }
    public Color? IconColor { get => (Color?)GetValue(IconColorProperty); set => SetValue(IconColorProperty, value); }

    /// <summary>E.g. Danger red for "Delete account" rows.</summary>
    public Color? TitleColor { get => (Color?)GetValue(TitleColorProperty); set => SetValue(TitleColorProperty, value); }
    public string? AvatarName { get => (string?)GetValue(AvatarNameProperty); set => SetValue(AvatarNameProperty, value); }
    public ImageSource? AvatarSource { get => (ImageSource?)GetValue(AvatarSourceProperty); set => SetValue(AvatarSourceProperty, value); }
    public string? TrailingText { get => (string?)GetValue(TrailingTextProperty); set => SetValue(TrailingTextProperty, value); }
    public bool ShowChevron { get => (bool)GetValue(ShowChevronProperty); set => SetValue(ShowChevronProperty, value); }
    public ICommand? Command { get => (ICommand?)GetValue(CommandProperty); set => SetValue(CommandProperty, value); }
    public object? CommandParameter { get => GetValue(CommandParameterProperty); set => SetValue(CommandParameterProperty, value); }

    private void UpdateText()
    {
        TitleLabel.Text = Title;
        SubtitleLabel.Text = Subtitle;
        SubtitleLabel.IsVisible = !string.IsNullOrEmpty(Subtitle);
        SemanticProperties.SetDescription(Root, string.IsNullOrEmpty(Subtitle) ? Title : $"{Title}, {Subtitle}");
    }

    private void UpdateLeading()
    {
        var useAvatar = !string.IsNullOrEmpty(AvatarName) || AvatarSource is not null;
        Avatar.IsVisible = useAvatar;
        Avatar.Name = AvatarName ?? string.Empty;
        Avatar.Source = AvatarSource;
        IconTile.IsVisible = !useAvatar && !string.IsNullOrEmpty(Icon);
        IconTile.Icon = Icon ?? string.Empty;
    }
}
