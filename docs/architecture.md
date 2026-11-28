# Architecture

## 1. Two projects, one direction

```
AppTemplate (MAUI app)  ──references──►  AppTemplate.Core (net10.0)
        UI, platform, navigation                  logic, data, state
```

- **AppTemplate.Core** has **no MAUI dependency**. Everything that can be tested without a device lives here:
  API client, DTOs, repositories, facades, session, validation, settings. `dotnet test` runs it in seconds.
- **AppTemplate** (the app) contains what needs MAUI: XAML, components, layouts, pages, ViewModels, services
  that wrap device APIs (SecureStorage, Preferences, Shell, toasts), platform code.
- Core never references the app. If Core needs something from the platform (token storage, for example), it
  declares an interface (`ITokenStore`) and the app implements it (`SecureTokenStore`).

**Rule of thumb:** *if you want to unit-test it, it belongs in Core.* Keep ViewModels thin so this stays true.

ASP.NET developers can map it like this:

| ASP.NET Core | This template |
|---|---|
| `Program.cs` | `MauiProgram.cs` |
| `appsettings.json` | `Config/AppEnvironment.cs` → `AppSettings` |
| Middleware | `DelegatingHandler` (`AuthHeaderHandler`) |
| Controller / Razor Page | Page (`.xaml`) + ViewModel |
| Application service | Facade (`HomeFacade`) |
| Repository | Repository (`HomeRepository`) |
| DTO | `*Models.cs` records |
| `ProblemDetails` | `ApiError` (parsed from your API's ProblemDetails) |

## 2. Layers and responsibilities

```
┌─────────────────────────────────────────────────────────────────────────┐
│ Page (XAML)            layout + components + bindings. No logic.        │
│   x:DataType="vm:HomeViewModel"                                          │
├─────────────────────────────────────────────────────────────────────────┤
│ ViewModel              page state (fields, errors, IsRefreshing),        │
│   : ViewModelBase      commands, DTO → display-model mapping,            │
│                        navigation/dialog calls via interfaces            │
├─────────────────────────────────────────────────────────────────────────┤
│ Facade (Core)          feature state shared across pages, caching,       │
│   : ObservableObject   ScreenState, orchestration of repository calls    │
├─────────────────────────────────────────────────────────────────────────┤
│ Repository (Core)      one method per endpoint. Real (HTTP) or Fake.     │
├─────────────────────────────────────────────────────────────────────────┤
│ IApiClient (Core)      HTTP, JSON, timeouts, errors → ApiResult<T>       │
│   + AuthHeaderHandler  bearer token, 401 → session expired               │
└─────────────────────────────────────────────────────────────────────────┘
```

Who may call whom (never skip a layer, never call upward):

| From | May use | Must not use |
|---|---|---|
| Component (atom/molecule/organism) | other components, tokens, `Animations` | services, ViewModels, Core features, HTTP |
| Layout | components | services, data |
| Page code-behind | its own visuals (view-only animations) | business logic, services |
| ViewModel | facades, `SessionStore`, `INavigationService`, `IDialogService`, `IToastService`, `Validate` | `IApiClient`, repositories, `HttpClient`, `Shell.Current` |
| Facade | repositories, `SessionStore`, `AppSettings`, `TimeProvider` | MAUI types, ViewModels |
| Repository | `IApiClient`, `ApiEndpoints` | state, UI |

## 3. Request flow — a concrete trace

User opens the Home tab:

1. `HomePage.OnAppearing` (from `BasePage`) → `HomeViewModel.OnAppearingAsync()`.
2. ViewModel subscribes to `HomeFacade.PropertyChanged`, calls `Home.LoadAsync()`.
3. Facade: cache fresh? return. Otherwise cancel any in-flight load, set `State = Loading` (first load only).
4. Facade → `IHomeRepository.GetSummaryAsync(ct)` → `IApiClient.GetAsync<DashboardSummary>("dashboard/summary")`.
5. `AuthHeaderHandler` adds `Authorization: Bearer …`; the response comes back.
6. `ApiClient` returns `ApiResult<T>.Ok(data)` or `ApiResult<T>.Fail(ApiError)` — it never throws for HTTP/network problems.
7. Facade sets `Summary`, `State = Content | Empty | Error`.
8. ViewModel maps DTOs → display records (`StatTile`, `ActivityRow`) — icons are chosen here, not by the API.
9. XAML: `StateView State="{Binding Home.State}"` swaps skeleton → content with a fade.

## 4. Dependency injection

Everything is registered in `MauiProgram.cs`, split into three methods:

| Method | Registers | Lifetime |
|---|---|---|
| `AddPlatform` | `IPreferences`, `ISecureStorage`, `TimeProvider`, `ThemeService`, navigation/dialog/toast services, `ITokenStore` | Singleton |
| `AddCore` | `AppSettings`, `SessionStore`, `HttpClient` + `AuthHeaderHandler`, `IApiClient`, repositories (real **or** fake), facades | Singleton |
| `AddFeatures` | `AppShell`, every Page and ViewModel | Shell singleton, pages/VMs transient |

- **Singletons** hold app/feature state (session, facades) and stateless services.
- **Transient** pages and ViewModels: Shell creates a page the first time its route is shown and keeps it;
  pushed pages are created fresh every time.
- Shell resolves pages from DI because they are registered; constructor injection works on pages and ViewModels.
- Real vs fake repositories are chosen in **one** place by `AppSettings.UseMockApi`.

## 5. Navigation

Shell with string routes. Constants live in `Routes.cs`.

```
startup  ──►  login  ──►  main (TabBar)
                            ├── home
                            ├── gallery
                            └── settings
```

- **Root routes** (declared in `AppShell.xaml`) are navigated with `GoToRootAsync(route)` → `//route`, which
  replaces the stack (login → main, sign-out → login).
- **Pushed routes** (detail pages) are registered in `AppShell.xaml.cs` with `Routing.RegisterRoute` and navigated
  with `GoToAsync(route, parameters)`. Receive parameters by implementing `IQueryAttributable` on the ViewModel
  (see [guide.md](guide.md) §5).
- ViewModels use `INavigationService`, never `Shell.Current`, so they stay testable.
- `GoToRootAsync` is dispatched on the UI queue: navigating while Shell is still building a page throws
  "Pending Navigations still processing" (found and fixed on Windows; see [memory.md](memory.md)).
- Pages hide the native nav bar (`BasePage`); `ScreenLayout` draws `AppHeader` with a back button instead, so the
  header looks identical on all platforms.

## 6. Errors

| Kind of failure | Where it is handled | What the user sees |
|---|---|---|
| Validation (client) | ViewModel with `Validate.*` | Message under the field (`FormField.Error`) |
| Validation (server, 400/422 ProblemDetails) | `ApiError.For("field")` in the ViewModel | Message under the matching field, else `InlineAlert` |
| Network / timeout / 5xx | `ApiClient` → `ApiError` → facade sets `State = Error` | `StateView` error state with Retry (or stale data kept) |
| 401 on an authenticated call | `AuthHeaderHandler` → `SessionStore.ExpireAsync()` → `App` | Back to login + "session expired" toast |
| Bug (unhandled exception) | `CrashLogger` (AppDomain, TaskScheduler, WinUI) | Crash, with `{AppData}/logs/crash.log` written |

`ApiClient` **does not throw** for HTTP or network problems; callers branch on `result.IsSuccess`. Exceptions mean
bugs. `async void` is allowed only for event handlers, and those must catch (see `BasePage.OnAppearing`).

## 7. Session lifecycle

```
App start → StartupPage → AuthFacade.TryRestoreSessionAsync()
              token in SecureStorage?  ── no ──► //login
              └ yes → GET auth/me ok? ── no ──► clear token, //login
                                     └ yes ──► SessionStore.CurrentUser = user, //main
Login     → AuthFacade.LoginAsync → SessionStore.StartAsync(tokens + user) → //main
Sign out  → SessionStore.SignOutAsync ─┐
401       → SessionStore.ExpireAsync  ─┴► Ended event → App: reset facades, //login (+ toast if expired)
```

One place (`App.xaml.cs`) reacts to the session ending. Every per-user cache must be reset there.

## 8. Theming

`App.xaml` merges `Styles.xaml` and one **theme dictionary** (`LightTheme` or `DarkTheme`). `ThemeService` swaps
the theme dictionary at runtime and persists the choice; everything that uses `{DynamicResource}` updates live.
Full details in [design-system.md](design-system.md).

## 9. Configuration

`Config/AppEnvironment.cs` creates `AppSettings` per build configuration:

- **Debug** → `http://localhost:5000/api/` (`10.0.2.2` on the Android emulator), `UseMockApi = true`.
- **Release** → your production URL, `UseMockApi = false`.

Need staging? Add a build configuration (or an `#if STAGING` symbol) and a branch in `AppEnvironment`. Never put
secrets in the app: anything shipped in an app binary is public.
