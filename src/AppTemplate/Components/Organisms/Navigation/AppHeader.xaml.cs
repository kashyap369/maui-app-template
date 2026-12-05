using AppTemplate.Components.Atoms.Iconography;
using System.Windows.Input;

namespace AppTemplate.Components.Organisms.Navigation;

/// <summary>
/// <code>&lt;ui:AppHeader Title="Orders" ShowBack="True" (BackIcon / BackDescription / BackCommand change the leading button) TrailingIcon="{x:Static ui:Icons.Plus}" TrailingCommand="{Binding AddCommand}" /&gt;</code>
/// Usually you do not place this yourself: <c>ScreenLayout</c> renders it from its Title.
/// </summary>
public partial class AppHeader : ContentView
{
    public static readonly BindableProperty TitleProperty = BindableProperty.Create(
        nameof(Title), typeof(string), typeof(AppHeader), string.Empty,
        propertyChanged: (b, _, n) => ((AppHeader)b).TitleLabel.Text = (string)n);

    public static readonly BindableProperty SubtitleProperty = BindableProperty.Create(
        nameof(Subtitle), typeof(string), typeof(AppHeader), null,
        propertyChanged: (b, _, n) =>
        {
            var self = (AppHeader)b;
            self.SubtitleLabel.Text = (string?)n;
            self.SubtitleLabel.IsVisible = !string.IsNullOrEmpty((string?)n);
        });

    /// <summary>Large title for root tabs; compact (Title2) for pushed pages.</summary>
    public static readonly BindableProperty IsLargeTitleProperty = BindableProperty.Create(
        nameof(IsLargeTitle), typeof(bool), typeof(AppHeader), true,
        propertyChanged: (b, _, n) => ((AppHeader)b).TitleLabel.SetDynamicResource(StyleProperty, (bool)n ? "TextTitle1" : "TextTitle3"));

    public static readonly BindableProperty ShowBackProperty = BindableProperty.Create(
        nameof(ShowBack), typeof(bool), typeof(AppHeader), false,
        propertyChanged: (b, _, n) => ((AppHeader)b).BackButton.IsVisible = (bool)n);

    /// <summary>The leading button's icon: a back chevron by default; layouts set a menu icon to open a drawer.</summary>
    public static readonly BindableProperty BackIconProperty = BindableProperty.Create(
        nameof(BackIcon), typeof(string), typeof(AppHeader), Icons.ChevronLeft,
        propertyChanged: (b, _, n) => ((AppHeader)b).BackButton.Icon = (string)n);

    public static readonly BindableProperty BackDescriptionProperty = BindableProperty.Create(
        nameof(BackDescription), typeof(string), typeof(AppHeader), "Go back",
        propertyChanged: (b, _, n) => ((AppHeader)b).BackButton.Description = (string)n);

    /// <summary>Defaults to Shell "go back" when not set.</summary>
    public static readonly BindableProperty BackCommandProperty = BindableProperty.Create(
        nameof(BackCommand), typeof(ICommand), typeof(AppHeader));

    public static readonly BindableProperty TrailingIconProperty = BindableProperty.Create(
        nameof(TrailingIcon), typeof(string), typeof(AppHeader), null,
        propertyChanged: (b, _, n) =>
        {
            var self = (AppHeader)b;
            self.TrailingButton.Icon = (string?)n ?? string.Empty;
            self.TrailingButton.IsVisible = !string.IsNullOrEmpty((string?)n);
        });

    public static readonly BindableProperty TrailingDescriptionProperty = BindableProperty.Create(
        nameof(TrailingDescription), typeof(string), typeof(AppHeader), null,
        propertyChanged: (b, _, n) => ((AppHeader)b).TrailingButton.Description = (string?)n);

    public static readonly BindableProperty TrailingCommandProperty = BindableProperty.Create(
        nameof(TrailingCommand), typeof(ICommand), typeof(AppHeader), null,
        propertyChanged: (b, _, n) => ((AppHeader)b).TrailingButton.Command = (ICommand?)n);

    public AppHeader()
    {
        InitializeComponent();
        BackButton.Clicked += async (_, _) =>
        {
            if (BackCommand is not null)
            {
                if (BackCommand.CanExecute(null)) BackCommand.Execute(null);
            }
            else if (Shell.Current is not null)
            {
                await Shell.Current.GoToAsync("..");
            }
        };
    }

    public string Title { get => (string)GetValue(TitleProperty); set => SetValue(TitleProperty, value); }
    public string? Subtitle { get => (string?)GetValue(SubtitleProperty); set => SetValue(SubtitleProperty, value); }
    public bool IsLargeTitle { get => (bool)GetValue(IsLargeTitleProperty); set => SetValue(IsLargeTitleProperty, value); }
    public bool ShowBack { get => (bool)GetValue(ShowBackProperty); set => SetValue(ShowBackProperty, value); }
    public string BackIcon { get => (string)GetValue(BackIconProperty); set => SetValue(BackIconProperty, value); }
    public string BackDescription { get => (string)GetValue(BackDescriptionProperty); set => SetValue(BackDescriptionProperty, value); }
    public ICommand? BackCommand { get => (ICommand?)GetValue(BackCommandProperty); set => SetValue(BackCommandProperty, value); }
    public string? TrailingIcon { get => (string?)GetValue(TrailingIconProperty); set => SetValue(TrailingIconProperty, value); }
    public string? TrailingDescription { get => (string?)GetValue(TrailingDescriptionProperty); set => SetValue(TrailingDescriptionProperty, value); }
    public ICommand? TrailingCommand { get => (ICommand?)GetValue(TrailingCommandProperty); set => SetValue(TrailingCommandProperty, value); }
}
