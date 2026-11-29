using System.ComponentModel;
using System.Windows.Input;
using AppTemplate.Components.Atoms.Buttons;
using AppTemplate.Components.Atoms.Iconography;
using AppTemplate.Components.Atoms.Inputs;

namespace AppTemplate.Components.Molecules.Messaging;

/// <summary>
/// MOLECULE - the message input row of a chat: optional attach button + pill entry + send button.
/// Send runs <see cref="SendCommand"/> with the trimmed text (button or keyboard "Send"), then clears the field.
/// The send button is disabled while the text is empty or <see cref="IsSending"/> is true.
/// <code>
/// &lt;ui:MessageComposer Text="{Binding Draft}" SendCommand="{Binding SendCommand}" /&gt;
/// &lt;ui:MessageComposer ShowAttach="True" AttachCommand="{Binding AttachCommand}" Placeholder="Reply..." AccentColor="#16A34A" /&gt;
/// </code>
/// Customization: AccentColor (send button) · FieldColor · Size · Placeholder · SendIcon · ShowAttach · ClearOnSend.
/// </summary>
public class MessageComposer : Grid
{
    public static readonly BindableProperty TextProperty = BindableProperty.Create(
        nameof(Text), typeof(string), typeof(MessageComposer), string.Empty, BindingMode.TwoWay,
        propertyChanged: (b, _, n) => ((MessageComposer)b).OnTextChanged((string?)n));

    public static readonly BindableProperty PlaceholderProperty = BindableProperty.Create(
        nameof(Placeholder), typeof(string), typeof(MessageComposer), "Write a message",
        propertyChanged: (b, _, n) => ((MessageComposer)b)._entry.Placeholder = (string)n);

    /// <summary>Runs with the trimmed text as parameter.</summary>
    public static readonly BindableProperty SendCommandProperty = BindableProperty.Create(
        nameof(SendCommand), typeof(ICommand), typeof(MessageComposer));

    public static readonly BindableProperty AttachCommandProperty = BindableProperty.Create(
        nameof(AttachCommand), typeof(ICommand), typeof(MessageComposer), null,
        propertyChanged: (b, _, n) => ((MessageComposer)b)._attach.Command = (ICommand?)n);

    public static readonly BindableProperty ShowAttachProperty = BindableProperty.Create(
        nameof(ShowAttach), typeof(bool), typeof(MessageComposer), false,
        propertyChanged: (b, _, n) => ((MessageComposer)b)._attach.IsVisible = (bool)n);

    /// <summary>Disables sending (e.g. while the previous message is uploading).</summary>
    public static readonly BindableProperty IsSendingProperty = BindableProperty.Create(
        nameof(IsSending), typeof(bool), typeof(MessageComposer), false,
        propertyChanged: (b, _, _) => ((MessageComposer)b).UpdateSendEnabled());

    /// <summary>Clear the field after a send (default true). Set false when the ViewModel clears it itself.</summary>
    public static readonly BindableProperty ClearOnSendProperty = BindableProperty.Create(
        nameof(ClearOnSend), typeof(bool), typeof(MessageComposer), true);

    public static readonly BindableProperty SendIconProperty = BindableProperty.Create(
        nameof(SendIcon), typeof(string), typeof(MessageComposer), Icons.SendHorizontal,
        propertyChanged: (b, _, n) => ((MessageComposer)b)._send.Icon = (string)n);

    public static readonly BindableProperty AccentColorProperty = BindableProperty.Create(
        nameof(AccentColor), typeof(Color), typeof(MessageComposer), null,
        propertyChanged: (b, _, n) => { ((MessageComposer)b)._send.AccentColor = (Color?)n; ((MessageComposer)b)._entry.AccentColor = (Color?)n; });

    public static readonly BindableProperty FieldColorProperty = BindableProperty.Create(
        nameof(FieldColor), typeof(Color), typeof(MessageComposer), null,
        propertyChanged: (b, _, n) => ((MessageComposer)b)._entry.FieldColor = (Color?)n);

