# 02 — MVVM and data binding

Chapter 1 showed `Email="{Binding Email}"`. This chapter explains what happens behind that line, which is the heart
of every MAUI app.

## 1. Why MVVM

Without a pattern, a page's C# file grows into a mix of UI code, HTTP calls and rules — the WinForms/early-Android
mess. **MVVM** splits a screen in three:

| Part | Is | Knows about | Backend analogy |
|---|---|---|---|
| **View** (`LoginPage.xaml`) | Layout + components + bindings | the ViewModel's property names | the Razor view |
| **ViewModel** (`LoginViewModel.cs`) | Plain C# class: the page's **state** (fields, errors, busy) and **commands** | facades, services (via interfaces) | a controller that stays alive while the page is open |
| **Model** (`AuthFacade`, `AuthRepository`, DTOs in Core) | Business logic and data | the API | application services, repositories, DTOs |

The ViewModel never touches a `Label` or a `Button`. The View never calls the API. Because of that, the logic is
testable without a UI and the UI can change without touching logic.

## 2. The BindingContext

Every visual element has a `BindingContext`: **the object its bindings read from**. The page sets it once and every
child inherits it:

```csharp
// Features/Auth/LoginPage.xaml.cs — the ViewModel arrives through dependency injection
public LoginPage(LoginViewModel viewModel) { InitializeComponent(); BindingContext = viewModel; }
```

Now `{Binding Email}` anywhere on the page means "the `Email` property of that `LoginViewModel`".

`x:DataType="vm:LoginViewModel"` on the page turns on **compiled bindings**: the XAML compiler checks that `Email`
exists and generates direct code instead of reflection. A typo is a build error, and bindings are much faster.

## 3. How a change reaches the screen: INotifyPropertyChanged

A binding is a small subscription. When the ViewModel says "`Email` changed", the binding re-reads it and updates the
control. The "saying" is the .NET interface `INotifyPropertyChanged` (one event: `PropertyChanged`).

Writing that by hand is boilerplate, so the template uses **CommunityToolkit.Mvvm** source generators:

```csharp
public sealed partial class LoginViewModel(...) : ViewModelBase   // ViewModelBase : ObservableObject
{
    [ObservableProperty]
    public partial string Email { get; set; } = string.Empty;      // generated: getter, setter, PropertyChanged

    [ObservableProperty]
    public partial string? EmailError { get; set; }

    partial void OnEmailChanged(string value) => EmailError = null; // generated hook: runs after Email changes

    [RelayCommand]                                                  // generated: public IAsyncRelayCommand LoginCommand
    private async Task LoginAsync() { … }
}
```

`partial` is required because the generator writes the other half of the property and the command at build time.

## 4. One tap, end to end (the data flow)

Follow the real sign-in flow; every name below exists in the repository:

```
User types an email
  └─► Entry.Text changes ─► (TwoWay binding) ─► LoginViewModel.Email = "…"
                                                 └─► OnEmailChanged ─► EmailError = null ─► (binding) the red message disappears
User taps "Sign in"
  └─► AppButton ─► LoginCommand.Execute()        (the command the button is bound to)
        └─► LoginViewModel.LoginAsync()
              ├─ Validate.Required / Validate.Email      (Core: pure rules)
              ├─ IsBusy = true  ─► (binding) button shows a spinner
              ├─ await AuthFacade.LoginAsync(email, password)
              │     └─ IAuthRepository.LoginAsync ─► IApiClient.PostAsync ─► HTTP
              │           (FakeAuthRepository while the API doesn't exist)
              │     └─ SessionStore.StartAsync ─► tokens saved, CurrentUser set
              ├─ error? ─► EmailError / FormError set ─► (binding) messages appear, form shakes
              └─ ok ─► navigation.GoToRootAsync(Routes.Main) ─► Home tab
              finally IsBusy = false ─► spinner gone
```

Data goes **down** through bindings (ViewModel → View) and **up** through two-way bindings and commands (View →
ViewModel). The ViewModel goes **sideways** to services through interfaces. Nothing in the chain reaches "back up"
into the View.

## 5. Binding modes

| Mode | Direction | Used for |
|---|---|---|
| `OneWay` (default for most) | ViewModel → View | labels, visibility, colors |
| `TwoWay` (default for `Entry.Text`, `Switch.IsToggled`, …) | both | inputs |
| `OneTime` | once | values that never change |
| `OneWayToSource` | View → ViewModel | rare |

