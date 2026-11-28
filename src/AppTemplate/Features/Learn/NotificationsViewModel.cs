using AppTemplate.Common;
using AppTemplate.Core.Features.Learn;
using AppTemplate.Services;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace AppTemplate.Features.Learn;

/// <summary>Display model for one inbox row.</summary>
public sealed record InboxRow(string Title, string Body, string When, bool IsUnread);

/// <summary>
/// TUTORIAL 3 (docs/learn/tutorials/03-notifications.md): events and shared state across the app.
/// <list type="bullet">
/// <item><see cref="NotificationCenter"/> (singleton) is the single source of truth.</item>
/// <item>This page shows it; the Components hub shows the same unread count; App shows a toast for every new message.</item>
/// <item>"Simulate push tap" sends a link through <see cref="DeepLinkService"/> — exactly what a tapped push does.</item>
/// </list>
/// </summary>
public sealed partial class NotificationsViewModel(NotificationCenter inbox, DeepLinkService deepLinks) : ViewModelBase
{
    private int _sent;

    /// <summary>Bound directly (Inbox.UnreadCount): the center is observable.</summary>
    public NotificationCenter Inbox { get; } = inbox;

    [ObservableProperty]
    public partial IReadOnlyList<InboxRow> Rows { get; private set; } = [];

    public override Task OnAppearingAsync()
    {
        Inbox.PropertyChanged += OnInboxChanged;
        Map();
        return Task.CompletedTask;
    }

    public override void OnDisappearing() => Inbox.PropertyChanged -= OnInboxChanged;

    [RelayCommand]
    private void SendNow() => Inbox.Add($"Order #{1040 + ++_sent} shipped", "Tap to track your parcel.");

    /// <summary>Arrives 5 s later: leave this page meanwhile — the toast still appears wherever you are.</summary>
    [RelayCommand]
    private async Task SendLaterAsync()
    {
        await Task.Delay(TimeSpan.FromSeconds(5));
        Inbox.Add("Payment received", "$249.00 from Acme Inc.");
    }

    [RelayCommand]
    private void MarkAllRead() => Inbox.MarkAllRead();

    /// <summary>What happens when a user taps a push notification whose data.link is this URL.</summary>
    [RelayCommand]
    private void SimulatePushTap() => deepLinks.Receive("apptemplate://learn/todo");

    private void OnInboxChanged(object? sender, System.ComponentModel.PropertyChangedEventArgs e)
    {
        if (e.PropertyName == nameof(NotificationCenter.Messages)) Map();
    }

    private void Map() => Rows = Inbox.Messages
        .Select(m => new InboxRow(m.Title, m.Body, m.At.ToLocalTime().ToString("t"), !m.IsRead))
        .ToList();
}
