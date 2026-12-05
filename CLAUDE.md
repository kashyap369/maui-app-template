# AppTemplate — AI Assistant Instructions

A **.NET MAUI (net10.0) frontend-only app template** built with **Component-Driven Development + Atomic Design**
(atoms → molecules → organisms → layouts → pages). The backend is a **separate API**; this repo only consumes it.
Every new app starts by cloning this repo and running `scripts/new-app.ps1`.

## Read the docs first (IMPORTANT)

Before writing code, read the docs that apply. They carry the context so it never has to be re-explained:

| Doc | Read when |
|---|---|
| [docs/memory.md](docs/memory.md) | **Always, first.** Current status, decisions, gotchas, session log. |
| [docs/rules.md](docs/rules.md) | **Always.** The non-negotiable rules and checklists. |
| [docs/plan.md](docs/plan.md) | The roadmap. When asked to "do Phase N" / "the next phase", do exactly that phase. |
| [docs/overview.md](docs/overview.md) | What the template is and where everything lives. |
| [docs/goal.md](docs/goal.md) | Why it exists, goals / non-goals. |
| [docs/techstack.md](docs/techstack.md) | Packages, versions, and why each was chosen. |
| [docs/architecture.md](docs/architecture.md) | Layers, data flow, DI, navigation, errors, session. |
| [docs/atomic-design.md](docs/atomic-design.md) | Building/choosing atoms, molecules, organisms; the component catalog. |
| [docs/design-system.md](docs/design-system.md) | Tokens, themes, fonts, icons, motion, rebranding. |
| [docs/state-management.md](docs/state-management.md) | Where each kind of state lives and why. |
| [docs/performance.md](docs/performance.md) | Rules that keep the app fast. |
| [docs/guide.md](docs/guide.md) | Step-by-step: building a real app/feature with this template. |
| [docs/roles-and-areas.md](docs/roles-and-areas.md) | Logins with roles: public pages, one area (sidebar layout) per role, guards, which page appears when. |
| [docs/platforms.md](docs/platforms.md) | Running, debugging and publishing per platform. |
| [docs/learn/](docs/learn/00-start-here.md) | The learning track for newcomers (XAML, MVVM, platforms, principles, tutorials). Keep it in sync when a pattern it teaches changes; the tutorial apps live in `Features/Learn` + `Core/Features/Learn`. |

## End of every session (IMPORTANT)

Append an entry to the **Session log** in [docs/memory.md](docs/memory.md): what changed, why, decisions,
gotchas, and anything left unverified. Update its **Current status** section if it changed, and tick finished
tasks / update the Status table in [docs/plan.md](docs/plan.md).

## Where things go (short version — full rules in docs/rules.md)

```
src/AppTemplate.Core/            net10.0, NO MAUI types. Testable logic.
  Api/                           ApiClient, ApiResult, ApiEndpoints, AppJsonContext, AuthHeaderHandler
  Auth/                          SessionStore (app-wide session state), ITokenStore
  Features/<Feature>/            <Feature>Models.cs (DTOs), <Feature>Repository.cs (+Fake), <Feature>Facade.cs
  Validation/                    Validate (rules return a message or null)
src/AppTemplate/                 the MAUI app
  Components/Atoms/<Category>/   single elements (AppButton, AppEntry, AppIcon, Card, ...)
  Components/Molecules/<Category>/  2-3 atoms with one job (FormField, StatCard, ListItem, ...)
  Components/Organisms/<Category>/  sections (AppHeader, LoginForm, StateView, ...)
  Layouts/                       screen skeletons (ScreenLayout, AuthLayout)
  Features/<Feature>/            <Name>Page.xaml(.cs) + <Name>ViewModel.cs
  Resources/Styles/              Tokens/Palette.xaml, Tokens/Tokens.xaml, Themes/Light|DarkTheme.xaml, Styles.xaml
  Services/                      ThemeService, NavigationService, DialogService, ToastService, SecureTokenStore
  Animations/                    Motion tokens, AnimationExtensions, behaviors
tests/AppTemplate.Core.Tests/    xUnit tests for Core
```

## Component scaffolding rule (IMPORTANT)

When asked to create an **atom, molecule or organism**, start with
`./scripts/new-component.ps1 -Level <Atom|Molecule|Organism> -Category <Folder> -Name <Name> [-Xaml]` (it does steps 3–5
and starts step 9), then:

1. Decide the level with the test in [docs/atomic-design.md](docs/atomic-design.md) §1. When unsure, pick the smaller level.
2. Check the catalog first — prefer a **new Variant/property** on an existing component over a new component.
3. Put it in `Components/<Level>/<Category>/`. Namespace = folder. Class name unique across the whole UI kit.
4. If it is a new category folder, add its namespace to `Components/XmlnsDefinitions.cs`.
5. Files: `<Name>.xaml` + `<Name>.xaml.cs` when it has visual structure, or a single `<Name>.cs` when it subclasses one control.
6. Every input is a `BindableProperty` whose `propertyChanged` callback updates child views. **No bindings inside
   components, never set `BindingContext` inside a component.** Two-way props use `BindingMode.TwoWay`.
7. Colors via `SetDynamicResource` / `{DynamicResource}` semantic tokens only. Sizes via tokens. No hex values.
8. Follow the **customization contract** (docs/atomic-design.md §5): `Tone`, `Size` (ControlSize), `CornerRadius`,
   `…Color` overrides that fall back to tokens via `this.SetColor(prop, custom, "Token")`. Reuse the shared names.
9. Add it to the matching Gallery page (`Features/Gallery/Gallery{Atoms|Molecules|Organisms}Page.xaml`) showing every
   variant, state and customization. Not done until it's there.

## Page / feature rule

A page = `Layout` + organisms/molecules + **compiled bindings** (`x:DataType`). No styling decisions, no logic in
code-behind (view-only animation handlers are fine). ViewModel → Facade (Core) → Repository (Core) → `IApiClient`.
Register page + ViewModel in `MauiProgram.AddFeatures`, routes in `Routes.cs`, and list the page in its area in
`Areas/AppAreas.cs` (menu page or pushed route + its `Access`). Roles/areas/guards: [docs/roles-and-areas.md](docs/roles-and-areas.md).
New feature: start with `./scripts/new-feature.ps1 -Name <Feature> [-Item <Row>]`; it does all of that wiring at the
`[scaffold]` marker comments (never delete those lines).

## Build & test

```powershell
dotnet build src/AppTemplate/AppTemplate.csproj -f net10.0-windows10.0.19041.0
dotnet build src/AppTemplate/AppTemplate.csproj -f net10.0-android
dotnet test tests/AppTemplate.Core.Tests
dotnet test tests/AppTemplate.Tests        # ViewModels, components, token contrast (no device)
```

A change is not done until the Windows **and** Android builds have 0 warnings and the tests pass.
