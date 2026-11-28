using CommunityToolkit.Mvvm.ComponentModel;

namespace AppTemplate.Core.Features.Learn;

// TUTORIAL 3 (docs/learn/tutorials/03-notifications.md): one shared source of truth that several parts of the app
// react to — an in-app inbox. A push provider (IPushService.MessageReceived) would call Add() the same way the demo
// button does; a tapped notification's link goes through DeepLinkService.

public sealed record InboxMessage(string Id, string Title, string Body, DateTimeOffset At, bool IsRead);

/// <summary>App-wide in-app notifications: list + unread count. Singleton; anything can add, any page can show it.</summary>
public sealed partial class NotificationCenter(TimeProvider clock) : ObservableObject
{
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(UnreadCount))]
    public partial IReadOnlyList<InboxMessage> Messages { get; private set; } = [];

    public int UnreadCount => Messages.Count(m => !m.IsRead);

    /// <summary>Raised for each new message, so the shell can show a toast wherever the user is.</summary>
    public event EventHandler<InboxMessage>? Received;

    public InboxMessage Add(string title, string body)
    {
        var message = new InboxMessage(Guid.NewGuid().ToString("N"), title, body, clock.GetUtcNow(), false);
        Messages = [message, .. Messages];
        Received?.Invoke(this, message);
        return message;
    }

    public void MarkAllRead() => Messages = [.. Messages.Select(m => m with { IsRead = true })];

    public void Reset() => Messages = [];
}
