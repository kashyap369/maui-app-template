using System.Windows.Input;
using AppTemplate.Components.Atoms.Buttons;
using AppTemplate.Components.Atoms.Iconography;

namespace AppTemplate.Components.Organisms.Overlays;

/// <summary>
/// ORGANISM - a branded confirm / alert dialog as a bottom sheet: optional icon, title, message, Cancel + Accept.
/// Replaces the native alert where the kit look matters (Android's stock dialog is square and gray).
/// <see cref="Services.DialogService"/> uses it automatically on every page built on ScreenLayout / AuthLayout,
/// so ViewModels keep calling <c>IDialogService.ConfirmAsync</c>. You can also place one in XAML:
/// <code>
/// &lt;ui:ConfirmSheet IsOpen="{Binding AskDelete}" Title="Delete order?" Message="This cannot be undone."
///                  AcceptText="Delete" IsDestructive="True" AcceptCommand="{Binding DeleteCommand}" /&gt;
/// </code>
/// Leave <see cref="CancelText"/> empty for a one-button alert. Closing by scrim / close button counts as Cancel.
/// Customization: IsDestructive (danger accept button + icon) · Icon · Tone (icon) + all BottomSheet props.
/// </summary>
public class ConfirmSheet : BottomSheet
{
    public static readonly BindableProperty MessageProperty = BindableProperty.Create(
        nameof(Message), typeof(string), typeof(ConfirmSheet), null,
        propertyChanged: (b, _, n) => { var s = (ConfirmSheet)b; s._message.Text = (string?)n; s._message.IsVisible = !string.IsNullOrEmpty((string?)n); });

    public static readonly BindableProperty AcceptTextProperty = BindableProperty.Create(
        nameof(AcceptText), typeof(string), typeof(ConfirmSheet), "Confirm",
        propertyChanged: (b, _, n) => ((ConfirmSheet)b)._accept.Text = (string)n);

    /// <summary>Empty = no cancel button (alert).</summary>
    public static readonly BindableProperty CancelTextProperty = BindableProperty.Create(
        nameof(CancelText), typeof(string), typeof(ConfirmSheet), "Cancel",
        propertyChanged: (b, _, n) => { var s = (ConfirmSheet)b; s._cancel.Text = (string?)n ?? string.Empty; s.ApplyButtons(); });

    public static readonly BindableProperty IsDestructiveProperty = BindableProperty.Create(
        nameof(IsDestructive), typeof(bool), typeof(ConfirmSheet), false,
        propertyChanged: (b, _, _) => ((ConfirmSheet)b).ApplyLook());

    /// <summary>Glyph in a tile above the title. Null = none (destructive sheets default to a warning glyph).</summary>
    public static readonly BindableProperty IconProperty = BindableProperty.Create(
        nameof(Icon), typeof(string), typeof(ConfirmSheet), null,
        propertyChanged: (b, _, _) => ((ConfirmSheet)b).ApplyLook());

    public static readonly BindableProperty ToneProperty = BindableProperty.Create(
        nameof(Tone), typeof(Tone), typeof(ConfirmSheet), Tone.Primary,
        propertyChanged: (b, _, _) => ((ConfirmSheet)b).ApplyLook());

    public static readonly BindableProperty AcceptCommandProperty = BindableProperty.Create(
        nameof(AcceptCommand), typeof(ICommand), typeof(ConfirmSheet));

    public static readonly BindableProperty CancelCommandProperty = BindableProperty.Create(
        nameof(CancelCommand), typeof(ICommand), typeof(ConfirmSheet));

    private readonly IconTile _icon = new() { Shape = TileShape.Circle, Size = ControlSize.Lg, IsVisible = false, HorizontalOptions = LayoutOptions.Start };
    private readonly Label _message = new() { IsVisible = false };
    private readonly AppButton _accept = new() { Text = "Confirm" };
    private readonly AppButton _cancel = new() { Text = "Cancel", Variant = ButtonVariant.Secondary };
    private readonly Grid _buttons = new() { ColumnSpacing = 12 };
    private TaskCompletionSource<bool>? _result;
    private bool _accepted;

    public ConfirmSheet()
    {
        ShowClose = false;
        _message.SetDynamicResource(StyleProperty, "TextSecondary");
        _accept.Clicked += (_, _) => Finish(true);
        _cancel.Clicked += (_, _) => Finish(false);
        Body = new VerticalStackLayout { Spacing = 20, Children = { _icon, _message, _buttons } };
        ApplyButtons();
        ApplyLook();
    }

    public string? Message { get => (string?)GetValue(MessageProperty); set => SetValue(MessageProperty, value); }
    public string AcceptText { get => (string)GetValue(AcceptTextProperty); set => SetValue(AcceptTextProperty, value); }
    public string? CancelText { get => (string?)GetValue(CancelTextProperty); set => SetValue(CancelTextProperty, value); }
    public bool IsDestructive { get => (bool)GetValue(IsDestructiveProperty); set => SetValue(IsDestructiveProperty, value); }
    public string? Icon { get => (string?)GetValue(IconProperty); set => SetValue(IconProperty, value); }
    public Tone Tone { get => (Tone)GetValue(ToneProperty); set => SetValue(ToneProperty, value); }
    public ICommand? AcceptCommand { get => (ICommand?)GetValue(AcceptCommandProperty); set => SetValue(AcceptCommandProperty, value); }
    public ICommand? CancelCommand { get => (ICommand?)GetValue(CancelCommandProperty); set => SetValue(CancelCommandProperty, value); }

    /// <summary>Opens the sheet and completes with true (accept) or false (cancel / dismissed) after it closed.</summary>
    public Task<bool> ShowAsync()
    {
        _result?.TrySetResult(false);
        _result = new TaskCompletionSource<bool>();
        _accepted = false;
        IsOpen = true;
        return _result.Task;
    }

    private void Finish(bool accepted)
    {
        _accepted = accepted;
        (accepted ? AcceptCommand : CancelCommand).TryExecute(null);
        IsOpen = false;
    }

    protected override void OnClosed()
    {
        base.OnClosed();
        _result?.TrySetResult(_accepted);
        _result = null;
        _accepted = false;
    }

    private void ApplyButtons()
    {
        _buttons.Children.Clear();
        _buttons.ColumnDefinitions.Clear();
        var hasCancel = !string.IsNullOrEmpty(CancelText);
        if (hasCancel)
        {
            _buttons.ColumnDefinitions.Add(new ColumnDefinition(GridLength.Star));
            _buttons.Add(_cancel, 0);
        }
        _buttons.ColumnDefinitions.Add(new ColumnDefinition(GridLength.Star));
        _buttons.Add(_accept, hasCancel ? 1 : 0);
    }

    private void ApplyLook()
    {
        _accept.Variant = IsDestructive ? ButtonVariant.Danger : ButtonVariant.Primary;
        var glyph = Icon ?? (IsDestructive ? Icons.TriangleAlert : null);
        _icon.IsVisible = glyph is not null;
        _icon.Icon = glyph ?? string.Empty;
        _icon.Tone = IsDestructive && Icon is null ? Tone.Danger : Tone;
    }
}
