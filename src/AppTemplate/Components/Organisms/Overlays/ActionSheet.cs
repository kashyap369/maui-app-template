using System.Windows.Input;
using AppTemplate.Animations;
using AppTemplate.Components.Atoms.Buttons;
using AppTemplate.Components.Atoms.Iconography;

namespace AppTemplate.Components.Organisms.Overlays;

/// <summary>One choice in an <see cref="ActionSheet"/>.</summary>
public sealed record ActionSheetItem(string Text, string? Icon = null, bool IsDestructive = false);

/// <summary>
/// ORGANISM - a list of choices in a bottom sheet (Share / Edit / Delete…) with a Cancel button, in the kit look.
/// <see cref="Services.DialogService"/> uses it for <c>IDialogService.ActionSheetAsync</c> on ScreenLayout /
/// AuthLayout pages. In XAML:
/// <code>
/// &lt;ui:ActionSheet IsOpen="{Binding ShowActions}" Title="Order #1042" Items="{Binding OrderActions}"
///                 ItemSelectedCommand="{Binding RunActionCommand}" /&gt;   // command parameter = item Text
/// </code>
/// Customization: CancelText (empty = none) · AccentColor (icons) + all BottomSheet props. Destructive items use Danger.
/// </summary>
public class ActionSheet : BottomSheet
{
    public static readonly BindableProperty ItemsProperty = BindableProperty.Create(
        nameof(Items), typeof(IEnumerable<ActionSheetItem>), typeof(ActionSheet), null,
        propertyChanged: (b, _, _) => ((ActionSheet)b).Build());

    public static readonly BindableProperty CancelTextProperty = BindableProperty.Create(
        nameof(CancelText), typeof(string), typeof(ActionSheet), "Cancel",
        propertyChanged: (b, _, n) => { var s = (ActionSheet)b; s._cancel.Text = (string?)n ?? string.Empty; s._cancel.IsVisible = !string.IsNullOrEmpty((string?)n); });

    /// <summary>Runs with the chosen item's Text.</summary>
    public static readonly BindableProperty ItemSelectedCommandProperty = BindableProperty.Create(
        nameof(ItemSelectedCommand), typeof(ICommand), typeof(ActionSheet));

    public static readonly BindableProperty AccentColorProperty = BindableProperty.Create(
        nameof(AccentColor), typeof(Color), typeof(ActionSheet), null,
        propertyChanged: (b, _, _) => ((ActionSheet)b).Build());

    private readonly VerticalStackLayout _list = new();
    private readonly AppButton _cancel = new() { Text = "Cancel", Variant = ButtonVariant.Secondary, Margin = new Thickness(0, 8, 0, 0) };
    private TaskCompletionSource<string?>? _result;
    private string? _chosen;

    public ActionSheet()
    {
        ShowClose = false;
        _cancel.Clicked += (_, _) => Choose(null);
        Body = new VerticalStackLayout { Spacing = 4, Children = { _list, _cancel } };
    }

    public IEnumerable<ActionSheetItem>? Items { get => (IEnumerable<ActionSheetItem>?)GetValue(ItemsProperty); set => SetValue(ItemsProperty, value); }
    public string? CancelText { get => (string?)GetValue(CancelTextProperty); set => SetValue(CancelTextProperty, value); }
    public ICommand? ItemSelectedCommand { get => (ICommand?)GetValue(ItemSelectedCommandProperty); set => SetValue(ItemSelectedCommandProperty, value); }
    public Color? AccentColor { get => (Color?)GetValue(AccentColorProperty); set => SetValue(AccentColorProperty, value); }

    /// <summary>Opens the sheet; completes with the chosen item's Text, or null for Cancel / dismissed.</summary>
    public Task<string?> ShowAsync()
    {
        _result?.TrySetResult(null);
        _result = new TaskCompletionSource<string?>();
        _chosen = null;
        IsOpen = true;
        return _result.Task;
    }

    private void Choose(ActionSheetItem? item)
    {
        _chosen = item?.Text;
        if (item is not null) ItemSelectedCommand.TryExecute(item.Text);
        IsOpen = false;
    }

    protected override void OnClosed()
    {
        base.OnClosed();
        _result?.TrySetResult(_chosen);
        _result = null;
        _chosen = null;
    }

    private void Build()
    {
        _list.Children.Clear();
        foreach (var item in Items ?? [])
        {
            var text = new Label { Text = item.Text, VerticalOptions = LayoutOptions.Center };
            text.SetDynamicResource(StyleProperty, "TextBody");
            var row = new Grid
            {
                ColumnSpacing = 14,
                Padding = new Thickness(4, 0),
                MinimumHeightRequest = 52,
                ColumnDefinitions = [new(GridLength.Auto), new(GridLength.Star)],
            };
            if (!string.IsNullOrEmpty(item.Icon))
            {
                var icon = new AppIcon { Glyph = item.Icon, IconSize = 20, VerticalOptions = LayoutOptions.Center };
                if (item.IsDestructive) icon.SetDynamicResource(Label.TextColorProperty, "Danger");
                else icon.SetColor(Label.TextColorProperty, AccentColor, "TextSecondary");
                row.Add(icon, 0);
            }
            if (item.IsDestructive) text.SetDynamicResource(Label.TextColorProperty, "Danger");
            row.Add(text, 1);
            var captured = item;
            row.GestureRecognizers.Add(new TapGestureRecognizer
            {
                Command = new Command(async () => { await row.PressAsync(); await row.ReleaseAsync(); Choose(captured); }),
            });
            SemanticProperties.SetDescription(row, item.Text);
            _list.Children.Add(row);
        }
    }
}
