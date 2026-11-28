# Tutorial 3 — Notifications: events across the app

**Goal:** one piece of state, many places reacting to it — including places that are not on screen — and how a
real push notification plugs into the same design.

<p>
<img src="../../images/learn/notifications.png" width="240" alt="Notifications page with unread badge and inbox" />
<img src="../../images/learn/hub-unread.png" width="240" alt="Components hub showing 2 unread" />
<img src="../../images/learn/toast-on-home.png" width="240" alt="Toast shown on the Home tab" />
</p>

**Files**

| File | Role |
|---|---|
| `src/AppTemplate.Core/Features/Learn/NotificationCenter.cs` | the single source of truth (singleton): messages, unread count, `Received` event |
| `src/AppTemplate/Features/Learn/NotificationsViewModel.cs` / `NotificationsPage.xaml` | shows and changes it |
| `src/AppTemplate/Features/Gallery/GalleryPage.xaml` | shows the **same** unread count on the hub ("2 unread") |
| `src/AppTemplate/App.xaml.cs` | listens to `Received` and shows a toast **wherever the user is** |
| `src/AppTemplate/Services/DeepLinkService.cs` | what a tapped push notification goes through |

## The design

```
                     ┌──────────── NotificationCenter (singleton, Core) ────────────┐
 "Send" button ────► │ Add(title, body)                                              │
 (a push provider    │   Messages = [new, ..old]  ─► PropertyChanged(Messages, UnreadCount)
  would call the     │   Received?.Invoke(message)                                    │
  same Add)          └───────┬───────────────────────┬──────────────────────┬────────┘
                             │ PropertyChanged        │ PropertyChanged       │ Received event
                 Notifications page            Components hub            App.xaml.cs
                 badge "2" + inbox rows        "2 unread"                toast on ANY page
```

Three listeners, zero coupling: the hub doesn't know the Notifications page exists, and `App` doesn't know about
either. They all depend on `NotificationCenter` only.

## Step by step

### 1. The source of truth

```csharp
public sealed partial class NotificationCenter(TimeProvider clock) : ObservableObject
{
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(UnreadCount))]
    public partial IReadOnlyList<InboxMessage> Messages { get; private set; } = [];

    public int UnreadCount => Messages.Count(m => !m.IsRead);

    public event EventHandler<InboxMessage>? Received;

    public InboxMessage Add(string title, string body)
    {
        var message = new InboxMessage(Guid.NewGuid().ToString("N"), title, body, clock.GetUtcNow(), false);
        Messages = [message, .. Messages];
        Received?.Invoke(this, message);
        return message;
    }
}
```

Two ways to notify: **`PropertyChanged`** for "the state is now X" (screens bind to it) and a **C# event**
(`Received`) for "something just happened" (a one-off reaction like a toast). Use the first for things you display,
the second for things you do once.

### 2. Binding to a singleton from two pages

```xml
<!-- NotificationsPage.xaml -->
<ui:CountBadge Count="{Binding Inbox.UnreadCount}" ShowZero="True" />

<!-- GalleryPage.xaml (the hub) -->
<ui:ListItem Title="Notifications" TrailingText="{Binding Inbox.UnreadCount, StringFormat='{0} unread'}" />
```

Both ViewModels expose the same singleton as `Inbox`. Bindings subscribe weakly, so binding straight to a singleton
does not leak pages (manual `+=` subscriptions do — see tutorial 2).

### 3. Reacting anywhere: the app-level listener

```csharp
// App.xaml.cs — one place, alive for the whole app
inbox.Received += (_, message) => MainThread.BeginInvokeOnMainThread(async () => await toast.ShowAsync(message.Title));
```

Tap **Send in 5 seconds**, then switch to Home: the toast still appears (third screenshot). The page that started
it is gone; the event and the listener are not. `MainThread.BeginInvokeOnMainThread` is there because events may come
from background threads (a push provider's callback) and UI may only be touched on the UI thread.

### 4. Push notifications use the same pieces

A real provider (Firebase) is an `IPushService` implementation ([architecture.md §6c](../../architecture.md)):

```
message arrives in foreground ─► IPushService.MessageReceived ─► NotificationCenter.Add(...)  (same as the button)
user taps a notification      ─► IPushService.MessageTapped   ─► DeepLinkService.Receive(data.link)
                                                                  └─► opens the page (after sign-in if needed)
```

**Simulate a push tap** calls `deepLinks.Receive("apptemplate://learn/todo")` — exactly what `MauiProgram` does when
`MessageTapped` fires — and the To-do page opens. On the Android emulator you can send the same link from outside
the app: `adb shell am start -a android.intent.action.VIEW -d "apptemplate://learn/todo"`.

### 5. Sign-out

`App.xaml.cs` calls `inbox.Reset()` when the session ends, like every per-user facade.

## Observe (verified on the Android emulator)

1. Tap **Send a notification** twice → badge shows 2, two inbox rows with red dots, a toast.
2. Open the **Components** tab → "Notifications · 2 unread".
3. **Send in 5 seconds**, switch to Home → the toast appears on Home.
4. **Mark all read** → badge 0 everywhere at once.
5. **Simulate a push tap** → the To-do tutorial opens.

## Exercises

1. Show a red dot on the **Home** header bell when `UnreadCount > 0` (inject `NotificationCenter` into
   `HomeViewModel`, expose it, bind a `CountBadge IsDot="True"`). That is cross-feature state in one line of XAML.
2. Make each inbox row tappable: mark only that message as read (`NotificationCenter.MarkRead(id)` + a test).
3. Add a `link` to `InboxMessage` and open it on tap through `DeepLinkService` — now the inbox behaves like a
   real notification center.
4. Write a test that `Received` is raised once per `Add`, and not by `MarkAllRead`.

Next: [guide.md Step 5](../../guide.md) — build a full feature (API, list, details, tests) with these patterns.
