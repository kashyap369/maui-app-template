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
| `AddFeatures` | `AreaRouter` (+ `IAreaNavigator`), every Page and ViewModel | router singleton, pages/VMs transient |

- **Singletons** hold app/feature state (session, facades) and stateless services.
- **Transient** pages and ViewModels: Shell creates a page the first time its route is shown and keeps it;
  pushed pages are created fresh every time.
- Shell resolves pages from DI because they are registered; constructor injection works on pages and ViewModels.
- Real vs fake repositories are chosen in **one** place by `AppSettings.UseMockApi`.

## 5. Navigation

Shell with string routes. Constants live in `Routes.cs`; **which page belongs where and who may open it** lives in
`Areas/AppAreas.cs`. Each **area** (public, member, admin, manager, accountant) is its own Shell built by `AreaShell`;
`AreaRouter` swaps `Window.Page` between them. Full story: [roles-and-areas.md](roles-and-areas.md).

```
Public shell:  startup ──► landing ──► login / register            (guests)
       │ sign-in / session restored → AreaRouter.EnterAsync (last-used area if still allowed, else the first allowed)
       ▼
Admin | Manager | Accountant shell (sidebar)    or    Member shell (tabs: home, gallery, settings)
```

- **Menu pages** (an area's `Pages`) are that Shell's roots, navigated with `GoToRootAsync(route)` → `//route`.
  Moving between areas goes through `IAreaNavigator` (`EnterAsync`, `SwitchAsync`, `ShowPublicAsync`, `GoHomeAsync`).
- **Pushed routes** (an area's `Routes`, each with an `Access` rule) are registered once with `Routing.RegisterRoute` and navigated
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
| Offline | Facade checks `IConnectivityService.IsOnline` **before** calling the API | Cached data + `OfflineBanner`; or `StateView` error with the offline message on a first load. Reloads by itself when back online |
| 401 on an authenticated call | `AuthHeaderHandler` → `ITokenRefresher` (once, single-flight) → retry | Nothing, when the refresh works |
| 401 and the refresh is **rejected** | `AuthHeaderHandler` → `SessionStore.ExpireAsync()` → `App` | Back to login + "session expired" toast |
| 401 and the refresh is **unavailable** (offline / 5xx) | session kept, caller gets `ApiErrorKind.Unauthorized` | Normal error state; user stays signed in |
| Bug (unhandled exception) | `CrashLogger` (AppDomain, TaskScheduler, WinUI) → `ICrashReporter` | Crash; `LocalCrashReporter` writes `{AppData}/logs/crash.log` |

### Refresh tokens

```
request ─► AuthHeaderHandler: add "Bearer <access>" ─► API ─► 401?
                 │ no ──► return response
                 └ yes ─► TokenRefresher.RefreshAsync(failedToken)   (SemaphoreSlim: one refresh at a time)
                            ├ token already changed by a concurrent call ──► Refreshed (no API call)
                            ├ POST auth/refresh {refreshToken} via a client WITHOUT AuthHeaderHandler
                            │    200 {accessToken, refreshToken?} ──► save (keep old refresh token if none sent) ──► Refreshed
                            │    401/403/400/404 or no refresh token ──► Rejected  ──► session expires
                            │    network / timeout / 5xx            ──► Unavailable ──► session kept, 401 returned
                 Refreshed ─► clone the request (body buffered up front) with the new token ─► API
                              401 again ──► session expires (account revoked)
```

Backend contract: `POST auth/refresh` body `{ "refreshToken": "..." }` → `{ "accessToken": "...", "refreshToken": "..." | null }`
(`RefreshRequest` / `AuthTokens` in `AuthModels.cs`). Route in `ApiEndpoints.Auth.Refresh`.

### Connectivity

`IConnectivityService` (Core/Network) → `ConnectivityService` (MAUI `Connectivity`, `Internet` only = online; a
captive portal counts as offline). `Changed` is raised on the UI thread. Pattern for a facade, as in `HomeFacade`:
skip the call when offline and keep cached data; subscribe to `Changed` in the (singleton) facade and reload when
back online if the screen was showing an error or stale data. Pages show `<ui:OfflineBanner IsOffline="{Binding IsOffline}" />`
inside their content; the ViewModel subscribes in `OnAppearingAsync` and unsubscribes in `OnDisappearing`.
Tests use `FakeConnectivityService.Set(false)`.

### Logging and crash reporting

- **Logging:** inject `ILogger<T>` (Core classes take it as an optional last parameter and fall back to `NullLogger`,
  so tests don't need it). Log *kinds and status codes*, never tokens, passwords, emails or response bodies.
  Debug builds write to the debugger output; Release has no provider until you add one.
- **Crashes:** `ICrashReporter` (Core/Diagnostics). Default `LocalCrashReporter` = crash.log + `ILogger`.
  `CrashLogger.Register()` hooks global handlers before DI exists; after `Build()`, `CrashLogger.Attach(reporter)`
  routes them to the registered reporter, and the reporter is tagged with the signed-in user **id** on every session change.
  **Swap to Sentry / Application Insights / Crashlytics:** implement `ICrashReporter` over the SDK and change the one
  `AddSingleton<ICrashReporter, …>` line in `MauiProgram.AddPlatform`. Report handled-but-unexpected exceptions
  with `reporter.Report(ex, "Where")`.

### Analytics

`IAnalytics` (Core/Diagnostics): `Screen(name)` + `Track(event, properties)` + `IsEnabled` (consent). `BasePage`
reports every page appearance (name = class without "Page"; override `ScreenName`). Event names live in
`AnalyticsEvents`. Default `DebugAnalytics` only logs and persists the consent flag; swap the one
`AddSingleton<IAnalytics, …>` line for Firebase / PostHog / Mixpanel. Never send personal data (emails, names,
typed text) as properties — send kinds and counts (`LoginFailed` sends `kind=Unauthorized`, not the email).

`ApiClient` **does not throw** for HTTP or network problems; callers branch on `result.IsSuccess`. Exceptions mean
bugs. `async void` is allowed only for event handlers, and those must catch (see `BasePage.OnAppearing`).

## 6a. Device services

ViewModels never call MAUI statics (`Permissions`, `MediaPicker`, `Share`, `Launcher`, `Browser`) directly:

| Interface (Core/DeviceServices) | App implementation (Services/DeviceServices.cs) | Notes |
|---|---|---|
| `IPermissionService` | `PermissionService` | `Granted` / `Denied` / `Blocked` (only Settings can fix); `OpenAppSettings()` |
| `IMediaService` | `MediaService` | Camera (asks permission) + library (system picker, no permission); result copied to the cache dir |
| `IShareService` | `ShareService` | Text/link or file through the OS share sheet |
| `ILauncherService` | `LauncherService` | In-app browser, external URL, email, dialer; returns `false` when unsupported |

Fakes for tests live next to the interfaces (`FakePermissionService`, `FakeMediaService`, `Recording…`). Platform
setup: Android `CAMERA` + `<queries>` (package visibility) in `AndroidManifest.xml`; iOS/Mac usage strings in
`Info.plist`. **Remove what your app doesn't use** — stores reject unexplained permissions. Demo: Settings → Change
photo / Share the app / Help & support. Ask for a permission right before the feature, never at startup.

## 6b. Localization

```
src/AppTemplate.Core/Resources/Strings.resx      English (neutral) — the typed Strings class is generated at build
src/AppTemplate.Core/Resources/Strings.hi.resx   one file per language (Hindi sample)
Core/Localization/Languages.cs                   Supported list + Resolve(choice, device) + Apply(culture)  (tested)
Services/LocalizationService.cs                  ILocalizationService: Preferences + LanguageChanged
```

- Strings live in **Core**, not the app: validation messages and facade messages (`HomeFacade.OfflineMessage`)
  are user-facing and are produced there. XAML reads them with `{x:Static res:Strings.Key}`.
- **Startup:** `MauiProgram` calls `ILocalizationService.Initialize()` right after `Build()`, before any XAML exists.
  "System" follows the device when its language is translated, else English.
- **Switching:** Settings → `SetLanguage(code)` → `LanguageChanged` → `AreaRouter.Reload(Routes.Settings)` builds a **new** Shell
  for the current area, sets `FlowDirection` (right-to-left for languages like Urdu/Arabic), pre-selects the Settings page
  with `AreaShell.Show` (no Startup page, no navigation race — G5), and swaps `Window.Page`. Pages are recreated, so
  `x:Static` text is re-read; no runtime binding per string. Singleton facades keep their data (no re-download).
- **Components** never read `Strings`: they have English defaults and text properties (`LoginForm.EmailLabel` …)
  that pages fill with translations. The kit stays reusable across apps.

## 6c. Push notifications (design — implement per app)

The template ships the **seam**, not a provider: `IPushService` (Core/Push) with `NoPushService` registered, and the
wiring around it (tap → deep link, unregister on sign-out). An app plugs a provider in with one registration.

```
App start / sign-in ─► push.RegisterAsync() ─► OS permission (Android 13+, iOS) ─► device token
                       └─► POST {api}/devices { token, platform, appVersion }      (your API stores token ↔ user)
Backend event ────────► FCM HTTP v1 API (Android directly; iOS through APNs, key uploaded to Firebase)
                        payload: notification { title, body } + data { "link": "apptemplate://orders/42" }
Device ───────────────► foreground: MessageReceived (show an in-app toast; the OS shows nothing)
                        background: OS shows it ─► user taps ─► MessageTapped ─► DeepLinkService.Receive(link)
Sign-out ─────────────► push.UnregisterAsync() + DELETE {api}/devices/{token}       (App.xaml.cs, session.Ended)
```

**Recommended provider:** Firebase Cloud Messaging for both platforms (one backend API, one token type), via
`Plugin.Firebase.CloudMessaging` (or `Shiny.Push`). Write `FirebasePushService : IPushService` and replace
`AddSingleton<IPushService, NoPushService>()` in `MauiProgram.AddPlatform`.

**Setup checklist (per app)**

| Where | What |
|---|---|
| Firebase console | Project, Android app (package id) → `google-services.json`; iOS app (bundle id) → `GoogleService-Info.plist`; upload the APNs auth key (.p8) |
| Android | `google-services.json` as `GoogleServicesJson` item; `POST_NOTIFICATIONS` permission (Android 13+, ask via `IPermissionService` → `AppPermission.Notifications`); a notification channel; default icon (monochrome) |
| iOS | `GoogleService-Info.plist` as `BundleResource`; `Entitlements.plist` → `aps-environment` (development/production); Push Notifications capability on the App ID; real device (simulator push is limited) |
| Your API | `POST/DELETE devices` (store per user, delete on 404/`UNREGISTERED` from FCM); send with the FCM HTTP v1 API using a service account |
| Payload | Keep personal data out of the visible text; put a deep link in `data.link`; the app opens it like any link (validated, needs sign-in) |

Rules: ask permission in context (after the user does something that benefits from notifications), not at first
launch; re-register on every start (tokens rotate); never trust the payload — it is only a pointer to data the app
fetches from the API.

> **Dialogs and toasts** (`IDialogService`, `IToastService`) render in the kit's `ConfirmSheet` / `ActionSheet` /
> `ToastHost` inside the page's `ScreenLayout` / `AuthLayout` (`IOverlayHost`, found by `Services/OverlayLocator`),
> so they look the same on every platform; pages without a layout get the native alert / toast.

## 6d. Deep links

```
apptemplate://gallery/atoms              custom scheme: works everywhere it is registered, no server setup
https://example.com/app/gallery/atoms    App Link (Android) / Universal Link (iOS): opens the app, falls back to the web
        │
        ▼ platform hook (MauiProgram.ForwardDeepLinks: Android OnCreate/OnNewIntent, iOS OpenUrl/ContinueUserActivity)
        │ or a tapped push notification (IPushService.MessageTapped)
DeepLinkService.Receive(url) ─► DeepLinkRouter.Match ─► DeepLinkInbox ─► opens when the app is ready AND signed in
                                (unknown / foreign / malformed → ignored)    (StartupViewModel, LoginViewModel)
```

- **Add a link:** one `.Map("orders/{id}", p => …route or null…)` line in `DeepLinkService.CreateRouter`. Return null
  for invalid values. Links require sign-in unless `requiresSignIn: false`.
- **Treat parameters as untrusted input.** A link only opens a page; it never deletes, pays or sends anything by
  itself — the user confirms on the page.
- **Scheme** = `AppSettings.DeepLinkScheme`, also in `MainActivity` `[IntentFilter]` and `Info.plist`
  `CFBundleURLSchemes` (iOS + Mac). `new-app.ps1` renames all of them.
- **https links** need the domain to vouch for the app: Android `https://<host>/.well-known/assetlinks.json` (package +
  signing SHA-256) and the commented `AutoVerify` filter in `MainActivity`; iOS `apple-app-site-association` +
  Associated Domains entitlement (`applinks:<host>`). Until then only the custom scheme is active.
- **Windows** (unpackaged) has no protocol activation; packaged (MSIX) apps can declare a protocol in the manifest.
  A link passed as the first command-line argument is routed (`MauiProgram.ForwardDeepLinks`), which is also what a
  registry protocol handler would pass: `AppTemplate.exe apptemplate://gallery/molecules`.
- **Test (Android emulator):** `adb shell am start -a android.intent.action.VIEW -d "apptemplate://gallery/atoms"`.
  iOS simulator: `xcrun simctl openurl booted "apptemplate://settings"`.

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