Components in this template declare their defaults (`FormField.Text` is two-way), so pages just write `{Binding X}`.

## 6. Commands instead of click handlers

`Clicked="OnClicked"` works, but puts logic in code-behind. A **command** keeps it in the ViewModel and adds two
things for free: `CanExecute` (the button disables itself) and, for async commands, protection against double taps
while running.

```xml
<ui:AppButton Text="Retry" Command="{Binding RetryCommand}" />
<ui:ListItem Command="{Binding OpenActivityCommand}" CommandParameter="{Binding .}" />   <!-- pass the row's item -->
```

## 7. Lists

- Bind `ItemsSource` to a collection and describe one row with a `DataTemplate`:
  ```xml
  <CollectionView ItemsSource="{Binding Orders}">
      <CollectionView.ItemTemplate>
          <DataTemplate x:DataType="vm:OrderRow">
              <ui:ListItem Title="{Binding Title}" Subtitle="{Binding Subtitle}" />
          </DataTemplate>
      </CollectionView.ItemTemplate>
  </CollectionView>
  ```
- Inside the template, `{Binding Title}` reads from **the row** (`OrderRow`), not the page. To reach the page's
  ViewModel from a row, `HomePage.xaml` shows the `RelativeSource AncestorType` pattern.
- **Replace** the list (`Orders = newList`) when data reloads; use `ObservableCollection<T>` only when items are
  added/removed one by one (chat, to-do). Details: [state-management.md §6](../state-management.md).

## 8. Where state lives (the short version)

| State | Lives in | Lifetime | Example |
|---|---|---|---|
| This page only (form fields, errors, "is refreshing") | **ViewModel** (transient) | while the page exists | `LoginViewModel.Email` |
| A feature, shared by pages, survives navigation | **Facade** in Core (singleton) | app session | `HomeFacade.Summary`, `.State` |
| Who is signed in | `SessionStore` (singleton) | session | `SessionStore.CurrentUser` |
| Survives app restart, not secret | `Preferences` via a service | forever | theme, language |
| Survives restart, secret | `SecureStorage` via a service | forever | tokens |
| Survives restart, data | `ICacheStore` (SQLite) behind a repository | until sign-out | cached dashboard |

ViewModels are **transient** (a new one each time the page is created); facades are **singletons**. The ViewModel
subscribes to the facade when the page appears and unsubscribes when it disappears — otherwise the singleton keeps
the old page alive (a memory leak). `HomeViewModel.OnAppearingAsync` / `OnDisappearing` show the pattern.
Full guide: [state-management.md](../state-management.md).

## 9. The page lifecycle you use

`BasePage` forwards the page's lifecycle to the ViewModel so pages have no code-behind logic:

| When | ViewModel method | Do |
|---|---|---|
| Page becomes visible (every time) | `OnAppearingAsync()` | subscribe, load data (`await Home.LoadAsync()`) |
| Page hidden | `OnDisappearing()` | unsubscribe, cancel work |

Don't load data in a ViewModel's constructor: it runs before the page is shown and can't be awaited.

## 10. Threads

UI objects may only be touched on the **main (UI) thread**. `await` in a ViewModel returns to the UI thread
automatically, so normal code is fine. Events raised from background threads (connectivity, push) must hop back with
`MainThread.BeginInvokeOnMainThread(...)` — `ConnectivityService` does that before raising `Changed`.
Core classes use `ConfigureAwait(false)` because they never touch UI.

## 11. Testing

Because the ViewModel and the facade are plain classes, the logic is unit-tested without a device:
`tests/AppTemplate.Core.Tests/HomeFacadeTests.cs` creates a `HomeFacade` with a fake repository and a fake clock and
asserts on `State` and `Summary`. That is the payoff of MVVM.

## Try it

1. In `LoginViewModel`, add `[ObservableProperty] public partial bool RememberMe { get; set; }` and bind a `Switch`
   to it on `LoginPage.xaml`. Set a breakpoint in the generated `OnRememberMeChanged` (write the partial method) and toggle.
2. Remove `x:DataType` from `LoginPage.xaml` and build: note the binding warnings that appear. Put it back.
3. Read `HomeFacadeTests.Offline_first_load_shows_what_the_repository_cached` and explain the flow in your own words.

Next: [03 — How the app runs on four platforms](03-how-the-app-runs.md).
