# Changelog

All notable changes to the template. Format: [Keep a Changelog](https://keepachangelog.com/en/1.1.0/);
versions follow [SemVer](https://semver.org/) (while `0.x`, a breaking component API change bumps the minor).
Each version is a git tag `vX.Y.Z` and matches `TemplateInfo.TemplateVersion`. How to release: docs/rules.md §10.

## [Unreleased]

### Added
- Roles, areas and access (multi-role apps): a public area (landing, login, register, sign-in-only actions), the
  Member tabs, and sidebar areas per role (Manager, Admin, Accountant demo). `Areas/AppAreas.cs` is the one map of
  areas, menu pages, pushed routes and their `Access` rules; a route guard sends guests to login (and back) and
  shows a Forbidden page for the wrong role. Multi-role users get "Switch to…" rows.
- `SideNav` organism; `ScreenLayout.Sidebar` (docked on wide screens, drawer + menu button on phones);
  `AppHeader.BackIcon` / `BackDescription`.
- Core: `Roles`, `Permissions`, `Access`, `AreaPicker`; `UserProfile.Roles` / `Permissions`; `AuthFacade.RegisterAsync`.
- Docs: `docs/roles-and-areas.md`, tutorial 04 (add a role area).

### Changed (breaking)
- `AppShell` removed: each area is its own Shell (`AreaShell`), switched by `AreaRouter` / `IAreaNavigator`.
  Register routes in `AppAreas.cs` instead of `AppShell`; `new-feature.ps1` does this for you.

## [1.0.0] - 2026-12-03

First public release.

### Added (project)
- MIT `LICENSE`, `CONTRIBUTING.md`, `CODE_OF_CONDUCT.md`, issue and PR templates.
- Phase 5 components, Phase 6 scaffolding scripts, Phase 7 app test project, contrast audit, accessibility pass and performance baseline.

### Added (docs & learning)
- Learning track `docs/learn/` for C#/.NET developers new to app development: start here, XAML for web & backend
  developers, MVVM & data binding, how the app runs on four platforms, principles (CDD, design tokens, SOLID, reuse),
  glossary.
- Runnable tutorials with screenshots (Components tab → Learn by example, or `apptemplate://learn/...`):
  Counter (data flow), To-do (state management, `TodoFacade`), Notifications (`NotificationCenter`, app-wide toast,
  push → deep link).

### Added
- Refresh tokens: `ITokenRefresher` / `TokenRefresher` (single-flight), `AuthHeaderHandler` refreshes once on 401 and
  retries; rejected refresh expires the session, unavailable refresh (offline/5xx) keeps it. `RefreshRequest` / `AuthTokens` DTOs.
- Connectivity: `IConnectivityService` (+ `FakeConnectivityService`), MAUI `ConnectivityService`; `HomeFacade` skips
  the API while offline, keeps cached data and reloads when back online.
- `OfflineBanner` molecule (InlineAlert preset), shown on Home and in the Gallery.
- `ICrashReporter` (+ `RecordingCrashReporter`) and the default `LocalCrashReporter`; global crashes routed to it,
  tagged with the signed-in user id. `ILogger<T>` in Core services.
- Localization: `Core/Resources/Strings.resx` (English) + `Strings.hi.resx` (Hindi sample; right-to-left languages also supported), typed
  `Strings` class generated at build, `Languages` + `ILocalizationService`, language switch in Settings (rebuilds the
  Shell, applies RTL). Tabs, Login, Home, Settings and validation messages translated.
- `LoginForm.EmailLabel` / `PasswordLabel` / `ForgotPasswordText` for translated texts.
- Analytics: `IAnalytics` (screens, events, consent) + `AnalyticsEvents`, default `DebugAnalytics`; `BasePage` tracks screens.
- Local cache: `ICacheStore` + `SqliteCacheStore` (Microsoft.Data.Sqlite) + `InMemoryCacheStore`;
  `CachedHomeRepository` decorator (API first, cache on network/5xx failure or offline); cleared on sign-out.
- Device services: `IPermissionService`, `IMediaService`, `IShareService`, `ILauncherService` (+ fakes) with MAUI
  implementations; Settings demos change photo, share, help link. Android `CAMERA` + `<queries>`, iOS/Mac usage strings.
- `AppSettings.SupportUrl` / `ShareUrl`.
- Deep links: `DeepLinkRouter` + `DeepLinkInbox` (Core), `DeepLinkService` (waits for startup and sign-in);
  `apptemplate://home|settings|gallery[/section]`; Android intent filter, iOS/Mac URL scheme, `AppSettings.DeepLinkScheme` / `WebLinkBase`.
- Push notifications (design): `IPushService` + `PushMessage` + `NoPushService`; tapped notification → deep link;
  unregister on sign-out. FCM/APNs flow and setup checklist in docs/architecture.md §6c.
- Right-to-left: `IconMirroring`; `AppIcon` / `IconButton` flip directional glyphs (chevrons, arrows) automatically,
  `MirrorInRtl` to override.

### Changed
- `HomeFacade` constructor takes `IConnectivityService` (and an optional logger).
- `AuthHeaderHandler` constructor takes `ITokenRefresher`.
- `CrashLogger.Write("WinUI", …)` → `CrashLogger.Report(source, ex, isFatal)`.
- `Validate.*` messages come from `Strings`; the `field` parameter is now optional (`null` = "This field", translated).
- `HomeFacade` offline first load now asks the repository (a caching repository can answer) instead of failing immediately.
- `AppShell` is registered transient; `App` builds the Shell itself (`CreateShell`).
- **Breaking:** JSON is source-generated only. `ApiClient.JsonOptions` no longer falls back to reflection, so a DTO
  that is not in `AppJsonContext` throws `NotSupportedException` (in Debug too). New `ApiClient.TypeInfo<T>()`.
  Trim analyzer on in Core (`IsTrimmable`) and the app (`EnableTrimAnalyzer`): 0 trim warnings in our code.
- Settings uses `SwitchRow` for its switches; `ListItem` titles wrap to 2 lines; `AppButton` labels end in "…"
  instead of being cut (large system fonts).

### Added (quality)
- App test project `tests/AppTemplate.Tests` (components, ViewModels, WCAG token contrast, accessibility) in CI.
- `-p:PerfBaseline=true` build switch (Release + mock API + `[perf] <Screen> ready in N ms` log lines) and the
  performance baseline in docs/performance.md §11.

### Fixed
- Deep links were lost when the app was re-opened by a link after the user left it with Back (Android, process still
  alive): the link was consumed before the new window existed.
- Screen readers: unnamed switches in Settings, the `ImageCarousel` slide's tap area, and the Gallery's native
  switch / slider / date and time pickers now have names.
- Contrast: Light `Danger`, `TextMuted` and `BorderStrong` (both themes) now meet WCAG AA / 3:1.
- `StatCard` trend ("+4.2%") no longer reorders to "4.2%+" in right-to-left languages.
- CI installs the full `maui` workload (restore evaluates every target framework); actions on v5.

## [0.3.0] — 2026-11-29

First version under git. Includes the Phase 2 platform fixes (Windows + Android) and Phase 3 (repository, CI, versioning).

### Added
- GitHub Actions CI (`.github/workflows/ci.yml`): Windows + Android builds with warnings as errors, Core tests;
  optional macOS job building iOS (simulator) and Mac Catalyst.
- `TemplateInfo.TemplateVersion` constant; `new-app.ps1` prints the version an app started from.
- `.gitattributes` (line-ending normalization, binary fonts/images).
- `Services/SystemBars.cs`: Android status/navigation bar icon appearance follows the theme.
- `OneTimeCodeEntry` for `OtpInput`: digits-only keypad, SMS/one-time-code autofill hints.
- Release and "porting improvements back from an app" procedures in docs/rules.md §10.

### Fixed
- Android: status-bar icons invisible on the light theme; keyboard covered the login button (`AuthLayout`);
  BottomSheet sat under the Shell tab bar; ChipGroup chips clipped (FlexLayout margins).
- Windows: `CornerRadius="999"` pill buttons drawn as ellipses; duplicate title-bar back arrow; picker header,
  chevron and calendar glyphs.
- Compact `AppHeader` bottom padding; Tokens page swatches.

## [0.2.0] — 2026-11-22

### Added
- UI kit to 26 atoms / 22 molecules / 9 organisms (14 atoms, 14 molecules, 6 organisms new).
- Customization contract (`Components/Foundation.cs`): `Tone`, `ControlSize`, `TileShape`, `CornerRadius`,
  `…Color` overrides falling back to tokens.
- `FramedInputBase` / `FieldBase` shared bases; borderless Picker / DatePicker / TimePicker handlers.
- Gallery split into a hub + Tokens / Atoms / Molecules / Organisms pages.
- docs/plan.md roadmap.

### Changed
- **Breaking:** `BadgeVariant` / `AlertVariant` → `Tone`; `ButtonSize` → `ControlSize`.

## [0.1.0] — 2026-11-22

### Added
- Solution: MAUI app, `AppTemplate.Core` (net10.0, no MAUI), xUnit tests.
- Design tokens (palette → semantic light/dark → styles), runtime theme switching, Lucide icon font, motion tokens,
  Lottie.
- First UI kit (12 atoms / 8 molecules / 3 organisms / 2 layouts).
- `ApiClient` + `ApiResult<T>` + ProblemDetails mapping, bearer handler, secure token store, session lifecycle,
  crash logger.
- Startup / Login / Home / Gallery / Settings features on mock repositories.
- `scripts/new-app.ps1`, `scripts/update-icons.ps1`, full `docs/` set.

[Unreleased]: ../../compare/v0.3.0...HEAD
[0.3.0]: ../../releases/tag/v0.3.0
