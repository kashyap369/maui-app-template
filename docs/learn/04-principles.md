# 04 — Principles in this codebase

The template is opinionated on purpose. This chapter names each principle and points at the files where it is
applied, so you can recognise it, keep it, and explain it to your team.

## 1. Component-Driven Development (CDD) + Atomic Design

**Idea:** build the UI bottom-up from small, independent, reusable components; screens are assembled, not drawn.

```
Atoms ──────► Molecules ─────────► Organisms ─────────► Layouts ────────► Pages
AppButton     FormField            LoginForm            ScreenLayout       LoginPage
AppEntry      (label+entry+error)  (alert+fields+button) AuthLayout        HomePage
AppIcon       ListItem             StateView                               SettingsPage
```

| Rule | Why | Where |
|---|---|---|
| Decide the level with a test, pick the smaller one when unsure | small pieces recombine; big ones don't | [atomic-design.md §1](../atomic-design.md) |
| Components are **dumb**: data in through properties, actions out through commands | the same `LoginForm` works with any API, any page | `Components/Organisms/Forms/LoginForm.xaml.cs` |
| No bindings or `BindingContext` inside components | a component never steals the page's data context | `propertyChanged` callbacks in every component |
| Variants, not copies (`Tone`, `Size`, `Variant`) | one `AppButton`, not `RedButton` + `SmallButton` | [atomic-design.md §2, §5](../atomic-design.md) |
| Every component appears in the **Gallery** in all states | you see it before a page needs it (our Storybook) | `Features/Gallery/` |

Pages contain **no styling decisions**: they only arrange components and bind them. That is why every screen of
every app built from the template looks consistent.

## 2. Design tokens

**Idea:** every visual decision (color, spacing, radius, size, font) is a named value, defined once.

```
Level 1  Palette.xaml       Brand500 = #6366F1, Neutral50 = …           raw values — never used directly
Level 2  Light/DarkTheme    Primary → Brand600, Surface → White, …      purpose-named; swapped at runtime
Level 3  Styles.xaml        TextBody, TextBodyStrong, button styles     what components use
         Tokens.xaml        Space4 = 16, RadiusMd = 10, FontSizeMd = 16 non-color tokens
```

- Rebrand = change the Brand scale in `Palette.xaml`. Dark mode = a second Level-2 file with the same keys.
- Components read colors with `{DynamicResource Primary}` / `SetDynamicResource` (follows theme changes) and sizes
  with `{StaticResource Space4}` (fixed).
- Per-instance overrides fall back to tokens: `this.SetColor(prop, customColor, "Primary")` in `Components/Foundation.cs`
  uses the custom color if set, else the token.
- **No hex values in components or pages.** Ever. [design-system.md](../design-system.md) has the details.

Web analogy: Level 1 = Tailwind's color scale, Level 2 = CSS variables like `--color-primary`, Level 3 = utility/component classes.

## 3. SOLID, with the real classes

### S — Single Responsibility: one reason to change

| Class | Its one job | It does NOT |
|---|---|---|
| `HomeRepository` (Core) | call `GET dashboard/summary` | cache, decide UI state |
| `CachedHomeRepository` (Core) | add a disk cache around any Home repository | call HTTP itself |
| `HomeFacade` (Core) | hold dashboard state, decide when to (re)load | know about pages or colors |
| `HomeViewModel` (app) | map data to display rows, expose commands | call HTTP |
| `HomePage.xaml` | arrange components | contain logic |
| `Validate` (Core) | return an error message or null | show anything |

When a class starts doing two of these, split it.

### O — Open/Closed: extend without editing

- **Decorator:** caching was added to Home by *wrapping* the repository (`CachedHomeRepository`), not by editing
  `HomeRepository`. Registration in `MauiProgram.AddCore` chooses the combination.
- **Variants:** a new look for a button is a new `Variant`/`Tone` value, not a new class or an `if` in every page.
- **Hooks:** `OfflineBanner` extends `InlineAlert` through its protected `ShouldShow` hook instead of copying it.
- **Tables:** new deep links are one `.Map(...)` line in `DeepLinkService.CreateRouter`; new languages one line in
  `Languages.Supported` plus a `.resx` file.

### L — Liskov Substitution: any implementation works where the interface is expected

