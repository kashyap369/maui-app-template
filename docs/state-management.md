# State management

"State" is any data that can change while the app runs and that the UI shows. Most bugs in apps are state bugs:
two copies that disagree, data that outlives the user who loaded it, a slow response overwriting a newer one.
This template answers one question for every piece of state: **who owns it?**

## 1. The kinds of state and where they live

| Kind | Example | Owner | Lifetime | Where |
|---|---|---|---|---|
| **Component state** | Is the password visible? Is the input focused? | The component | While it's on screen | Private field in the component (`PasswordField._revealed`) |
| **Page (UI) state** | Form field values, field errors, "is refreshing", selected tab | ViewModel | While the page exists | `[ObservableProperty]` in `<Name>ViewModel` |
| **Feature state** | Dashboard data, the orders list, current filter | Facade (singleton) | App lifetime (reset on sign-out) | `Core/Features/<F>/<F>Facade.cs` |
| **App/session state** | Signed-in user, tokens | `SessionStore` (singleton) | Until sign-out/expiry | `Core/Auth/SessionStore.cs` |
| **Preferences** | Theme, reduce motion, onboarding seen | Service + `IPreferences` | Survives restarts | `ThemeService`, `Preferences` |
| **Secrets** | Access/refresh tokens | `ITokenStore` → SecureStorage | Survives restarts, encrypted | `SecureTokenStore` |
| **Server state** | The truth about orders, users… | **Your API** | — | Cached copies in facades |

Rules that follow from the table:

1. **One owner per fact.** If two places need it, it moves *up* to the common owner (page → facade → session).
   Never keep a second copy that you "sync".
2. **State flows down, events flow up.** Facade → ViewModel → XAML via bindings; user actions → commands → ViewModel → facade.
3. **Components own only cosmetic state.** Anything a ViewModel might want to know becomes a two-way bindable property.
4. **Per-user state is reset on sign-out** in exactly one place (`App.xaml.cs` → `facade.Reset()`).

## 2. MVVM in 60 seconds (CommunityToolkit.Mvvm)

```csharp
public sealed partial class OrdersViewModel(OrdersFacade orders, INavigationService nav) : ViewModelBase
{
    [ObservableProperty]                                   // generates the property + PropertyChanged
    public partial string Query { get; set; } = string.Empty;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(HasSelection))]       // also notify a computed property
    public partial Order? Selected { get; set; }

    public bool HasSelection => Selected is not null;

    partial void OnQueryChanged(string value) => /* react to a change */;

    [RelayCommand]                                         // generates SearchCommand (async, re-entrancy safe)
    private async Task SearchAsync() => await orders.SearchAsync(Query);
}
```

- **Partial properties** (`public partial T Name { get; set; }`) are the current toolkit style: AOT/trim-safe.
- `[RelayCommand]` on an `async Task` method creates an `AsyncRelayCommand`: while it runs, `CanExecute` is false, so a
  bound button can't be double-tapped. `AppButton.IsLoading` shows a spinner on top.
- XAML binds with **compiled bindings**: `x:DataType="vm:OrdersViewModel"` on the page, `x:DataType` on every `DataTemplate`.

## 3. Facades: feature state done right

`HomeFacade` is the reference implementation. A facade:

- is an `ObservableObject` registered as a **singleton**;
- exposes read-only observable state (`State`, `Summary`, `ErrorMessage` with `private set`);
- exposes intent methods (`LoadAsync(force)`, `Reset()`), never setters;
- talks to a repository, never to `HttpClient`.

```csharp
public async Task LoadAsync(bool force = false)
{
    if (!force && Summary is not null && !IsStale) return;   // 1. cache: skip when fresh

    _cts?.Cancel();                                           // 2. cancel the previous request…
    _cts = new CancellationTokenSource();                     //    so an old slow response can't win
    var ct = _cts.Token;

    if (Summary is null) State = ScreenState.Loading;         // 3. skeleton only on first load

    var result = await repository.GetSummaryAsync(ct);
    if (ct.IsCancellationRequested) return;

    if (result.IsSuccess) { Summary = result.Data; State = ScreenState.Content; /* or Empty */ }
    else if (result.Error!.Kind != ApiErrorKind.Cancelled)
    {
        ErrorMessage = result.Error.Message;
        State = Summary is null ? ScreenState.Error : ScreenState.Content;   // 4. stale data beats an error page
    }
}
```

Those four lines of policy — cache, cancel, skeleton-once, keep stale data — are what make an app feel fast and solid.

## 4. ScreenState: one enum instead of five booleans

```
Idle → Loading → Content
              ↘ Empty
              ↘ Error  → (Retry) → Loading
```

