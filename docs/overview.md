# Overview

## What this is

**AppTemplate** is a reusable starting point for .NET MAUI apps. It contains everything that is the same in every
app — design tokens, themes, a component library, navigation, API plumbing, session handling, validation,
offline cache, translations, device features, deep links, animations, icons — so a new project starts at "build the
first real screen", not at "set up the project".

- **Frontend only.** The backend is a separate API (ASP.NET Core or anything that speaks JSON over HTTP).
  The template talks to it through one typed client and runs against fakes until the API exists.
- **Every platform.** One codebase for Android, iOS, macOS (Mac Catalyst) and Windows.
- **Component-Driven Development.** UI is built bottom-up from small, dumb, reusable components arranged by
  [Atomic Design](atomic-design.md), and every component is visible in an in-app gallery.
- **Made to be cloned.** `scripts/new-app.ps1` renames everything to your app in one command.
- **Made to be learned.** New to app development? The [learning track](learn/00-start-here.md) explains XAML,
  MVVM, the four platforms and the principles behind the code, with three runnable tutorials.

## The five levels

| Level | What it is | Lives in | Examples in the template |
|---|---|---|---|
| **Atom** (26) | One indivisible element. Only primitive inputs. | `Components/Atoms/<Category>/` | `AppButton`, `AppEntry`, `AppPicker`, `OtpInput`, `IconTile`, `AppBadge`, `ProgressRing`, `Card` |
| **Molecule** (30) | 2–3 atoms with one job. | `Components/Molecules/<Category>/` | `FormField`, `SelectField`, `ChipGroup`, `QuantityStepper`, `StatCard`, `MediaCard`, `SwitchRow`, `OfflineBanner` |
| **Organism** (14) | A self-contained section. | `Components/Organisms/<Category>/` | `LoginForm`, `RegisterForm`, `StateView`, `FilterBar`, `BottomSheet`, `ConfirmSheet`, `ToastHost`, `SearchResultsList`, `ImageCarousel` |
| **Layout** | The skeleton of a screen (Atomic Design calls these *templates*). | `Layouts/` | `ScreenLayout`, `AuthLayout`, `TabletSplitLayout` |
| **Page** | A layout filled with organisms and bound to a ViewModel. | `Features/<Feature>/` | `LoginPage`, `HomePage`, `SettingsPage`, `GalleryPage` |