    public static readonly BindableProperty SizeProperty = BindableProperty.Create(
        nameof(Size), typeof(ControlSize), typeof(MessageComposer), ControlSize.Md,
        propertyChanged: (b, _, n) => ((MessageComposer)b).ApplySize((ControlSize)n));

    private readonly IconButton _attach = new() { Icon = Icons.Paperclip, Description = "Attach", IsVisible = false };
    private readonly AppEntry _entry = new() { Placeholder = "Write a message", ReturnType = ReturnType.Send, Description = "Message" };
    private readonly IconButton _send = new() { Icon = Icons.SendHorizontal, Variant = IconButtonVariant.Filled, Description = "Send", IsEnabled = false };
    private bool _syncing;

    public MessageComposer()
    {
        ColumnSpacing = 8;
        ColumnDefinitions = [new(GridLength.Auto), new(GridLength.Star), new(GridLength.Auto)];
        _entry.VerticalOptions = LayoutOptions.Center;
        _entry.PropertyChanged += OnEntryPropertyChanged;
        _entry.ReturnCommand = new Command(Send);
        _send.Clicked += (_, _) => Send();
        ApplySize(ControlSize.Md);
        UpdateSendEnabled();
        this.Add(_attach, 0);
        this.Add(_entry, 1);
        this.Add(_send, 2);
    }

    public string Text { get => (string)GetValue(TextProperty); set => SetValue(TextProperty, value); }
    public string Placeholder { get => (string)GetValue(PlaceholderProperty); set => SetValue(PlaceholderProperty, value); }
    public ICommand? SendCommand { get => (ICommand?)GetValue(SendCommandProperty); set => SetValue(SendCommandProperty, value); }
    public ICommand? AttachCommand { get => (ICommand?)GetValue(AttachCommandProperty); set => SetValue(AttachCommandProperty, value); }
    public bool ShowAttach { get => (bool)GetValue(ShowAttachProperty); set => SetValue(ShowAttachProperty, value); }
    public bool IsSending { get => (bool)GetValue(IsSendingProperty); set => SetValue(IsSendingProperty, value); }
    public bool ClearOnSend { get => (bool)GetValue(ClearOnSendProperty); set => SetValue(ClearOnSendProperty, value); }
    public string SendIcon { get => (string)GetValue(SendIconProperty); set => SetValue(SendIconProperty, value); }
    public Color? AccentColor { get => (Color?)GetValue(AccentColorProperty); set => SetValue(AccentColorProperty, value); }
    public Color? FieldColor { get => (Color?)GetValue(FieldColorProperty); set => SetValue(FieldColorProperty, value); }
    public ControlSize Size { get => (ControlSize)GetValue(SizeProperty); set => SetValue(SizeProperty, value); }

    private void ApplySize(ControlSize size)
    {
        _entry.Size = size;
        _attach.Size = _send.Size = size;
        _entry.CornerRadius = size.Pick(20d, 24d, 28d);   // pill: half of AppEntry's 40 / 48 / 56 height (no 999, see G16)
    }

    private void OnEntryPropertyChanged(object? sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName != nameof(AppEntry.Text) || _syncing) return;
        _syncing = true;
        Text = _entry.Text ?? string.Empty;
        _syncing = false;
        UpdateSendEnabled();
    }

    private void OnTextChanged(string? text)
    {
        if (!_syncing)
        {
            _syncing = true;
            _entry.Text = text ?? string.Empty;
            _syncing = false;
        }
        UpdateSendEnabled();
    }

    private void UpdateSendEnabled()
    {
        _send.IsEnabled = !IsSending && !string.IsNullOrWhiteSpace(Text);
        _send.Opacity = _send.IsEnabled ? 1 : 0.4;   // IconButton's local fill has no Disabled visual state (G11)
    }

    private void Send()
    {
        var text = Text?.Trim();
        if (string.IsNullOrEmpty(text) || IsSending || SendCommand?.CanExecute(text) == false) return;
        SendCommand?.Execute(text);
        if (ClearOnSend) Text = string.Empty;
    }
}
