# Rules

The conventions every change follows. They are strict on purpose: consistency is what lets you (and AI assistants)
move fast in any app built from this template. If a rule is wrong, change it here first, then the code.

## 1. Structure

1. **Core has no MAUI.** `AppTemplate.Core` references nothing from `Microsoft.Maui.*`. If it needs the platform,
   declare an interface in Core and implement it in the app.
2. **Feature slices.** Each feature has one folder in each project:
   `Core/Features/<Feature>/` (`<Feature>Models.cs`, `<Feature>Repository.cs`, `<Feature>Facade.cs`) and
   `App/Features/<Feature>/` (`<Name>Page.xaml(.cs)`, `<Name>ViewModel.cs`). No `Views/` + `ViewModels/` split.
3. **Shared UI only in `Components/` and `Layouts/`.** A component used by one feature can live in that feature's
   folder until a second feature needs it, then it moves to `Components/`.
4. **One public type per file**, file name = type name. (Small related records/enums may share a `*Models.cs`.)
5. **Folder = namespace.** No exceptions.

## 2. Naming

| Thing | Convention | Example |
|---|---|---|
| Atoms that wrap a native control | `App` prefix | `AppButton`, `AppEntry`, `AppIcon` |
| Other components | Plain noun, unique across the kit | `FormField`, `StatCard`, `StateView` |
| Pages / ViewModels | `<Name>Page`, `<Name>ViewModel` | `OrdersPage`, `OrdersViewModel` |
| Core feature types | `<Feature>Facade`, `I<Feature>Repository`, `<Feature>Repository`, `Fake<Feature>Repository` | `HomeFacade` |
| Look enums | `<Component>Variant` | `ButtonVariant`, `IconButtonVariant` |
| Shared customization | `Tone`, `ControlSize` (`Size`), `TileShape` (`Shape`), `…Color` | never invent a per-component size or tone enum |
| Async methods | `…Async` | `LoadAsync` |
| Commands | method `SaveAsync` → generated `SaveCommand` | `[RelayCommand] private Task SaveAsync()` |
| Routes | kebab-case constants in `Routes.cs` | `"order-details"` |
| Tokens | PascalCase, purpose not value | `Primary`, `Space4`, never `Blue` or `Padding16` |

## 3. Components

1. **Dumb.** Inputs via `BindableProperty`, outputs via `ICommand`/events. No services, no `Shell`, no HTTP, no feature models.
2. **No internal bindings, never set `BindingContext`** inside a component. Push values in `propertyChanged`.
3. **Variants over copies** — new look = new `Variant` value; new size = `Size`; never a near-duplicate component.
4. **Tokens only.** Colors via `DynamicResource` semantic keys; sizes/spacing/fonts via `StaticResource` tokens. No hex,
   no magic numbers (small structural numbers inside a component, like an icon tile of 36, are acceptable).
5. **Accessible.** ≥ 44pt touch targets; icon-only = `Description` required; inputs named via `Description`/`Title`;
   decorative visuals hidden from screen readers. The name goes on the view that is tapped (the native control or the
   view with the gesture), not on a wrapper (G8, G36). A bare native `Switch` / `Slider` / picker on a page needs a
   `SemanticProperties.Description` — prefer the kit's `SwitchRow` / fields, which name it for you. Text must survive
   a 200 % system font (wrap, or end in "…"; never a fixed height on text).
6. **Animate transforms/opacity only**, use `Motion` tokens, stop endless animations on `Unloaded`.
7. **Customization contract.** Sizable → `Size` (`ControlSize`); colored → `Tone` and/or `AccentColor`/`ContentColor`
   (or a specific `…Color`) applied with `SetColor` so unset = token; shaped → `CornerRadius`. Same names as the rest of the kit.
