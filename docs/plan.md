# Plan (roadmap)

The phased roadmap for the template itself. Apps built from the template keep their own plan in their own repo.

**How to use this file**

- When asked to "do Phase N" (or "the next phase"), read this file, [memory.md](memory.md) and [rules.md](rules.md),
  then do **exactly that phase**. Don't start the next one unasked.
- Tick tasks (`[x]`) as they land. A phase is done only when its **Done when** list is true.
- At the end of the session update the **Status** table below and add a [memory.md](memory.md) session entry.
- Phases are ordered by value; numbers are stable. If priorities change, reorder the Status table, not the numbers.

## Status

| Phase | Title | Status |
|---|---|---|
| 0 | Template foundation (v0.1) | ✅ Done 2026-11-22 |
| 1 | UI kit expansion + customization contract (v0.2) | ✅ Done 2026-11-22 |
| 2 | Verify on every platform | 🟡 Windows + Android done 2026-11-28 · iOS / Mac need a Mac |
| 3 | Repository, CI and versioning | ✅ Done 2026-11-29 (v0.3.0, CI green on `main`) |
| 4 | App infrastructure services | ✅ Done 2026-11-29 |
| 9 | Learning docs + public release | 🟡 Learning track + tutorials done 2026-11-29 · public-release basics open |
| 5 | Remaining components | ✅ Done 2026-11-29 |
| 6 | Developer experience (scaffolding) | ✅ Done 2026-11-29 |
| 7 | Quality: tests, accessibility, performance baseline | ✅ Done 2026-11-29 (real-device numbers + spoken screen-reader pass wait for hardware) |
| 10 | Roles, areas and access (multi-role apps) | ✅ Done 2026-12-05 (Windows visual check pending, see memory.md) |
| 8 | Reference app + visual docs | Planned |

---

## Phase 0 — Template foundation (v0.1) ✅

Solution (MAUI app + Core + tests), 3-level design tokens, light/dark themes, Lucide icons, motion + Lottie, first UI
kit (12 atoms / 8 molecules / 3 organisms / 2 layouts), Startup/Login/Home/Gallery/Settings on mock repositories, API
client + ProblemDetails, session lifecycle, crash logger, `new-app.ps1`, full `docs/`, `CLAUDE.md`.
Details: [memory.md](memory.md) session log.

## Phase 1 — UI kit expansion + customization contract (v0.2) ✅

26 atoms / 22 molecules / 9 organisms; shared `Tone` · `ControlSize` · `TileShape` · `…Color` overrides
(`Components/Foundation.cs`); Gallery split into hub + 4 pages. Details: [memory.md](memory.md), catalog in
[atomic-design.md](atomic-design.md) §6.

---

## Phase 2 — Verify on every platform ⏭️

