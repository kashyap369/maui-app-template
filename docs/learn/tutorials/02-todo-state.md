# Tutorial 2 — To-do list: state management

**Goal:** learn where each piece of state belongs, by making a list that survives leaving the page, closing the app,
and is wiped on sign-out.

<p>
<img src="../../images/learn/todo-empty.png" width="240" alt="Empty to-do list" />
<img src="../../images/learn/todo-items.png" width="240" alt="To-do list with items" />
</p>

**Files**

| File | Layer | Holds |
|---|---|---|
| `src/AppTemplate.Core/Features/Learn/TodoFacade.cs` | Core (no UI) | the list, the rules, saving |
| `src/AppTemplate/Features/Learn/TodoViewModel.cs` | App | the text being typed, display rows |
| `src/AppTemplate/Features/Learn/TodoPage.xaml` | App | layout + bindings |
| `tests/AppTemplate.Core.Tests/LearnTests.cs` | Tests | the rules, without a device |
| `MauiProgram.cs` | Wiring | `TodoFacade` = **singleton**, page + ViewModel = **transient** |

## Three kinds of state in one screen

| State | Example | Lives in | Survives |
|---|---|---|---|
| **Page state** | the text in the box (`NewTitle`), the error message | `TodoViewModel` (transient) | nothing: gone when the page closes |
| **Feature state** | the list of to-dos | `TodoFacade` (singleton) | navigation: same instance every time |
| **Persisted state** | the saved list | `ICacheStore` (SQLite) under key `learn.todos` | app restart — until sign-out |

The rule of thumb from [state-management.md §10](../../state-management.md): *only this page cares* → ViewModel;
*several pages or survives navigation* → facade; *survives restart* → storage behind the facade.

## The flow

```
type "Buy milk" ─► NewTitle (TwoWay) ─► AddCommand.CanExecute → "Add" enabled
tap "Add" ─► TodoViewModel.AddAsync ─► TodoFacade.AddAsync("Buy milk")
                                         ├─ rules: trim, not empty, no duplicates   (Core, unit-tested)
                                         ├─ Items = new list  ─► PropertyChanged(Items, RemainingCount)
                                         └─ cache.SetAsync("learn.todos", items)     (saved to SQLite)
TodoViewModel.OnTodosChanged ─► Map(): TodoItem → TodoRow (icon, strike-through) ─► Rows ─► list redraws
```

## Step by step

### 1. The facade owns the data and the rules

```csharp
public sealed partial class TodoFacade(ICacheStore cache) : ObservableObject
{
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(RemainingCount))]
    public partial IReadOnlyList<TodoItem> Items { get; private set; } = [];

    public Task<bool> AddAsync(string? title)
    {
        var clean = title?.Trim();
        if (string.IsNullOrEmpty(clean) || Items.Any(i => string.Equals(i.Title, clean, StringComparison.OrdinalIgnoreCase)))
            return Task.FromResult(false);
        return SetAsync([new TodoItem(Guid.NewGuid().ToString("N"), clean, false), .. Items], true);
    }

    private async Task<bool> SetAsync(List<TodoItem> items, bool result)
    {
        Items = items;                          // 1. publish a NEW list → every bound page updates
        await cache.SetAsync(CacheKey, items);  // 2. persist
        return result;
    }
}
```

- **Immutable snapshots:** every change creates a new list (`[.. Items]`) and `TodoItem` is a `record` changed with
  `with { IsDone = … }`. No half-updated state, and bindings just re-read `Items`.
- The facade is in **Core**: no MAUI, so the rules are tested with `dotnet test` (`TodoFacadeTests`).
- It is a **singleton** (`services.AddSingleton<TodoFacade>()`): every page that asks for it gets the same list.

### 2. The ViewModel owns page state and maps data to display

```csharp
public sealed record TodoRow(string Id, string Title, bool IsDone)
{
    public string CheckIcon => IsDone ? Icons.CircleCheck : Icons.Circle;
    public TextDecorations Decorations => IsDone ? TextDecorations.Strikethrough : TextDecorations.None;
}
```

The facade doesn't know about icons; the page doesn't know about rules. The ViewModel translates between them
(`Map()`), exactly like `HomeViewModel` maps the dashboard DTO to `StatTile` rows.

### 3. Subscribe while visible, unsubscribe when hidden

```csharp
public override async Task OnAppearingAsync()
{
    todos.PropertyChanged += OnTodosChanged;   // the singleton will call us…
    await todos.LoadAsync();
    Map();
}
public override void OnDisappearing() => todos.PropertyChanged -= OnTodosChanged;  // …so we must let go
```

If you forget the unsubscribe, the singleton keeps every old page alive — the classic MAUI memory leak
([state-management.md §7](../../state-management.md)).

### 4. Rows talk back to the page

Inside a list row, `{Binding Title}` reads the **row**. To call the page's command from a row:

```xml
<ui:IconButton
    Command="{Binding ToggleCommand, Source={RelativeSource AncestorType={x:Type vm:TodoViewModel}}, x:DataType=vm:TodoViewModel}"
    CommandParameter="{Binding .}"
    Icon="{Binding CheckIcon}" />
```

`CommandParameter="{Binding .}"` passes the whole row to `ToggleAsync(TodoRow row)`.

### 5. Sign-out clears it

`App.xaml.cs` reacts to the session ending in one place: `todos.Reset()` (memory) and `cache.ClearAsync()` (disk).
Per-user data must never leak to the next user.

## Observe (steps 1–3 verified on the Android emulator)

1. Add three items, tick one → "2 items left", the ticked item is struck through.
2. Go back, open To-do again → still there (**singleton facade**).
3. Close the app completely and reopen → still there (**cache**).
4. Sign out and back in → empty (**reset on sign-out**).

## Exercises

1. Add a "Clear all" action in the section header (`SectionHeader ActionText` + a facade method + a test).
2. Show the remaining count on the **Components** hub row, like tutorial 3 does for notifications.
3. Add a due date: extend `TodoItem` (`DateOnly? Due`), show it as `TrailingText`. Old saved lists still load —
   why? (Hint: JSON and default values. What happens if you *rename* a property instead?)
4. Write a test that `ToggleAsync` on an unknown id changes nothing.

Next: [Tutorial 3 — Notifications: events across the app](03-notifications.md).