Every component is customizable the same way: `Tone`, `Size` (Sm/Md/Lg), `CornerRadius` and per-instance `…Color`
overrides that fall back to the theme tokens (see [atomic-design.md §5](atomic-design.md#5-customization-contract-every-component-follows-it)).

Shared components are **dumb**: data comes in through properties, actions go out through commands/events.
They never call services or the API. That makes them reusable across every app you build.

## Solution layout

```
AppTemplate.slnx
global.json                         pins the .NET 10 SDK band
CHANGELOG.md                        template versions (tags vX.Y.Z)
CLAUDE.md / AGENTS.md               instructions for AI assistants
.github/workflows/ci.yml            CI: Windows + Android build (warnings as errors) + tests on every push
docs/                               reference documentation
  learn/                            learning track for newcomers + tutorials
  images/                           screenshots used by the docs
scripts/
  new-app.ps1                       rename the template into a new app
  update-icons.ps1                  download Lucide + regenerate Icons.g.cs
src/
  AppTemplate.Core/                 class library (net10.0) — NO MAUI dependency, fully unit-testable
    Api/                            IApiClient/ApiClient, ApiResult<T>, ApiError, ApiEndpoints, AppJsonContext, AuthHeaderHandler
    Auth/                           SessionStore (who is signed in), ITokenStore, TokenRefresher
    Caching/                        ICacheStore, SqliteCacheStore, InMemoryCacheStore
    Common/                         ScreenState (Loading/Content/Empty/Error)
    Config/                         AppSettings, TemplateInfo (template version)
    DeviceServices/                 IPermissionService, IMediaService, IShareService, ILauncherService (+ fakes)
    Diagnostics/                    ICrashReporter, IAnalytics (+ test doubles)
    Features/<Feature>/             Models (DTOs), Repository (+ Fake, + Cached decorator), Facade (feature state)
    Links/                          DeepLinkRouter, DeepLinkInbox
    Localization/                   Languages, ILocalizationService
    Network/                        IConnectivityService (+ fake)
    Push/                           IPushService (design), NoPushService
    Resources/                      Strings.resx (English) + Strings.hi.resx (Hindi) — all user-facing text
    Validation/                     Validate rules
  AppTemplate/                      the MAUI app (single project, all platforms)
    App.xaml(.cs)                   resources, theme init, session-ended handling, language switch
    Areas/                          the app map: areas (public + one per role), menus, access rules, router, guard
    MauiProgram.cs                  composition root: fonts, handlers, DI, platform link hooks
    Routes.cs                       route constants
    Animations/                     Motion tokens, AnimationExtensions, behaviors
    Common/                         BasePage (lifecycle + screen tracking), ViewModelBase
    Components/
      Atoms/<Category>/             Buttons, Iconography, Typography, Inputs, Badges, Avatars, Surfaces, Feedback, Media
      Molecules/<Category>/         Forms, Cards, Lists, Data, Feedback, Navigation
      Organisms/<Category>/         Navigation, Forms, DataDisplay, Overlays, Sections
      Foundation.cs                 Tone, ControlSize, TileShape, SetColor (the customization contract)
      XmlnsDefinitions.cs           maps all component namespaces to xmlns:ui
      Tokens.cs                     read tokens from C#
    Config/AppEnvironment.cs        per-build settings (API URL, mock mode)
    Features/<Feature>/             <Name>Page.xaml + <Name>ViewModel.cs (Learn/ = the tutorial apps)
    Layouts/                        ScreenLayout, AuthLayout
    Platforms/                      Android / iOS / MacCatalyst / Windows specifics (manifests, permissions, URL schemes)
    Resources/
      Fonts/                        OpenSans (text) + lucide.ttf (icons)
      Raw/Lottie/                   Lottie JSON animations
      Styles/Tokens/Palette.xaml    level 1: raw color scales
      Styles/Tokens/Tokens.xaml     spacing, radius, type scale, sizes
      Styles/Themes/*.xaml          level 2: semantic colors for light + dark
      Styles/Styles.xaml            level 3: implicit + named styles
    Services/                       MAUI implementations: theme, navigation, dialogs, toasts, secure tokens,
                                    connectivity, localization, crash reporting, analytics, device services, deep links
tests/
  AppTemplate.Core.Tests/           xUnit tests for Core (validation, API client, auth + refresh, facades, cache,
                                    localization, deep links, tutorials)
  AppTemplate.Tests/                xUnit tests for the app on a test-only net10.0 target: ViewModels,
                                    components (visual tree), WCAG contrast of the theme tokens
```

## The request path (one sentence per layer)

```
Page (XAML)          shows things, binds to the ViewModel           Features/Home/HomePage.xaml
  └ ViewModel        page state + commands, maps DTOs to display     Features/Home/HomeViewModel.cs
     └ Facade        feature state shared across pages, offline      Core/Features/Home/HomeFacade.cs
        └ Repository one method per endpoint, real or fake           Core/Features/Home/HomeRepository.cs
           (+ Cached decorator: disk cache when offline / failing)   Core/Features/Home/CachedHomeRepository.cs
           └ ApiClient HTTP + JSON + errors → ApiResult<T>           Core/Api/ApiClient.cs
              └ AuthHeaderHandler adds the token, refreshes on 401   Core/Api/AuthHeaderHandler.cs
                 └ your API
```

Details in [architecture.md](architecture.md).

## What ships as a demo

The template runs out of the box with a mock API so you can see every piece working:

- **Startup** — restores a saved session, then routes to Login or the main tabs (and opens a pending deep link).
- **Login** — `AuthLayout` + `LoginForm`, validation, server-error mapping, loading button, shake on failure.
- **Home** — `ScreenLayout` + `StateView` (skeleton → content), stat cards, activity list, pull-to-refresh,
  in-memory + disk cache, offline banner, reloads when the connection returns.
- **Components** — the gallery hub + Tokens / Atoms / Molecules / Organisms pages (every component, state and
  customization), and **Learn by example**: the Counter, To-do and Notifications tutorials.
- **Settings** — theme (System/Light/Dark), language (System/English/हिन्दी), reduce motion, change photo
  (camera/library with permission handling), share the app, help link (in-app browser), sign out.
- **Deep links** — `apptemplate://home`, `settings`, `gallery[/section]`, `learn/{counter|todo|notifications}`.

Delete or adapt the demo features when you start a real app; keep the Gallery while you develop.

## Where to go next

- New to app development → [learn/00-start-here.md](learn/00-start-here.md) (learning track + tutorials).
- New to the template → [guide.md](guide.md) walks through building a real feature.
- Building UI → [atomic-design.md](atomic-design.md) and [design-system.md](design-system.md).
- Wiring data → [architecture.md](architecture.md) and [state-management.md](state-management.md).
- Before you ship → [performance.md](performance.md) and [platforms.md](platforms.md).
