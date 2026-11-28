using System.Windows.Input;

namespace AppTemplate.Components.Molecules.Feedback;

/// <summary>
/// <code>
/// &lt;ui:EmptyState Title="No orders yet" Message="Orders you receive show up here."
///                ActionText="Create order" ActionCommand="{Binding CreateCommand}" /&gt;
/// &lt;ui:EmptyState Title="Nothing found" AnimationFile="Lottie/empty.json" /&gt;
/// </code>
/// </summary>
public partial class EmptyState : ContentView
{
    public static readonly BindableProperty TitleProperty = BindableProperty.Create(
        nameof(Title), typeof(string), typeof(EmptyState), "Nothing here yet",
        propertyChanged: (b, _, n) => ((EmptyState)b).TitleLabel.Text = (string)n);

    public static readonly BindableProperty MessageProperty = BindableProperty.Create(
        nameof(Message), typeof(string), typeof(EmptyState), null,
        propertyChanged: (b, _, n) =>
        {
            var self = (EmptyState)b;
            self.MessageLabel.Text = (string?)n;
            self.MessageLabel.IsVisible = !string.IsNullOrEmpty((string?)n);
        });

    public static readonly BindableProperty IconProperty = BindableProperty.Create(
        nameof(Icon), typeof(string), typeof(EmptyState), null,
        propertyChanged: (b, _, n) => ((EmptyState)b).IconView.Glyph = (string?)n ?? string.Empty);

    /// <summary>Optional Lottie file (relative to Resources/Raw). Replaces the icon when set.</summary>
    public static readonly BindableProperty AnimationFileProperty = BindableProperty.Create(
        nameof(AnimationFile), typeof(string), typeof(EmptyState), null,
        propertyChanged: (b, _, n) =>
        {
            var self = (EmptyState)b;
            var has = !string.IsNullOrEmpty((string?)n);
            self.Animation.File = (string?)n;
            self.Animation.IsVisible = has;
            self.IconTile.IsVisible = !has;
        });

    public static readonly BindableProperty ActionTextProperty = BindableProperty.Create(
        nameof(ActionText), typeof(string), typeof(EmptyState), null,
        propertyChanged: (b, _, n) =>
        {
            var self = (EmptyState)b;
            self.ActionButton.Text = (string?)n ?? string.Empty;
            self.ActionButton.IsVisible = !string.IsNullOrEmpty((string?)n);
        });

    public static readonly BindableProperty ActionCommandProperty = BindableProperty.Create(
        nameof(ActionCommand), typeof(ICommand), typeof(EmptyState), null,
        propertyChanged: (b, _, n) => ((EmptyState)b).ActionButton.Command = (ICommand?)n);

    public EmptyState()
    {
        InitializeComponent();
        TitleLabel.Text = Title;
    }

    public string Title { get => (string)GetValue(TitleProperty); set => SetValue(TitleProperty, value); }
    public string? Message { get => (string?)GetValue(MessageProperty); set => SetValue(MessageProperty, value); }
    public string? Icon { get => (string?)GetValue(IconProperty); set => SetValue(IconProperty, value); }
    public string? AnimationFile { get => (string?)GetValue(AnimationFileProperty); set => SetValue(AnimationFileProperty, value); }
    public string? ActionText { get => (string?)GetValue(ActionTextProperty); set => SetValue(ActionTextProperty, value); }
    public ICommand? ActionCommand { get => (ICommand?)GetValue(ActionCommandProperty); set => SetValue(ActionCommandProperty, value); }
}
