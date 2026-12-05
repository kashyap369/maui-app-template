# Tutorial 1 — Counter: data flow

**Goal:** see the complete round trip of data in a MAUI app with the smallest possible example.

<p>
<img src="../../images/learn/counter-start.png" width="240" alt="Counter at 0" />
<img src="../../images/learn/counter-3.png" width="240" alt="Counter after three taps" />
</p>

**Files**

| File | Role |
|---|---|
| `src/AppTemplate/Features/Learn/CounterPage.xaml` | the View: layout + bindings |
| `src/AppTemplate/Features/Learn/CounterPage.xaml.cs` | gets the ViewModel from DI, sets `BindingContext` |
| `src/AppTemplate/Features/Learn/CounterViewModel.cs` | the state (`Count`) and the actions (commands) |
| `src/AppTemplate/MauiProgram.cs` (`AddFeatures`) | registers page + ViewModel |
| `src/AppTemplate/Routes.cs`, `Areas/AppAreas.cs` | the route `learn-counter` |

## The flow

```
                 ┌──────────────── CounterPage.xaml ────────────────┐
  user taps ──►  │ <ui:AppButton Command="{Binding IncrementCommand}"│
     "More"      └──────────────────────┬────────────────────────────┘
                                        │ ① command executes
                 ┌──────────────── CounterViewModel ─────────────────┐
                 │ Increment() → Count++                              │
                 │   ② [ObservableProperty] raises PropertyChanged     │
                 │      for Count, Summary (NotifyPropertyChangedFor)  │
                 │   ③ DecrementCommand.CanExecute re-checked          │
                 └──────────────────────┬────────────────────────────┘
                                        │ ④ bindings re-read the values
                 ┌──────────────── CounterPage.xaml ────────────────┐
                 │ <Label Text="{Binding Count}" />   → "3"          │
                 │ <Label Text="{Binding Summary}" /> → "You tapped 3 times"
                 │ "Less" button becomes enabled                     │
                 └───────────────────────────────────────────────────┘
```

Nobody "updates the label". The ViewModel changes a value and announces it; the screen follows. That is the whole
idea of data binding.

## Step by step

### 1. The state

```csharp
[ObservableProperty]
[NotifyPropertyChangedFor(nameof(Summary))]
[NotifyCanExecuteChangedFor(nameof(DecrementCommand))]
public partial int Count { get; private set; }
```

- `[ObservableProperty]` makes the source generator write a property that raises `PropertyChanged` on change.
- `NotifyPropertyChangedFor(Summary)`: `Summary` is **computed** from `Count`, so when `Count` changes the UI must
  also re-read `Summary`.
- `NotifyCanExecuteChangedFor(DecrementCommand)`: the "Less" button's enabled state depends on `Count`.

### 2. A derived value

```csharp
public string Summary => Count switch { 0 => "Tap + to start counting", 1 => "You tapped once", _ => $"You tapped {Count} times" };
```

Never store something you can calculate. Two stored values can disagree; a derived one can't.

### 3. Actions are commands

```csharp
[RelayCommand] private void Increment() => Count++;
[RelayCommand(CanExecute = nameof(CanDecrement))] private void Decrement() => Count--;
private bool CanDecrement() => Count > 0;
```

`[RelayCommand]` generates `IncrementCommand` (an `ICommand`). With `CanExecute`, the button **disables itself** when
`Count` is 0 — no `if` in the page, no `IsEnabled` property to keep in sync.

### 4. The View only binds

```xml
<Label Text="{Binding Count}" Style="{StaticResource TextDisplay}" FontSize="64" />
<Label Text="{Binding Summary}" Style="{StaticResource TextSecondary}" />
<ui:AppButton Command="{Binding DecrementCommand}" Text="Less" Variant="Secondary" />
<ui:AppButton Command="{Binding IncrementCommand}" Text="More" />
```

`x:DataType="vm:CounterViewModel"` on the page makes these **compiled** bindings: a typo like `{Binding Cout}` fails
the build.

### 5. Wiring (once per page)

```csharp
// MauiProgram.AddFeatures — pages and ViewModels are transient: a fresh pair each time the page opens
services.AddTransient<CounterPage>().AddTransient<CounterViewModel>();
// Areas/AppAreas.cs (Member area's Routes) — a pushed page gets a route and an access rule
new(Routes.LearnCounter, typeof(Features.Learn.CounterPage), Access.SignedIn),
```

## Observe

Go back and open Counter again: **it is 0**. The ViewModel is transient, so its state lives only as long as the page.
That is correct for a counter on one screen — and exactly the problem tutorial 2 solves for data you want to keep.

## Exercises

1. Add a **"+10"** button: a new `[RelayCommand]` method and one `AppButton`. No other change needed.
2. Add a `Max` of 20: disable "More" at 20 (`CanExecute` + `NotifyCanExecuteChangedFor(nameof(IncrementCommand))`).
3. Show the count in red when it is above 10: add `public bool IsHigh => Count > 10;` (remember
   `NotifyPropertyChangedFor`) and an `InlineAlert Tone="Danger" IsVisible="{Binding IsHigh}"`.
4. Put a breakpoint in the generated `Count` setter (F12 on `Count` in Visual Studio shows the generated code) and
   watch it fire.

Next: [Tutorial 2 — To-do list: state management](02-todo-state.md).