`FakeHomeRepository`, `HomeRepository` and `CachedHomeRepository` are interchangeable behind `IHomeRepository`;
`InMemoryCacheStore` and `SqliteCacheStore` behind `ICacheStore`. That only works because every implementation keeps
the **contract**: repositories return `ApiResult<T>` and never throw for HTTP problems; cache stores treat any storage
error as a miss. The tests exercise the contract with different implementations.

### I — Interface Segregation: small interfaces

Device features are four interfaces, not one `IDeviceService`: `IPermissionService`, `IMediaService`, `IShareService`,
`ILauncherService` (`AppTemplate.Core/DeviceServices`). `IConnectivityService` is one property and one event. A
ViewModel that shares text depends on `IShareService` only — and a test fakes only that.

### D — Dependency Inversion: depend on abstractions, wire in one place

- **Core declares, the app implements:** `ICrashReporter` → `LocalCrashReporter`, `IConnectivityService` →
  `ConnectivityService`, `ITokenStore` → `SecureTokenStore`, `IAnalytics` → `DebugAnalytics`.
- ViewModels use `INavigationService` and `IDialogService`, never `Shell.Current` or `DisplayAlert` directly.
- **One composition root:** `MauiProgram.cs`. Swapping Sentry for the local crash reporter, Firebase for the debug
  analytics or the real API for fakes is one line there.

## 4. Reuse and shared logic

| Level | What is shared | Where |
|---|---|---|
| Across **platforms** | all business logic, API, validation, state, cache, deep-link matching | `AppTemplate.Core` (plain .NET, compiled once) |
| Across **apps** | the template itself, renamed by `scripts/new-app.ps1`; improvements ported back ([rules.md §10](../rules.md)) | this repository |
| Across **components** | `Foundation.cs` (`Tone`, `ControlSize`, `SetColor`), `FieldBase` (label + control + error), `FramedInputBase` (input frame), `IconMirroring` | `Components/` |
| Across **screens** | layouts (`ScreenLayout`, `AuthLayout`), `StateView` (loading/content/empty/error), `BasePage`, `ViewModelBase` | `Layouts/`, `Common/` |
| Across **features** | facades and `SessionStore` (singletons) instead of passing data between pages | Core |

**The Core test:** *"Could I unit-test this with `dotnet test`, with no device?"* If yes, it belongs in Core. Core has
no MAUI references, so it could even be reused by a Blazor or console app.

## 5. Other rules you will meet everywhere

| Principle | In practice | Where |
|---|---|---|
| **Results, not exceptions**, for expected failures | `ApiResult<T>` with `ApiErrorKind`; exceptions mean bugs | `Core/Api/ApiResult.cs` |
| **Every screen has four states** | `ScreenState` enum + `StateView`: Loading, Content, Empty, Error | `Core/Common/ScreenState.cs` |
| **Fail safe** | a broken cache, analytics or crash reporter never crashes the app | `SqliteCacheStore`, `CrashLogger` |
| **Fakes first** | the UI is built against fake repositories before the API exists | `Fake*Repository`, `AppSettings.UseMockApi` |
| **Immutable DTOs** | `record` types mirror the API contract | `*Models.cs` |
| **YAGNI** | push is an interface + design until an app needs a provider | `Core/Push/IPushService.cs` |
| **Untrusted input stays untrusted** | deep-link parameters and push payloads are validated; a link never performs an action | `DeepLinkRouter` |
| **Consistency over cleverness** | one way to do each thing; [rules.md](../rules.md) is the checklist | |

## 6. Anti-patterns this template avoids

| Don't | Because | Do instead |
|---|---|---|
| Call `HttpClient` from a ViewModel | untestable, duplicates error handling | repository → `IApiClient` |
| Put logic in `.xaml.cs` | can't be tested, hard to reuse | ViewModel / facade |
| Hard-code `#4F46E5` or `Margin="13"` | breaks theming and consistency | tokens |
| Copy a component to change its color | two components to maintain forever | add a variant / `…Color` override |
| Keep shared data in a page's ViewModel | lost on navigation, duplicated across pages | a facade |
| Subscribe a page to a singleton and never unsubscribe | memory leak | `OnAppearingAsync` / `OnDisappearing` |
| Use booleans `IsLoading`, `HasError`, `IsEmpty` | impossible combinations | `ScreenState` |
| Ask for permissions at startup | users deny them | ask right before the feature |

Next: the hands-on [tutorials](tutorials/README.md), then [guide.md](../guide.md) to build a full feature.