8. **In the Gallery** (its level's page) with every variant, state and customization before it's considered done.
9. New category folder → register it in `Components/XmlnsDefinitions.cs`.

## 4. Pages and ViewModels

1. Page = `common:BasePage` + one Layout + components + bindings. **`x:DataType` on the page and on every
   `DataTemplate`** (compiled bindings). Bindings to an ancestor VM use
   `Source={RelativeSource AncestorType={x:Type vm:X}}, x:DataType=vm:X`.
2. Code-behind: constructor (`InitializeComponent(); BindingContext = viewModel;`) and view-only animation handlers. Nothing else.
3. ViewModels inherit `ViewModelBase`, use `[ObservableProperty]` partial properties and `[RelayCommand]`.
4. Load data in `OnAppearingAsync`, never in constructors. Unsubscribe in `OnDisappearing`.
5. ViewModels never use `IApiClient`, repositories, `HttpClient` or `Shell.Current` — use facades and the
   `INavigationService` / `IDialogService` / `IToastService` interfaces.
6. Map DTOs to display models in the ViewModel. UI decisions (icons, colors, formatting) don't go into DTOs.

## 5. Data, state and errors

1. Request path: ViewModel → Facade → Repository → `IApiClient`. Never skip a layer.
2. Every endpoint path lives in `ApiEndpoints`. Every DTO (request, response, cached value) is registered in
   `AppJsonContext` — there is no reflection fallback, an unregistered type throws `NotSupportedException`.
3. Every repository has a `Fake…` implementation so UI work never waits for the backend.
4. `ApiClient` returns `ApiResult<T>`; **don't throw for expected failures**. Exceptions = bugs.
5. Data screens use `ScreenState` + `StateView` (loading / content / empty / error). No `IsLoading`+`HasError` pairs.
6. Facades: cancel previous requests, cache with `AppSettings.CacheDuration`, keep stale data on refresh errors, and
   expose `Reset()` — called from `App` when the session ends.
7. Secrets only in `ITokenStore` (SecureStorage). Never in Preferences, logs or source code.
8. Validation rules live in `Core/Validation`; validate on submit, clear the field error on edit; map server field
   errors with `ApiError.For("field")`.

## 6. Async

1. `async`/`await` all the way. Never `.Result`, `.Wait()`, `GetAwaiter().GetResult()` in app code.
2. `async void` only for event handlers, always wrapped in try/catch.
3. Core infrastructure (`ApiClient`, repositories) uses `ConfigureAwait(false)`; facades and ViewModels don't.
4. Every network call accepts a `CancellationToken`.

## 7. Dependency injection

1. Everything is registered in `MauiProgram.cs` (`AddPlatform` / `AddCore` / `AddFeatures`).
2. Singletons: services, stores, facades, repositories. Transient: pages and ViewModels.
3. No `new` for services, no service locator (`IPlatformApplication.Current.Services`) in app code.

## 8. Testing

1. Every facade, validation rule and non-trivial mapping in Core has unit tests.
2. Tests use fakes (`Fake…Repository`, `InMemoryTokenStore`, a manual `TimeProvider`), never the network.
3. Name tests as behavior sentences: `Fresh_cache_is_not_refetched_but_force_and_stale_are`.

## 9. Quality gates (before saying "done")

- [ ] `dotnet build -f net10.0-windows10.0.19041.0` → 0 warnings
- [ ] `dotnet build -f net10.0-android` → 0 warnings
- [ ] `dotnet test` → all green (both `tests/AppTemplate.Core.Tests` and `tests/AppTemplate.Tests`)
- [ ] Gallery updated (for component changes); checked in light and dark
- [ ] Docs updated if a rule/pattern changed; `docs/memory.md` session entry added

## 10. Git

- Branch per feature (`feature/orders`), small commits with imperative messages (`Add orders list page`).
- Never commit `bin/`, `obj/`, keystores, certificates or real API keys (`.gitignore` covers build output).
- The template and each app are separate repositories; improvements found in an app are ported back to the template
  deliberately (and logged in both `memory.md` files).
- `main` is always green: CI (`.github/workflows/ci.yml`) builds Windows + Android with warnings as errors and runs
  the tests on every push and PR. The macOS job (iOS + Mac Catalyst) is informational until promoted.

**Releasing the template**

1. Move the `[Unreleased]` items in `CHANGELOG.md` under a new version heading (SemVer: breaking component API →
   minor while `0.x`, major after `1.0`).
2. Bump `TemplateInfo.TemplateVersion` (`src/AppTemplate.Core/Config/TemplateInfo.cs`) to the same number.
3. Commit, then tag and push: `git tag v0.4.0` → `git push origin main --tags`. CI runs on the tag.

**Porting improvements back from an app**

An app starts from a template version (`TemplateInfo.TemplateVersion`, printed by `new-app.ps1`). When the app fixes
or adds something generic (a component, a gotcha, a token, a service):

1. **Is it generic?** Only port what every app would want. App-specific branding, features and endpoints stay.
2. **Rename back.** The app's code uses its own name; replace `<AppName>` with `AppTemplate` (namespaces, paths).
3. **Port on a branch** in the template repo (`port/<what>`), one concern per PR. Copy the files, don't merge
   histories — the app and template repos share no git history after `new-app.ps1`.
4. **Meet the template's bar:** customization contract, Gallery section, catalog row (docs/atomic-design.md), tests,
   0 warnings on both builds.
5. **Log it** in the template's `CHANGELOG.md` `[Unreleased]` and `docs/memory.md` (gotchas go to the Gotchas table),
   and note "ported to template vX.Y.Z" in the app's `docs/memory.md`.
6. **Pulling template updates into an app** works the other way: in the template repo, `git diff v<app's version>
   v<new> -- src/AppTemplate/Components` shows what changed; apply the parts you want by hand, then bump the app's
   `TemplateVersion`.

## Checklists

**New atom / molecule / organism**
1. Level via the decision test (atomic-design.md §1); check the catalog for an existing component to extend.
2. `Components/<Level>/<Category>/<Name>.xaml(.cs)` or `<Name>.cs`; namespace = folder; xmlns registered.
3. BindableProperties + `propertyChanged`; two-way where it edits; commands out.
4. Tokens, accessibility, motion rules.
5. Customization contract; Gallery page section; catalog row in `docs/atomic-design.md`.

**New page**
1. `Features/<Feature>/<Name>Page.xaml(.cs)` + `<Name>ViewModel.cs`.
2. Layout (`ScreenLayout`/`AuthLayout`), `StateView` for data, compiled bindings.
3. Route constant (unique across areas); add it to its area in `Areas/AppAreas.cs`: a menu page (`Pages`) or a pushed page (`Routes`) with its `Access` ([roles-and-areas.md](roles-and-areas.md)).
4. Register page + ViewModel in `AddFeatures`.

**New feature (data)**
1. Core: models (+ `AppJsonContext`), endpoints, repository + fake, facade, tests.
2. Register repository (real/fake) + facade in `AddCore`; `Reset()` in `App` on session end.
3. App: ViewModel(s) + page(s) as above.
4. `docs/memory.md` entry.

## 11. Scaffolding

- New feature: `./scripts/new-feature.ps1 -Name Orders [-Item Order] [-Title "My orders"] [-Route my-orders] [-WhatIf]`.
- New component: `./scripts/new-component.ps1 -Level Molecule -Category Cards -Name PriceTag [-Xaml] [-WhatIf]`.
- Both insert at `// [scaffold] ...` / `<!-- [scaffold] ... -->` marker lines. Keep those lines; if one is lost,
  the script stops and names the file.
- Generated code is a starting point that already builds: replace the sample DTO / fake data / sample body, then the
  normal checklists above still apply (Gallery variants, catalog row, translations, tests).
- Snippets: `bp`, `bp2`, `bpcolor`, `obs`, `cmd` (VS Code automatic; Visual Studio: import tools/snippets/AppTemplate.snippet).

## 12. Tests for the app (not only Core)

- `tests/AppTemplate.Tests` runs ViewModels and components on plain `net10.0` (the app has a test-only `net10.0`
  target). Test components through public properties and `GetVisualTreeDescendants()`; simulate taps with the
  gesture's command and clicks with `Button.SendClicked()` (helpers in `TestSupport.cs`).
- Components that use `{StaticResource}` need `AppResources.Ensure()` first (loads the real token files).
- Platform-only APIs (`SemanticScreenReader`, `Preferences`, `MainThread`…) throw there: go through a seam
  (`ScreenReader.Announce`, a service interface) so the code stays testable.
- Changing a color token? `TokenContrastTests` must stay green in both themes.