`IsLoading`, `HasError`, `IsEmpty`, `HasData` as separate booleans can contradict each other (loading *and* error?).
One `ScreenState` value cannot. Bind it to `StateView` and the four visuals are handled:

```xml
<ui:StateView State="{Binding Orders.State}" ErrorMessage="{Binding Orders.ErrorMessage}"
              RetryCommand="{Binding RetryCommand}" EmptyTitle="No orders yet">
    <CollectionView ItemsSource="{Binding Items}" />
</ui:StateView>
```

## 5. Threading

- MAUI UI must be updated on the main thread. Bindings marshal property changes for you, but **collection changes
  (`ObservableCollection.Add`) and direct view access must happen on the main thread.**
- Facades and ViewModels are called from the UI thread and **do not use `ConfigureAwait(false)`**, so code after
  `await` continues on the UI thread and can set observable properties safely.
- Repositories and `ApiClient` **do** use `ConfigureAwait(false)`: they never touch UI and shouldn't pay to hop back.
- Heavy CPU work (parsing big files, image processing): `await Task.Run(() => …)` from the facade, then set state.
- From a background callback (push notification, timer): `MainThread.BeginInvokeOnMainThread(() => …)`.

## 6. Lists

- **Replace, don't mutate, for small lists**: assign a new `IReadOnlyList<T>` (what `HomeViewModel` does). Simple and safe.
- **`ObservableCollection<T>` for long lists that change item-by-item** (chat, infinite scroll), mutated on the UI thread.
  For bulk updates, build a new list and assign it once rather than calling `Add` 500 times (each `Add` re-lays out).
- Map DTOs to **display records** in the ViewModel (`StatTile`, `ActivityRow`): UI decides icons/formatting; DTOs stay
  identical to the API contract.

## 7. Avoiding memory leaks

The classic MAUI leak: a long-lived object (singleton facade, static event, timer) holds an event handler of a
short-lived one (ViewModel/page), so the page is never collected.

- Subscribe in `OnAppearingAsync`, unsubscribe in `OnDisappearing` (see `HomeViewModel`).
- Prefer binding to the facade directly (`{Binding Home.State}`) over copying its values via events.
- Stop timers/animations on `Unloaded`/`OnDisappearing`.
- Cancel in-flight work with a `CancellationTokenSource` you own.

## 8. Cross-feature communication

| Need | Use |
|---|---|
| Two pages need the same data | Same singleton facade |
| Something happened in feature A that feature B cares about (e.g. order placed → refresh dashboard) | Call B's facade from A's facade (inject it), or use `WeakReferenceMessenger.Default.Send(new OrderPlaced(id))` from CommunityToolkit.Mvvm and register in B's facade. Weak references = no leaks. |
| App-wide events (session ended) | An event on the owning store (`SessionStore.Ended`), handled once in `App` |
| Passing data to the next page | Navigation parameters (`IQueryAttributable`), ideally an **id**, then load from the facade |

## 9. Persistence & offline

Facades keep feature data in memory; a **persistent cache sits behind the repository**, so the facade and UI don't
change — that is the point of the repository boundary.

```
ICacheStore (Core/Caching)          key → JSON + saved time. SqliteCacheStore (Microsoft.Data.Sqlite, AppDataDirectory/cache.db)
                                    in the app; InMemoryCacheStore in tests.
CachedHomeRepository (decorator)    online  → API → ok: write cache, return │ network/timeout/5xx: cached data if any
                                    offline → cached data, no request
                                    401/403/400 are never hidden behind stale data; entries older than MaxAge (7 days) are ignored.
```

- Registered in `MauiProgram.AddCore` around whichever repository is active (fake or real).
- **Per-user data:** `App` clears the cache on sign-out (`session.Ended`), like `HomeFacade.Reset()`.
- A broken cache never breaks the app: read/write errors are logged and treated as a miss; an entry whose JSON no
  longer matches the DTO (app update) is deleted.
- New feature with offline reads: copy `CachedHomeRepository`, change the key and DTO, register the DTO in
  `AppJsonContext`. Need queries over many rows (search, paging)? Add your own tables next to `cache` — the
  key/JSON cache is for read models, not a domain database.
- `HomeFacade` offline: data on screen stays (no call); a first load still asks the repository so the cache can answer.

## 10. Decision cheat-sheet

- Only this page cares, lost on leaving is fine → **ViewModel property**.
- Several pages, or should survive navigating away → **facade**.
- Who the user is → **SessionStore**.
- Survives app restart, not secret → **Preferences** via a service.
- Survives app restart, secret → **SecureStorage** via a service.
- Large structured data offline → **SQLite** behind the repository.