**Goal:** know that what builds also looks and works right everywhere. Until now only Windows was exercised, and
only through UI Automation (screenshots from the agent's session are blank, memory.md G7).

- [x] **Windows visual pass:** every Gallery page in light and dark (done by the agent via `PrintWindow`, G7).
      Hover/pressed states of `AppButton` with `ButtonColor` were **not** checked (needs a real mouse hover).
- [x] **Android emulator:** full login → Home → every Gallery page → Settings, light + dark. Pickers borderless ✓,
      OTP numeric keypad ✓ (fixed), BottomSheet over the tab bar ✓ (fixed), carousel swipe ✓, AuthLayout keyboard ✓ (fixed).
- [ ] **iOS simulator + Mac Catalyst (on a Mac):** build + same walkthrough. Focus: `SecureStorage` keychain
      entitlement on the simulator, safe areas/notch with the custom header, `OtpInput` one-time-code autofill
      (`OneTimeCodeEntry` → `UITextContentType.OneTimeCode`, untested), DatePicker/TimePicker appearance,
      swipe-back still works, `AuthLayout` keyboard avoidance (`SafeAreaEdges`).
- [x] Fix every issue found — Windows/Android fixes logged in memory.md (G14–G19); leftovers in memory.md "Known issues".
- [x] Add a "Verified on" row per platform (OS version, device) to memory.md Current status.

**Done when:** all four targets build with 0 warnings and the walkthrough passes on Windows, Android and iOS (Mac if
available) in light and dark; findings and fixes are logged.

## Phase 3 — Repository, CI and versioning ✅

**Goal:** the template lives on GitHub, every push is built and tested, and apps know which template version they started from.

- [x] `git init`, first commit, push to GitHub (owner's account). Add `.gitattributes` (`* text=auto`, `*.ttf binary`, `*.png binary`).
      → private repo [kashyap369/maui-app-template](https://github.com/kashyap369/maui-app-template).
- [x] GitHub Actions workflow `.github/workflows/ci.yml`: `windows-latest` → restore workloads, build Windows + Android,
      `dotnet test`; optional `macos-latest` job for iOS/Catalyst build.
- [x] `CHANGELOG.md` (Keep a Changelog format) starting at v0.1 / v0.2; tag releases `v0.2.0`…
      → v0.1.0 / v0.2.0 documented (no commits exist for them); first tag + GitHub release is **v0.3.0**.
- [x] Record the template version in the app: `TemplateVersion` constant + a line in `new-app.ps1` output, so apps can
      diff against newer template releases. → `AppTemplate.Core/Config/TemplateInfo.cs`.
- [x] Mark the repo as a GitHub **template repository** ("Use this template" button) — keep `new-app.ps1` for the rename.
- [x] Document "porting improvements back from an app" in rules.md §10 (+ the release procedure).

**Done when:** a push to `main` runs CI green; a tagged release exists; README shows the CI badge. ✅ All three true
(iOS/Catalyst CI job optional and red on Xcode version — memory.md Known issues).

## Phase 4 — App infrastructure services ✅

**Goal:** the non-UI plumbing almost every app needs, behind interfaces, with fakes and tests.

- [x] **Refresh tokens:** `AuthHeaderHandler` retries once after `POST auth/refresh` on 401 (single-flight lock), expires the session if refresh fails. Tests.
- [x] **Connectivity:** `IConnectivityService` + an `OfflineBanner` ~~organism~~ molecule; facades skip network calls when offline and keep cached data.
- [x] **Localization:** ~~`Resources/Strings/AppResources.resx`~~ `AppTemplate.Core/Resources/Strings.resx` (+ Hindi sample), `ILocalizationService`, language switch in Settings. RTL support (`FlowDirection` + mirrored icons) verified with Arabic on Windows + Android 2026-11-29; Arabic then replaced by Hindi (owner's choice).
- [x] **Logging & crash reporting:** `ILogger` everywhere (facades, auth handler, refresher; `ApiClient` still to do); pluggable crash provider (Sentry / App Center successor / Application Insights) behind `ICrashReporter`, `CrashLogger` as the default.
- [x] **Analytics:** `IAnalytics` (Track/Screen) with a debug implementation; screen tracking from `BasePage`.
- [x] **Local cache:** SQLite (~~`sqlite-net-pcl`~~ `Microsoft.Data.Sqlite`, D24) cache behind a repository decorator (`CachedHomeRepository` example), as described in state-management.md §9.
- [x] **Device services:** `IPermissionService`, ~~`IMediaPicker`~~ `IMediaService` (camera/photos; MAUI owns the other name), `IShareService`, `ILauncherService` wrappers.
- [x] **Push notifications (design only):** document the FCM/APNs approach and an `IPushService` interface; implementation per app. → architecture.md §6c, `NoPushService`, tap → deep link wired.
- [x] **Deep links:** app links / universal links routed through Shell; sample `myapp://orders/42`. → `DeepLinkRouter` + `DeepLinkService`; `apptemplate://gallery/atoms` verified on Android; https links documented (need a domain).
- [x] Update architecture.md, state-management.md and guide.md recipes for each service.

**Done when:** each service has an interface in Core or Services, a real + fake implementation, DI registration,
tests for its logic, and a docs entry.

## Phase 5 — Remaining components ✅

**Goal:** close the gaps listed in [atomic-design.md](atomic-design.md) §7, using the customization contract.

| Level | Component | Notes |
|---|---|---|
| Molecule | ✅ `ChartCard` (line / bar / donut) | `Microsoft.Maui.Graphics` drawable, tokens for colors, redraw on `Tokens.ThemeChanged` |
| Molecule | ✅ `CalendarStrip` | horizontal week/day selector |
| Molecule | ✅ `Timeline` / `TimelineItem` | order tracking, activity history |
| Molecule | ✅ `ChatBubble` + `MessageComposer` | messaging screens |
| Molecule | ✅ `Banner` (dismissible, full-width) | announcements, offline banner (Phase 4) |
| Organism | ✅ `ImageCarousel` | CarouselView + IndicatorView + AppImage |
| Organism | ✅ `ActionSheet` / `ConfirmSheet` | built on `BottomSheet`, replaces native action sheets where branding matters |
| Organism | ✅ `Toast` / `Snackbar` host | in-app, token-styled, consistent on Windows (Toolkit toasts can be unavailable there) |
| Organism | ✅ `SearchResultsList` | `FilterBar` + `StateView` + `CollectionView` with paging (`RemainingItemsThreshold`) |
| Layout | ✅ `TabletSplitLayout` | list + detail side by side on wide screens, single pane on phones |

- [x] Each component: rules.md checklist, Gallery section, catalog row; checked on screen (Windows + Android).
- [x] Fix `AppCheckBox` running `Command` when `IsChecked` changes from a binding (memory.md G26).
- [x] `IDialogService` / `IToastService` use the in-app sheets / toasts on ScreenLayout / AuthLayout pages (native fallback).
- [x] `ScreenLayout.MaxContentWidth` (desktop content no longer stretches; token `ContentMaxWidth` 840).
- [x] Visual pass of chunk 1 (Windows light; Android light + dark + Hindi; send, dismiss, show-again tapped) — 2026-11-29.

**Done when:** every row is built, in the Gallery (light + dark), and in the catalog. ✅ (iOS / Mac not run: no Mac.)

## Phase 6 — Developer experience (scaffolding) ✅

**Goal:** creating a feature or component takes one command and always follows the rules.

- [x] `scripts/new-feature.ps1 -Name Orders` → Core (`Models`, `Repository` + `Fake`, `Facade`, test file) + App
      (`Page.xaml`, `Page.xaml.cs`, `ViewModel`) + `Routes` + DI registration snippet.
- [x] `scripts/new-component.ps1 -Level Molecule -Category Cards -Name PriceTag [-Xaml]` → component file(s) with the
      BindableProperty + customization boilerplate, namespace registered in `XmlnsDefinitions.cs`, Gallery placeholder.
- [ ] ~~Consider~~ Deferred (D28): packaging as a `dotnet new` template (`.template.config/template.json`) so `dotnet new apptemplate -n ShopKit`
      replaces `new-app.ps1`.
- [x] VS Code / Visual Studio snippets for `BindableProperty` (`bp`) and `[ObservableProperty]` partial properties.

**Done when:** a new feature and a new component can be generated, build with 0 warnings, and appear in the app.
✅ Verified 2026-11-29: generated `Orders` (+5 tests) and `PriceTag` / `StatusPill` (-Xaml, new category) built with
0 warnings on Windows + Android and showed on screen; the samples were then removed.

## Phase 7 — Quality: tests, accessibility, performance baseline

- [x] **Component tests:** ~~MAUI device-test or UI-test project (Appium)~~ unit tests on the app's test-only `net10.0`
      target (D29): AppButton loading, FormField error, ChipGroup selection, BottomSheet open/close + Confirm/ActionSheet
      results, AppCheckBox (G26), theme switch. Pixel-level UI tests (Appium) not added.
- [x] **ViewModel tests:** Login (validation, wrong password, success, no personal data in analytics) and Home (mapping,
      refresh, offline banner + unsubscribe on disappear).
- [x] **Accessibility audit:** ✅ Contrast automated (`TokenContrastTests`, 4 fixes). ✅ Screen-reader names: the
      accessibility tree of every screen audited on Android (TalkBack's tree) and Windows (Narrator's UIA tree) —
      unnamed switches, slider, pickers and carousel slides fixed. ✅ 200 % font: titles wrap, buttons ellipsize.
      Open: a spoken run-through with TalkBack/Narrator, VoiceOver (needs a Mac), Windows UIA on Gallery Organisms
      (times out, memory.md Known issues).
- [x] **Performance baseline:** recorded in [performance.md §11](performance.md) with the repeatable
      `-p:PerfBaseline=true` build (cold start ~1.13 s, Gallery Atoms ~240 ms). Measured on the Android emulator;
      mid-range phone and iPhone numbers still to add when hardware is available.
- [x] **Release build checks:** our code has 0 trim warnings (9 JSON-reflection warnings fixed; analyzer on in every
      build); 21 remain inside MAUI / Toolkit / SkiaSharp / SQLitePCLRaw. APK 44.6 MB universal, ≈ 27 MB per ABI.
      iOS trimming not checked (no Mac).

**Done when:** the suites run in CI, the audit findings are fixed, and baseline numbers are recorded.

## Phase 10 — Roles, areas and access (multi-role apps)

**Goal:** an app with several kinds of users (e.g. Admin, Manager, Accountant) plus a public part can be built by
following the docs: each role gets its own **area** (a master layout with a sidebar and its own pages), public pages
need no sign-in, some public actions ask for sign-in first, and *which page appears when* is decided in one place.
(Added 2026-12-05 at the owner's request; ordered before Phase 8.)

- [x] Core: `UserProfile.Roles` / `Permissions`, `Access` (public / signed-in / role / permission rules),
      `AreaPicker` (which area a user lands in, last-used area kept), fake users per role; tests.
- [x] App: `AreaDefinition` + `AppAreas` (the one map of areas, menus, pushed routes and their access),
      `AreaShell` (Shell built from a definition: sidebar or tabs), `AreaRouter` (startup, sign-in, sign-out,
      switch area, language reload), route guard (sign-in → login and back; wrong role → Forbidden page).
- [x] UI kit: `SideNav` organism, `ScreenLayout.Sidebar` (sidebar on wide screens, drawer on phones),
      `AppHeader` / `ScreenLayout` leading-icon support; Gallery entries.
- [x] Demo: Public area (Landing, Login, Register, a sign-in-only "Request a quote"), Member area (the existing
      tabs), Manager (Dashboard, Team, Add lead), Admin (Dashboard, Users, Audit log), Accountant (Dashboard,
      Invoices), shared Forbidden page; multi-role user with an area switcher.
- [x] Docs: `docs/roles-and-areas.md` (reference + "which page appears when" table), tutorial
      `docs/learn/tutorials/04-multi-role-app.md`; architecture §5, guide recipe, rules checklist updated.

**Done when:** a new developer can add a role area with its pages by following the docs alone; Windows + Android
builds have 0 warnings, tests pass, and every area was checked on screen (desktop sidebar + phone drawer).

## Phase 8 — Reference app + visual docs

- [ ] Build a small reference app from the template (e.g. "Orders": list, filters, details, checkout form, profile)
      following guide.md exactly, to prove the guide and find gaps.
- [ ] Screenshots / short GIFs of every Gallery page (light + dark, phone + desktop) in `docs/images/`, embedded in
      README and atomic-design.md.
- [ ] A "first hour with the template" walkthrough in guide.md based on the reference app.

**Done when:** someone new can go from clone to a running custom screen using only README + guide, and the docs show
what every component looks like.

---

## Phase 9 — Learning docs + public release

**Goal:** a C#/.NET developer who has never built a mobile or desktop app can learn from this repository alone, and
the repository is ready to be public. (Added 2026-11-29 at the owner's request; ordered before Phase 5.)

- [x] Learning track `docs/learn/`: start here, XAML for web & backend developers, MVVM & binding, how the app runs
      on four platforms, principles (CDD, tokens, SOLID, reuse, shared logic), glossary.
- [x] Runnable tutorials with screenshots: Counter (data flow), To-do (state management), Notifications (app-wide
      events, push → deep link) in `Features/Learn` + `Core/Features/Learn`, tested, linked from the Components tab.
- [x] README "New to app development?" entry point; CLAUDE.md points at `docs/learn`.
- [x] `LICENSE` (MIT, owner decided 2026-12-03), `CONTRIBUTING.md`, `CODE_OF_CONDUCT.md`, issue/PR templates.
- [ ] Separate internal working notes (`memory.md` session log, `plan.md`) from public docs (e.g. `docs/internal/`).
- [ ] Screenshots of the main screens and the Gallery in the README (light + dark, phone + desktop) — overlaps Phase 8.
- [ ] Make the GitHub repository public; release the version that includes the learning track.

**Done when:** a newcomer can go README → start here → tutorials → guide.md without outside help; the repo has a
license and contribution guide and is public.

## Ideas parking lot (not scheduled)

- Blazor Hybrid variant of the template sharing `AppTemplate.Core`.
- Multiple brand themes shipped as presets (switchable at runtime for white-label apps).
- Design-token export from Figma (Tokens Studio JSON → Palette.xaml generator).
- Feature flags service with remote config.
