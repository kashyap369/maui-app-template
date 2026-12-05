# Memory

The project's long-term memory: where things stand, the decisions already made (so they are not re-litigated),
the gotchas already paid for, and an append-only session log.

**AI assistants: read this file first, every session. Add a Session log entry at the end of every session.**

---

## Current status

| Area | State |
|---|---|
| Solution | `AppTemplate.slnx`: `src/AppTemplate` (MAUI), `src/AppTemplate.Core` (net10.0), `tests/AppTemplate.Core.Tests` |
| Builds | Windows ✅ 0 warnings · Android ✅ 0 warnings (locally and in CI) · iOS / Mac Catalyst ❌ CI job fails on Xcode version (see Known issues), parked |
| Tests | Core 104 / 104 (access rules + area picker, validation, API client, auth/session, refresh tokens, home facade caching + offline, localization, SQLite cache + cached repository, deep links) · App 75 / 75 (`tests/AppTemplate.Tests`: area map + guard rules, components, Login/Home ViewModels, WCAG token contrast, accessibility) |
| Runtime check | **Visually verified (Phase 2, 2026-11-28)** on Windows and Android, light + dark: login (validation, error, keyboard), Home, every Gallery page, bottom sheet, OTP, carousel, Settings, sign-out. iOS / Mac Catalyst not run (needs a Mac). |
| Verified on | **Windows 11 Pro 10.0.26200** (unpackaged Debug, 1440×753 window) · **Android 15 / API 35** emulator `pixel_7_-_api_35` (1080×2400, Gboard) · iOS — not yet · Mac Catalyst — not yet |
| UI kit | 26 atoms, 30 molecules, 15 organisms (+ `SideNav`), 3 layouts, styled native controls; all follow the customization contract (Tone / Size / CornerRadius / …Color) |
| Gallery | Hub + Tokens / Atoms / Molecules / Organisms pages (`gallery-*` routes) |
| Demo features | Startup, Login, Home (dashboard), Gallery, Settings — all on mock repositories. **Roles & areas (Phase 10):** Public (Landing, Login, Register, sign-in-only Request a quote), Member tabs, Manager / Admin / Accountant sidebar areas, Forbidden page; demo users `admin@` `manager@` `accountant@` `owner@` (two roles) `@example.com` |
| Docs | Reference: overview, **roles-and-areas**, goal, techstack, architecture, atomic-design, design-system, state-management, performance, guide, platforms, rules, plan, memory. **Learning track** `docs/learn/` (start here, 01–04, glossary, 4 tutorials (04 = multi-role app) with screenshots in `docs/images/learn` + `docs/images/roles`) |
| Scripts | `new-app.ps1` (verified: renamed copy builds + tests pass), `update-icons.ps1`, `new-feature.ps1` + `new-component.ps1` (Phase 6, verified: generated code builds on Windows + Android and shows on screen) |
| Repository | Private GitHub repo [kashyap369/maui-app-template](https://github.com/kashyap369/maui-app-template), marked as a **template repository**; branch `main` |
| Version | **v0.3.0** (tag + GitHub release; `TemplateInfo.TemplateVersion`); history in `CHANGELOG.md` |
| CI | `.github/workflows/ci.yml`: Windows + Android (Release, warnings as errors) + tests required — **green on `main`** (2026-11-29); iOS/Mac Catalyst job optional (`continue-on-error`), currently red |
| Quality (Phase 7) | **Done 2026-11-29.** Accessibility: TalkBack-equivalent tree audit of every screen (0 unnamed controls), Narrator/UIA audit on Windows (all but Gallery Organisms, see Known issues), 200 % font check, contrast automated. Performance baseline + Release checks in [performance.md §11](performance.md): cold start ~1.13 s, Gallery Atoms ~240 ms (emulator), APK 44.6 MB, **0 trim warnings in our code** (analyzer on in every build). |
| Infrastructure (Phase 4) | Done: refresh tokens (single-flight), connectivity + `OfflineBanner`, `ILogger` + `ICrashReporter`, localization (en + hi; RTL supported), analytics, SQLite cache, device services, deep links, push (design). **Phase 4 done.** |

### What's next

The roadmap lives in **[plan.md](plan.md)**. Phases 0, 1, 3 done; Phase 2 done for Windows + Android (iOS/Mac
parked: no Mac). **Phase 4 is in progress in chunks**; chunk 1 (refresh tokens, connectivity, logging/crash reporting)
chunk 2 (localization, analytics), chunk 3 (SQLite cache, device services) and chunk 4 (deep links, push design) are done: **Phase 4 is complete.** Owner then asked for newcomer docs: **Phase 9** (learning docs + public release) inserted before Phase 5; learning track + tutorials done, public-release basics (license, contributing, separating internal notes, going public) open.

**Phase 5 done (2026-11-29).** All planned components built, in the Gallery and catalog, checked on Windows + Android;
dialogs and toasts now use the kit's sheets / ToastHost; desktop content is centered (840). **Phase 6 done (2026-11-29):** `new-feature.ps1`,
`new-component.ps1`, snippets. **Phase 7 done (2026-11-29):** app tests, contrast, accessibility pass, performance
baseline, Release/trim checks. **Next: Phase 8** (reference "Orders" app + Gallery screenshots + "first hour" walkthrough).
First push `feature/phase-7-quality` and open the PR so CI runs (it only runs on PRs to `main`). Still open from Phase 7,
needing hardware: real-device numbers (mid-range Android, iPhone), spoken TalkBack/VoiceOver pass. Phase 9 public-release
items stay on hold (owner). **Phase 10 done (2026-12-05):** roles, areas and access ([roles-and-areas.md](roles-and-areas.md), tutorial 04); left: a Windows visual check of the new screens. Next is still Phase 8.

### Known issues (logged, not fixed)

| Platform | Issue | Where it gets fixed |
|---|---|---|
| Windows | Window title text stays OS-themed: dim on the dark title bar when the app is Dark and the OS is Light. Setting the WinUI root `RequestedTheme` did not help (tried, reverted). | Later polish |
| Windows | `AppTimePicker` shows the native WinUI hour / minute / AM segments (works, but looks unlike the other fields). | Later polish |
| Any page without ScreenLayout / AuthLayout | Dialogs / toasts fall back to native (stock Android AlertDialog, Toolkit toast that may not show on unpackaged Windows). | Build pages on a layout |
| Android | BottomSheet scrim does not dim the status-bar / gesture-bar strips (edge-to-edge insets). | Later polish |
| All (i18n) | Hindi (and any non-Latin script) renders in the system fallback font: Open Sans has no Devanagari glyphs, so semibold weights look regular. | Per app: bundle a matching font (e.g. Noto Sans Devanagari) |
| All (i18n) | Component default texts stay English: `PasswordField` placeholder "Enter your password", `AppHeader` back button description "Back", Gallery pages. | Expose/translate when an app needs it (pattern: `LoginForm.EmailLabel`) |
| Windows (a11y audit) | UI Automation `FindAll` on Gallery **Organisms** times out (other pages are fine), so that page has no Narrator-equivalent audit on Windows; its Android audit is clean. Suspect: the looping `ImageCarousel` (WinUI CarouselView). | Look at it if Narrator is slow there; try `IsLooping=False` first |
| All (perf) | Baseline numbers are from the emulator; no mid-range phone / iPhone numbers yet. | When a device is available (performance.md §11) |
| Member area (tabs) | No area switcher: a multi-role user who is in the Member area must sign out to reach another area (sidebar areas have "Switch to …" rows). | When an app needs it: a Settings row or header action calling `IAreaNavigator.SwitchAsync` |
| Android | The sidebar drawer's scrim does not cover the status bar (same edge-to-edge cause as the BottomSheet). | Later polish |
| Windows (roles) | Phase 10 screens not visually checked on Windows: Avast CyberCapture sandboxed the rebuilt exe, so `PrintWindow` captured a black frame. Builds clean; Android fully checked. | Next Windows session (whitelist the exe or check by hand) |
| All (i18n) | Demo sample data on the role pages (team names, invoices, audit rows) is English-only text in XAML. | Real apps load it from the API |
| iOS (CI) | `dotnet workload install maui` pulls the newest iOS SDK (27.2), which requires Xcode 27.2; `macos-latest` has at most Xcode 26.6 → build error "requires Xcode 27.2". Local machine is on iOS SDK 26.5. | Parked by the owner (2026-11-29). Fix: pin the workload (`dotnet workload install maui --version <workload set matching Xcode 26.x>`), or wait for a runner image with Xcode 27.2 |

---

## Decisions (ADR-lite)

| # | Date | Decision | Why | Alternatives rejected |
|---|---|---|---|---|
| D1 | 2026-11-22 | Native XAML + MVVM (CommunityToolkit.Mvvm) | Native performance/feel; best-documented MAUI path | Blazor Hybrid (WebView), C# Markup |
| D2 | 2026-11-22 | Lucide icon **font** + generated `Icons` class, pinned `lucide-static@1.68.0` | Same set as the web reference project (taskflow-ui); one asset; tintable | Material Symbols, Fluent, per-icon SVG |
| D3 | 2026-11-22 | MAUI animations + Lottie (`SkiaSharp.Extended.UI.Maui`) | Built-ins cover UI motion; Lottie for illustrations | Built-ins only |
| D4 | 2026-11-22 | Two projects: Core (net10.0, no MAUI) + App | Logic testable with plain `dotnet test` | Single project |
| D5 | 2026-11-22 | Facade (feature state) + Repository (endpoint) pattern | Mirrors ASP.NET application service + repository; mirrors taskflow-ui's facade/repository | Redux-like store, Mediator |
| D6 | 2026-11-22 | Components push values in `propertyChanged`; no bindings inside components | Faster, no compiled-binding warnings, consumer's BindingContext untouched | Internal `RelativeSource` bindings, ControlTemplates with TemplateBinding |
| D7 | 2026-11-22 | One `xmlns:ui` for the whole kit via `XmlnsDefinition` | Pages don't care which folder a component lives in | One xmlns per category |
| D8 | 2026-11-22 | 3-level tokens; semantic colors swapped at runtime by replacing the theme ResourceDictionary | Supports more than light/dark (brand / high-contrast themes) | `AppThemeBinding` everywhere |
| D9 | 2026-11-22 | `ScreenState` enum + `StateView` organism for every data screen | Impossible to show loading and error at once; 4 states for free | Separate booleans |
| D10 | 2026-11-22 | Custom header (`AppHeader` via `ScreenLayout`), native nav bar hidden | Identical across platforms | Native NavigationPage bar |
| D11 | 2026-11-22 | Fonts registered by alias (`FontRegular`, `FontSemibold`, `Lucide`) | Swap typeface in one place | Referencing file names in styles |
| D12 | 2026-11-22 | Pinned `Microsoft.Maui.Controls` 10.0.130 + `CommunityToolkit.Maui` 16.0.0; `global.json` pins SDK 10.0.x | Toolkit 17 targets .NET 11; toolkit 16 needs MAUI ≥ 10.0.90 | Using the workload default MAUI version |
| D13 | 2026-11-22 | `ApiClient` returns `ApiResult<T>` and parses ProblemDetails | Predictable error handling, field errors map to forms | Throwing exceptions |
| D14 | 2026-11-22 | Gallery page as the "Storybook" | MAUI has no Storybook; an in-app page shows real rendering per platform | External tooling |
| D15 | 2026-11-22 | **Customization contract**: shared `Tone`, `ControlSize` (`Size`), `TileShape`, `CornerRadius`, `…Color` overrides; unset = token, applied via `SetColor` (Components/Foundation.cs) | Every component customizable the same way; overrides never break theming | Per-component enums (`BadgeVariant`, `ButtonSize`, `AlertVariant` were removed) |
| D16 | 2026-11-22 | `AppButton.ButtonColor` builds a code Style (BasedOn the variant) with derived pressed/hover/disabled shades | VisualState setters beat local values (G11) | Setting BackgroundColor locally |
| D17 | 2026-11-22 | Shared bases: `FramedInputBase` (picker/date/time frames) and `FieldBase` (label + control + error/hint) | New inputs/fields get identical behavior for free | Copy-pasting frame/field code |
| D18 | 2026-11-22 | Gallery split into hub + one page per level | One long page with ~350 elements is slow to open | Single gallery page |
| D19 | 2026-11-29 | GitHub private repo + template flag; SemVer tags `vX.Y.Z` = `TemplateInfo.TemplateVersion`; CI required on Windows + Android only | `main` always green; apps can diff template versions; no Mac yet | `dotnet new` template package (Phase 6), required macOS job |
| D20 | 2026-11-29 | Refresh failure split into **Rejected** (expire session) vs **Unavailable** (keep session) | Going through a tunnel must not sign the user out | Expire on any refresh failure |
| D30 | 2026-11-29 | JSON = source-generated `AppJsonContext` **only** (reflection fallback removed); trim analyzer on in Core (`IsTrimmable`) and app (`EnableTrimAnalyzer`) | 0 trim warnings in our code, enforced by CI; an unregistered DTO fails in Debug instead of silently in a trimmed Release | Keeping `DefaultJsonTypeInfoResolver` as a fallback (9 trim warnings, Release-only failures); a CI log-parsing step |
| D31 | 2026-11-29 | `-p:PerfBaseline=true` build switch: Release + mock API + `[perf] <Screen> ready in N ms` lines (from `BasePage`) | Release numbers need the demo data (Release talks to the real API); repeatable baseline for anyone | Measuring Debug builds (not representative); a separate build configuration |
| D29 | 2026-11-29 | App-level tests = xUnit on a test-only `net10.0` target of the app (Microsoft's documented approach), not Appium / device tests | Runs in CI in seconds with plain `dotnet test`; covers ViewModels and component logic | Appium (needs devices/emulators in CI, slow, flaky); MAUI device-test runner |
| D28 | 2026-11-29 | Scaffolding = PowerShell scripts inserting at `[scaffold]` marker comments; `dotnet new` packaging deferred | Scripts read the app name from `src/*.Core`, so they keep working after `new-app.ps1`; markers make insertions exact and fail loudly | Regex guessing of insertion points; a `dotnet new` template now (adds a packaging/versioning burden while the template still changes weekly) |
| D27 | 2026-11-29 | Tutorials are real, runnable code inside the template (Features/Learn), removable with the Gallery | Readers run, read and change them; tests and screenshots stay true | Code snippets only in Markdown; a separate samples repo |
| D25 | 2026-11-29 | Sample second language = **Hindi**; Arabic removed (RTL code kept) | Owner's audience is Indian; RTL support stays generic and tested on screen | Shipping Arabic as the sample |
| D26 | 2026-11-29 | Push = interface + no-op + documented FCM flow; no provider package in the template | Provider choice, Firebase project and certificates are per app; a fake provider would mislead | Shipping Plugin.Firebase pre-wired |
| D24 | 2026-11-29 | Cache on `Microsoft.Data.Sqlite` as a key/JSON store in Core | Microsoft-maintained, no reflection mapping (trim/AOT-safe), testable with a real DB in Core tests | `sqlite-net-pcl` (plan's suggestion; reflection ORM), JSON files |
| D22 | 2026-11-29 | Translations in `Core/Resources/Strings*.resx` (typed class generated at build) | Validation and facade messages are user-facing and produced in Core; one string table | App-only `AppResources.resx` |
| D23 | 2026-11-29 | `{x:Static res:Strings.Key}` + rebuild the Shell on language change | Zero per-string binding cost, compile-checked keys, trim-safe | Translate markup extension with live indexer bindings |
| D32 | 2026-12-05 | **One Shell per area** (`AreaShell` built in code from `AppAreas`), `AreaRouter` swaps `Window.Page` | A role's menu, layout and routes stay separate; "which page appears when" is one table; guard in `OnNavigating` | One Shell with all pages + `IsVisible` per role (leaks routes, tangled menus) |
| D33 | 2026-12-05 | Sidebar lives in `ScreenLayout.Sidebar` (docked ≥ 840 px, drawer + menu button below), not a separate `AreaLayout` | Pages stay plain `ScreenLayout` pages; `AreaShell` injects the `SideNav` | A new layout every area page must use |
| D34 | 2026-12-05 | Member area key = `Routes.Main` ("main") | Existing `//main/home` deep links keep working | Renaming the TabBar route |
| D35 | 2026-12-05 | Multi-role users supported (area switcher rows), phones use a drawer | Owner did not answer either question; these are the common defaults | Single role only; tabs on phones |
| D36 | 2026-12-05 | Access is UX, not security: roles/permissions come from the API profile, the API must return 403 | The client can always be bypassed | Trusting client checks |
| D21 | 2026-11-29 | Infrastructure as Core interfaces (`IConnectivityService`, `ICrashReporter`, `ITokenRefresher`) + MAUI/SDK impls registered in `MauiProgram` | Testable with fakes; vendor SDK swap is one line | Calling MAUI `Connectivity` / Sentry directly from facades |

---

## Gotchas (already paid for — don't pay again)

| # | Symptom | Cause | Fix / rule |
|---|---|---|---|
| G1 | `CS0104 'ViewState' is ambiguous` | MAUI already has `Microsoft.Maui.Controls.ViewState` | Our enum is named **`ScreenState`**. Avoid type names that MAUI already uses (`ViewState`, `Frame`, `Shadow`, `Image`, `Border`…). |
| G2 | `Icons.Icons.FontFamily` / namespace-vs-class clash | Class `Icons` inside a namespace `...Atoms.Icons` | Folder/namespace is **`Atoms/Iconography`**; never name a folder like a class inside it. |
| G3 | Windows build: `MSB3030 could not copy …HybridWebView.js / WebView2Loader.dll` | `SkiaSharp.Extended.UI.Maui` 3.0.0 pulls `Microsoft.Maui.Controls.Compatibility` 9.0.82 | Pin `Microsoft.Maui.Controls.Compatibility` to the same version as `Microsoft.Maui.Controls`. |
| G4 | `NU1605 package downgrade Microsoft.Maui.Controls` when adding CommunityToolkit.Maui | Toolkit requires a newer MAUI than the workload's `$(MauiVersion)` | Reference `Microsoft.Maui.Controls` with an explicit version ≥ the toolkit's requirement. |
| G5 | Windows crash at launch: `InvalidOperationException: Pending Navigations still processing` | Startup page navigated from `OnAppearing` while Shell was still creating it | `NavigationService.GoToRootAsync` dispatches via `Shell.Dispatcher.DispatchAsync`. Don't call `Shell.GoToAsync` directly from early lifecycle events. |
| G6 | Windows: crash produced no log | WinUI UI-thread exceptions don't hit `AppDomain.UnhandledException` | `Platforms/Windows/App.xaml.cs` hooks `UnhandledException` → `CrashLogger`. Log path: `{AppDataDirectory}/logs/crash.log`. |
| G7 | Screenshots of the Windows app taken from the agent's shell are fully white (even the stock MAUI template) | Screen copy can't see WinUI/DirectComposition content | **Solved 2026-11-28:** capture the window with Win32 `PrintWindow(hwnd, hdc, 2)` (`PW_RENDERFULLCONTENT`), drive it with UI Automation. Android: `adb shell screencap` + `adb pull` (not `exec-out >` in PowerShell 5.1, which corrupts binary). |
| G8 | Screen reader / UI Automation saw an input as plain text; button name stuck at "Sign in, loading" | `SemanticProperties.Description` set on a container hides the native control; clearing a description on Windows doesn't reset the native name | Put descriptions on the **native** control (`AppEntry.Description` → inner Entry); always *set* a description, never clear it (`AppButton.ApplySemantics`). |
| G9 | Implicit `Entry` style didn't apply to `BorderlessEntry` | Implicit styles match the exact type only | Use `ApplyToDerivedTypes="True"` on implicit styles that subclasses must inherit. |
| G11 | A locally set button color would be replaced by the theme color while pressed/disabled (avoided by design) | In MAUI, **VisualState setters have higher priority than local values** | Put state colors in a Style (see `AppButton.CustomStyle`); local values only for properties no visual state touches. |
| G12 | Field named `Frame` in a component hid `VisualElement.Frame` | MAUI already uses `Frame` (and `Shadow`, `Image`…) | Name it `FieldFrame` etc. Same family as G1. |
| G13 | Setting a `Color` on a `Brush` property (Border.Stroke) | Type mismatch risk | `SetColor` wraps colors in `SolidColorBrush` for Brush properties. |
| G14 | Android 15: the keyboard covered the login button and the page could not scroll to it | .NET 10 draws edge-to-edge; layouts get no keyboard inset unless the window **resizes** AND the layout opts in | `AuthLayout` sets `SafeAreaEdges = All` and switches `WindowSoftInputModeAdjust` to **Resize** only while loaded (Pan elsewhere). Both are required (tested each alone). App-wide Resize lifts the Shell tab bar above the keyboard on tab pages. |
| G15 | Chips clipped (top on Android inside a ScrollView, bottom on Windows); FlexLayout one gap too tall | `FlexLayout` mis-measures children that have a `Margin` | Never put `Margin` on FlexLayout children: wrap each in a `ContentView` with `Padding` (ChipGroup) or use a StackLayout when it fits. |
| G16 | `CornerRadius="999"` "pill" button drawn as an ellipse on Windows | WinUI does not clamp a radius larger than half the height | `AppButton` clamps to `Height / 2` on SizeChanged. |
| G17 | Windows showed a second back arrow in the title bar next to `AppHeader`'s | Shell still renders its back button in the WinUI title bar with the nav bar hidden | `BasePage` sets `BackButtonBehavior.IsVisible = false` **on Windows only** (on iOS it would disable swipe-back). |
| G18 | Windows pickers: Title rendered as a header above the box (taller field), extra native chevron / calendar glyph | MAUI maps `Picker.Title` to `ComboBox.Header`; WinUI templates draw their own glyphs | `BorderlessHandlers` (Windows): Title → `PlaceholderText`, collapse `HeaderContentPresenter` / `CalendarGlyph`, transparent glyph brushes. |
| G19 | Android status-bar icons white on the light theme (invisible) | Edge-to-edge: the app must set the bar icon appearance itself | `SystemBars.Apply` (called by `ThemeService` + on window Created) sets `AppearanceLightStatusBars/NavigationBars`. |
| G20 | On the emulator the keyboard collapsed to a thin black strip / "Try out your stylus" sheet | Gboard switches to stylus/hardware mode after `adb shell input text` | Emulator artifact, not the app: `adb shell settings put secure stylus_handwriting_enabled 0` and force-stop Gboard. Check `dumpsys input_method` `inputType` instead of trusting the picture. |
| G21 | A test that switches language could change other tests' strings | `Strings.Culture` is static | Leave it null; resources follow `CurrentUICulture`, which is per async flow. `Languages.Apply` sets the thread/default cultures only. |
| G22 | Arabic garbled / `§` became `Â§` after a scripted edit | PowerShell 5.1: BOM-less UTF-8 scripts read as ANSI; `Get-Content`/`Set-Content` default to ANSI | Edit with `[IO.File]::ReadAllText/WriteAllText` + `UTF8Encoding($false)`; save `.ps1` with non-ASCII text with a BOM. |
| G23 | A multi-line PowerShell `.Replace()` did nothing | File has CRLF endings | Use the Edit tool for multi-line changes; check line endings first. |
| G27 | Soft Banner (IsSolid=False) kept white text | `ClearValue(TextColor)` does **not** remove a value set with `SetDynamicResource` | Switch back by setting the other token explicitly (`SetDynamicResource(..., "TextPrimary")`), never ClearValue. |
| G28 | Agent shell could not click the Windows app (cursor stays 0,0; `SetCursorPos`/`mouse_event` ignored) and computer-use cannot target the unpackaged exe | Shell runs sandboxed without access to the input desktop | Open the screen directly: `AppTemplate.exe apptemplate://gallery/molecules` (command-line deep link), then UIA `ScrollPattern` + `PrintWindow`. Input-driven checks (typing, taps) on Android via `adb shell input`. |
| G29 | `ChartCard`: `Tone.Primary` in a field initializer → CS0236 | `Card` (the base class) has a `Tone` property, so `Tone.X` resolved to the property | Name the new property `SeriesTone`; write `Components.Tone.X` inside Card subclasses. |
| G30 | SearchResultsList stayed blank (loading) on Android | `StateView` starts in `Idle`; the wrapper's default `State` (Content) never raised propertyChanged, so it was never forwarded | Push initial values to inner components in the constructor when your default differs from theirs. |
| G31 | Windows UIA `ScrollPattern.SetScrollPercent` sometimes jumped to the top on the first call | Lazily measured content | Call it twice or verify layout on Android with `adb shell input swipe`; Buttons (Invoke pattern) are reliable to click on Windows. |
| G32 | Generated C# glued together (`</summary>public class`) | PowerShell here-strings (`@' '@`) drop their final newline | Join here-string pieces with an explicit "`n". |
| G33 | Generated feature broke `LocalizationTests` | Every `Strings.<culture>.resx` must have every key | `new-feature.ps1` adds the keys to each translation too (English text + a "Translate" comment). |
| G34 | App tests crashed: `NotImplementedInReferenceAssemblyException` | `SemanticScreenReader` (and other Essentials APIs) don't exist in the plain `net10.0` build | Kit calls `ScreenReader.Announce` (Components/Foundation.cs), a no-op outside platform builds. Same seam idea for any platform API a tested class touches. |
| G35 | `XamlParseException: StaticResource not found for key ControlHeightMd` in a test | XAML components resolve `{StaticResource}` from Application resources | Call `AppResources.Ensure()` (loads the real Palette/Tokens/LightTheme/Styles files) at the start of that test. |
| G36 | TalkBack found an unnamed tappable area in `ImageCarousel` | The description was on the slide container, the tap gesture on the inner `Border` | Put `SemanticProperties.Description` on the view that has the gesture/command (same family as G8). |
| G37 | A deep link was ignored when the app was re-opened after leaving it with Back (process still alive) | Android delivers the intent in `OnCreate` **before** the new window/Shell exists; `OpenPendingAsync` took the link from the inbox, then returned on `Shell.Current == null` | Check for the Shell **before** taking the link; `App.CreateWindow` calls `DeepLinkService.WindowCreated()` so the link waits for the new Startup page. Test all three: cold, warm, after Back. |
| G38 | `uiautomator dump` listed icon glyphs as unnamed text | The plain dump includes views hidden from accessibility | Audit with `uiautomator dump --compressed` (what TalkBack sees). `AppIcon` is already out of the tree. |
| G39 | Release build on the emulator: "No connection" at sign-in | Release uses the real API (`AppEnvironment`), not the mock | Measure with `-p:PerfBaseline=true` (D31). |
| G40 | `adb shell screencap /sdcard/s.png` from Git Bash failed | Git Bash rewrites `/sdcard/...` into a Windows path | `export MSYS_NO_PATHCONV=1` before adb commands with device paths (PowerShell is fine). |
| G41 | Long labels cut mid-letter in buttons at 200 % font; list titles truncated while subtitles wrapped | `Button` had no `LineBreakMode`; `ListItem` title `MaxLines=1` | `AppButton` inner button `TailTruncation`; `ListItem` title `MaxLines=2`. Check with `adb shell settings put system font_scale 2.0`. |
| G26 | A data-bound checkbox in a list kept toggling itself back | `AppCheckBox` runs `Command` with the checked value whenever `IsChecked` changes, including from a binding | **Fixed in Phase 5:** `Command` now runs only for user toggles. Tutorial 2 still uses an `IconButton` row (fine either way). |
| G25 | A cache test took 60 s | Deleting a row while the same store's SELECT reader was still open (shared cache) waits for the busy timeout | Close readers before writing; no shared-cache mode; `DefaultTimeout = 5`. |
| G24 | Windows screenshots of the Arabic UI were mirrored (title bar text backwards) | `PrintWindow` on an RTL window draws into a mirrored DC | Flip the bitmap horizontally (`winshot -Flip`); the real screen is fine. |
| G42 | App aborted on launch with "No assemblies found" | `adb shell pm clear` wipes Fast Deployment's assemblies in Debug builds | Don't `pm clear` a Debug install; reinstall with `dotnet build -t:Install -f net10.0-android`. |
| G43 | Rebuilt Windows exe showed a black frame in `PrintWindow` | Avast CyberCapture sandboxes unknown new exes | Not the app. Check on Android, or have the owner whitelist the build output. Don't try to get around the antivirus. |
| G44 | A pushed page registered in two Shells / guard didn't see a route | `Routing.RegisterRoute` is global and Shell roots must be unique per Shell | Pushed routes are registered **once** (`AppAreas.RegisterRoutes`); route names unique across areas (only Settings is shared as a menu page). `AreaTests` checks it. |
| G45 | Area opened on a page the user may not see (home hidden by permission) | Area home = first menu page, even if its permission filters it out | `AreaShell.HomeRoute` = area home if visible, else first visible menu page; `Build` falls back to it. |
| G10 | PowerShell `cd` to the 8.3 temp path (`WIN11~1`) failed, and a command ran in the repo instead | Short path not resolvable by `Set-Location` | Resolve with `(Get-Item path).FullName` and `Set-Location -LiteralPath`. |

---

## Reference

- Folder structure and CDD conventions were adapted from the web project **taskflow-ui** (Angular; atoms/molecules/
  organisms under `shared/ui`, layouts, features with facade + repository, `docs/SESSIONS.md` log).
  Differences: MAUI has no Storybook → Gallery page; no 5-file rule → `.xaml` + `.xaml.cs` (or one `.cs`);
  validation engine → simple `Validate` rules.

---

## Session log

Newest first. Each entry: what changed, why, decisions, gotchas, what is unverified.

### 2026-12-05 — Phase 10: roles, areas and access (multi-role apps)

**Why:** owner wants docs a developer can follow to build an app with several logins (Admin, Manager, Accountant…),
each with its own master layout (sidebar + header) and pages, plus a public part where some actions need sign-in,
and to learn *which page appears when*. Answered "Docs + template code".

**What changed**
- Core: `Auth/Access.cs` (`Roles`, `Permissions`, `Access` rules, `AreaAccess`, `AreaPicker`); `UserProfile.Roles`
  / `Permissions` + `IsInRole` / `Can`; `RegisterRequest` + `auth/register`; `AuthFacade.RegisterAsync`; fake users per
  role (`FakeAuthRepository.UserFor`, token carries the email so restore works); 45 strings (en + hi). 9 new tests.
- App: `Areas/` (`AreaDefinition`, **`AppAreas` = the map**, `AreaShell` + guard, `AreaRouter` + `IAreaNavigator`);
  `AppShell` deleted; `App`, Startup/Login use the router. UI kit: `SideNav` organism, `ScreenLayout.Sidebar`
  (docked/drawer), `AppHeader.BackIcon/BackDescription`, overlay spans columns; Gallery sections.
- Demo pages: Public (Landing, Register, Request a quote), Forbidden, Manager (Dashboard, Team, Add lead), Admin
  (Dashboard, Users, Audit log), Accountant (Dashboard, Invoices). `new-feature.ps1` now inserts into `AppAreas.cs`.
- Docs: new `roles-and-areas.md`, tutorial 04 (add a Support area), screenshots `docs/images/roles/`; AppShell
  references replaced in architecture, guide, rules, atomic-design (SideNav row), overview, techstack, learn/*, CLAUDE.md.

**Decisions:** D32–D36. **Gotchas:** G42–G45.

**Verified:** Windows + Android builds 0 warnings; Core 104/104, App 75/75. Android emulator: landing → guest quote →
login → back to quote; manager drawer, Team, Forbidden + "Back to my home", landscape docked sidebar, sign-out confirm;
owner@ (no Add lead, switch to Accountant, restart restores last area, switch to Member tabs); Gallery SideNav.

**Unverified / left:** Windows visual check of the new screens (Avast, G43); `new-feature.ps1` not re-run after the
marker moved to `AppAreas.cs`; the HomeRoute fallback (G45) is covered by build + tests only; iOS/Mac not run.
Emulator rotation settings were changed during the check (`accelerometer_rotation` 0, `user_rotation` 0).

### 2026-11-29 — Phase 7 chunks 2–3: accessibility pass, performance baseline, Release checks (Phase 7 done)

- **Release / trim:** Android Release with trim analysis visible showed 9 warnings in our code (all JSON reflection:
  `ApiClient`, `InMemoryCacheStore`, `SqliteCacheStore`). Fixed by dropping the reflection fallback and using
  `JsonTypeInfo<T>` overloads (`ApiClient.TypeInfo<T>()`), D30; +1 Core test (unregistered DTO throws). Trim analyzer
  now on in Core + app, so CI (warnings as errors) guards it. 21 third-party warnings remain (performance.md §9).
- **Performance baseline** (performance.md §11, emulator): cold start ~1.13 s, Home ready +~320 ms, Gallery Atoms
  ~240 ms warm / ~0.8–1.0 s first, APK 44.6 MB universal (about 27 MB per-ABI install). New `-p:PerfBaseline=true`
  switch + `[perf]` lines in `BasePage` (D31).
- **Accessibility:** Android audit of every screen with `uiautomator dump --compressed` (TalkBack's tree; ad-hoc
  scripts: deep link, scroll, list clickable/focusable nodes with no name in their subtree). Found + fixed: Settings
  used raw `Switch`es with no name, now `ui:SwitchRow` (names the switch after its title); Gallery native Switch/Slider
  and standalone date/time pickers got `Description`s; `ImageCarousel` description moved to the tappable frame (G36).
  Windows UIA audit (Narrator's tree): pages clean after the picker fix; Organisms times out (Known issues).
  200 % font: list titles now wrap to 2 lines, button labels ellipsize (G41). +2 app tests.
- **Bug found while testing:** deep links lost when the app was re-opened after Back (G37), fixed in `DeepLinkService`
  + `App.CreateWindow`; verified cold, warm and after-Back on Android.
- **Contrast token changes** from chunk 1 checked on screen: Android Gallery Atoms + Molecules, light + dark; borders
  and placeholders clearly visible, deeper red fine. (Windows uses the same tokens; not re-screenshotted.)
- Verified: Core 95/95, App 66/66, Windows + Android Release builds 0 warnings (warnings as errors), Windows Debug 0.
  **Not verified:** a spoken TalkBack/Narrator/VoiceOver run-through (audits were tree-based), real-device numbers,
  the Settings SwitchRow look on Windows, CI on this branch (not pushed yet).

### 2026-11-29 — Phase 7 chunk 1: app test project + contrast audit

- **App tests** (`tests/AppTemplate.Tests`, 64): the app gained a test-only `net10.0` target (OutputType Exe only for
  platform TFMs; CA1416 muted there). Component tests through the visual tree (AppButton loading/click, FormField
  error/hint, ChipGroup single/multi, AppCheckBox G26, BottomSheet open/close/scrim, ConfirmSheet + ActionSheet results,
  theme swap vs AccentColor override), ViewModel tests (Login 4, Home 4) with fakes in `TestSupport.cs`.
  Added to CI (`-p:TreatWarningsAsErrors=true`). Decision D29.
- **Contrast audit, automated** (`TokenContrastTests`, both themes, real token files). Found and fixed:
  Light `Danger` on `DangerSoft` 4.41 → Danger Red600→Red700 (+ new Red800 pressed); Light `TextMuted` 2.56 →
  Neutral400→500; `BorderStrong` Light 1.48 / Dark 1.72 → new Neutral450 (#8392A6) / Neutral500 (3.2 / 3.7).
  Visible effect: darker input/outline borders and placeholders, deeper red.
- `ScreenReader.Announce` seam replaces direct `SemanticScreenReader.Announce` in 5 components (G34). G35.
- Verified: Core 94/94 + App 64/64 (Release, warnings as errors), Windows + Android Release builds 0 warnings.
  **Not verified:** the token color changes on screen (darker borders / placeholders / red) — look at Gallery Atoms + Molecules, light + dark.
- **Next session, in order:** (1) check CI on the pushed branch `feature/phase-7-quality`; (2) look at the new token
  colors on Windows + Android; (3) chunk 2: TalkBack walk-through of every Gallery page (uiautomator dump: every
  clickable node needs text or content-desc) + large font (`adb shell settings put system font_scale 1.3`), fix
  findings; (4) chunk 3: Release startup time (`adb shell am start -W`), Gallery Atoms open time, APK size, trimming
  warnings → record numbers in Current status. Appium pixel tests not planned (D29).

### 2026-11-29 — Phase 6: scaffolding scripts + snippets

- **`scripts/new-feature.ps1`** (`-Name`, `-Item`, `-Title`, `-Route`, `-WhatIf`): Core models / repository + fake /
  facade, 5 facade tests, page + ViewModel, and wiring at `[scaffold]` markers (ApiEndpoints, AppJsonContext, Routes,
  AppShell, MauiProgram repo-by-UseMockApi + facade + page, DeepLinkService `<scheme>://<route>`, Strings.resx and
  every Strings.<culture>.resx).
- **`scripts/new-component.ps1`** (`-Level`, `-Category`, `-Name`, `-Xaml`, `-WhatIf`): code (Border) or XAML
  (ContentView) component with Text/Tone/Size/CornerRadius/AccentColor/ContentColor, xmlns line for new categories,
  Gallery starter section, catalog row printed; rejects MAUI-clashing names (G1/G2/G12) and duplicates.
- Shared helpers `scripts/scaffold-common.ps1` (ASCII only, G22; keeps each file's CRLF and BOM).
- **Snippets:** `.vscode/apptemplate.code-snippets` (un-ignored in .gitignore) + `tools/snippets/AppTemplate.snippet`:
  `bp`, `bp2`, `bpcolor`, `obs`, `cmd`.
- Markers added (comments only) to ApiEndpoints, AppJsonContext, Routes, AppShell.xaml.cs, MauiProgram (2),
  DeepLinkService, Gallery Atoms/Molecules/Organisms pages. Decision D28 (dotnet new deferred). Gotchas G32, G33.
- Verified: generated `Orders`, `PriceTag`, `StatusPill -Xaml` (new category) → Windows + Android 0 warnings,
  99/99 tests (94 + 5 generated); Orders opened via its deep link on Windows + Android; StatusPill in the Gallery.
  Generated samples removed afterwards. **Not verified:** scripts under PowerShell 7 / macOS (written for 5.1;
  paths use backslashes), Visual Studio snippet import (VS Code snippets only checked as valid JSON).

### 2026-11-29 — Phase 5 finished: charts, sheets, toasts, carousel, search list, split layout

- **New:** `ChartCard` (molecule; line / bar / donut via Microsoft.Maui.Graphics, legend, redraw on theme change),
  `ConfirmSheet` + `ActionSheet` (BottomSheet subclasses with `ShowAsync()`; BottomSheet got `Closed` / `OnClosed`),
  `ToastHost` (in-app toasts with tone + action), `ImageCarousel` (captions, auto-play, peek, looping),
  `SearchResultsList` (FilterBar + StateView + CollectionView paging), `TabletSplitLayout` (layout).
  Sample images `Resources/Images/sample_slide_*.svg` (Gallery only).
- **Services:** `ScreenLayout` / `AuthLayout` implement `IOverlayHost` (root grid + lazy ToastHost). `DialogService`
  and `ToastService` find it via `OverlayLocator` and use the kit's sheets / toasts; native fallback otherwise.
  `IDialogService.ConfirmAsync(..., destructive)` and `IToastService.ShowAsync(message, tone, actionText, action)` added.
  Sign-out confirm is destructive. Fixes the Android stock-dialog and Windows no-toast known issues.
- **ScreenLayout.MaxContentWidth**: centered at token `ContentMaxWidth` (640 → 840) on wide windows; 0 = full width.
  Fixes "content stretches across the desktop".
- **AppCheckBox** (G26): Command only on user toggles.
- Checked on screen: Windows (charts, toasts incl. Undo, destructive ConfirmSheet, centered content) and Android
  (all charts, carousel, filter + paging past 15 rows, split layout phone mode, ActionSheet with icons, toast Undo).
  Fixed during the check: G30 (SearchResultsList blank).
- Gotchas: G29–G31. **Not verified:** iOS / Mac; TabletSplitLayout two-pane mode on a real tablet (logic + Windows
  width only), ChartCard in dark theme, carousel auto-play over a long time.

### 2026-11-29 — Phase 5 chunk 1: on-screen check + fixes

- Checked on **Windows** (light, 520×980 window) and **Android** emulator (light, dark, Hindi): Banner/InlineAlert
  variants, both Timelines + single items, CalendarStrip (7-day and 14-day scrolling), chat bubbles, composer.
  Tapped on Android: composer send (enables with text, sends, clears, dims), Banner close + "show again" (two-way
  `IsDismissed` round-trips). UIA tree: each close button is its own "Dismiss" element (G8 fix holds).
- **Fixed:** soft Banner had unreadable white text (G27); CalendarStrip header showed the window's middle month
  ("December" with Nov 29 selected) → selected day's month while in view; MessageComposer send button did not look
  disabled → opacity 0.4 (IconButton's local fill has no Disabled state).
- **Added:** Windows routes a deep link given as the first command-line argument (`MauiProgram.ForwardDeepLinks`),
  documented in architecture.md §6d. Needed because the agent shell cannot click the Windows app (G28).
- **Not verified:** RTL bubble tail (Hindi is LTR; Arabic removed), Windows dark theme, iOS/Mac.

### 2026-11-29 — Phase 5 chunk 1: Banner, Timeline, CalendarStrip, ChatBubble, MessageComposer

- **InlineAlert** gained `IsSolid`, `ActionText` + `ActionCommand`, `IsDismissible`, `IsDismissed` (two-way),
  `DismissCommand` (variant over a new component, atomic-design §2). Its screen-reader description moved from the Border
  to the text block, because a description on a container hides its buttons (G8). `OfflineBanner` inherits all of it.
- **Banner** (Molecules/Feedback): InlineAlert preset (Primary, solid, square, dismissible), like `OfflineBanner`.
- **TimelineItem** + **Timeline** (Molecules/Data): `TimelineState` Done/Current/Pending, `TimelineStep` record for
  `ItemsSource`; the line above/below the marker is colored by progress; `IsFirst`/`IsLast` trim the ends (Timeline sets them).
- **CalendarStrip** (Molecules/Navigation): week window from the culture's first weekday, `DayCount` > 7 scrolls,
  `MarkedDates` dots, month header + prev/next, `SelectedDate` two-way (window follows it).
- **ChatBubble** + **MessageComposer** (new category **Molecules/Messaging**, added to `XmlnsDefinitions.cs`). Bubble tail
  corner is computed from `EffectiveFlowDirection` on `Loaded` (corner radii are physical). Composer syncs `Text` with
  its inner `AppEntry` via PropertyChanged (no bindings inside components), sends on button or keyboard Send, clears after.
- Gallery Molecules page: new Feedback rows + Timeline / CalendarStrip / Messaging sections; `GalleryViewModel` demo data.
- Gotchas: inside a `Grid` subclass, `Add(view, col, row)` is an extension method, so write `this.Add(...)`;
  `SetRowSpan(view, n)` is ambiguous there, so cast to `(IView)`. A `Count` property on a Layout subclass hides `Layout.Count` (CS0108).
- Pill `AppEntry` radius = half its height (20/24/28), not 999 (G16 family).
- Verified: Windows + Android builds 0 warnings, 94/94 tests. **Not verified:** nothing was run on screen yet (timeline
  line alignment, calendar cell sizes on phones, bubble max width, composer send/clear, RTL tail, Hindi weekday names).

### 2026-11-29 — Docs sync after Phase 4 + learning track

- **Why:** a docs audit found `overview.md`, `techstack.md` and the README feature table still described the
  template as of Phase 2.
- **Updated:** `overview.md` (Molecule count 23, full Core/App folder map incl. Caching, DeviceServices, Diagnostics,
  Links, Localization, Network, Push, Resources, Features/Learn, CI; request path with cache decorator + refresh;
  demo list incl. language, photo/share/help, tutorials, deep links; link to the learning track), `techstack.md`
  (Microsoft.Data.Sqlite, Logging.Abstractions, typed resources, Essentials wrappers, lifecycle events, CI, new
  architecture choices), README (Sessions / Offline / Translations / Device features / Deep links & push /
  Diagnostics / Learning track rows; repo map).
- **Decision (owner):** repository stays **private**; license and going public are on hold until discussed (plan.md Phase 9).
- **Still open for a public release:** move internal notes (`memory.md`, `plan.md`) out of the public docs; a fresh
  reader's walkthrough of the learning track; tutorials not run on Windows/iOS.

### 2026-11-29 — Phase 9 (part 1): learning track + tutorials

- **Why:** the owner will make the template public for C#/.NET developers who know backend but not app development;
  the reference docs assumed MAUI knowledge and never named SOLID/reuse.
- **Docs:** `docs/learn/00-start-here.md` (who, reading order, first hour), `01-xaml-for-web-developers.md` (HTML/CSS
  ↔ XAML/styles table, XAML = object construction, page anatomy, layout, styles/resources, traps),
  `02-mvvm-and-binding.md` (BindingContext, INotifyPropertyChanged + toolkit generators, end-to-end sign-in trace,
  modes, commands, lists, state table, lifecycle, threads), `03-how-the-app-runs.md` (TFMs, platform folders,
  startup sequence, handlers, lifecycle, devices, localhost per platform, permissions, storage, debugging,
  shipping), `04-principles.md` (CDD, tokens, SOLID with real classes, reuse table, other rules, anti-patterns),
  `glossary.md`. README entry point + learning-track links; CLAUDE.md row.
- **Tutorials (D27):** runnable mini-apps in `Features/Learn` + `Core/Features/Learn`, opened from Components →
  "Learn by example" and by deep link `apptemplate://learn/{counter|todo|notifications}`:
  Counter (data flow, CanExecute, derived property), To-do (`TodoFacade` singleton + `ICacheStore`, `TodoRow`
  display model, subscribe/unsubscribe), Notifications (`NotificationCenter` singleton; page badge + hub "N unread" +
  App-level toast via `Received`; "Simulate a push tap" → `DeepLinkService`). Both facades reset on sign-out.
  Docs in `docs/learn/tutorials/` with 7 emulator screenshots (`docs/images/learn`, 540×1200, ≤131 KB).
- **Gotcha (G26):** `AppCheckBox.Command` receives the checked bool (not `CommandParameter`) and fires when a binding
  sets `IsChecked` → unusable for list rows bound to data (toggle loops). Rows use an `IconButton` + display model.
  Logged as a component issue for Phase 5.
- **Verified on the Android emulator:** all three tutorials work; to-do list survives a force-stop; delayed
  notification toast shows on the Home tab; "2 unread" on the hub; push-tap simulation opens To-do. Tests 88 → 94;
  Windows + Android builds 0 warnings.
- **Unverified:** tutorials on Windows/iOS; tutorial 2 "sign out clears the list" (logic + reset wiring only);
  the docs' exercises were not worked through.

### 2026-11-29 — Phase 4 chunk 4: deep links + push design (Phase 4 done); Arabic → Hindi

- **Deep links:** Core/Links: `DeepLinkRouter` (custom scheme + https base, `{name}` captures, query merged, foreign
  hosts/schemes rejected, builder may return null) and `DeepLinkInbox` (waits for app-ready + sign-in, newest only,
  cleared on sign-out). App: `DeepLinkService` (route table in `CreateRouter`: home, settings, gallery,
  gallery/{tokens|atoms|molecules|organisms}), `StartupViewModel` → `MarkReadyAsync`, `LoginViewModel` →
  `OpenPendingAsync`. Platform: `MauiProgram.ForwardDeepLinks` lifecycle events (Android OnCreate/OnNewIntent,
  iOS/Mac OpenUrl/ContinueUserActivity); `MainActivity` `[IntentFilter]` for `apptemplate`; https App Links filter
  commented (needs assetlinks.json); `CFBundleURLTypes` in iOS + Mac Info.plist. `AppSettings.DeepLinkScheme`, `WebLinkBase`.
- **Push (design only, D26):** `IPushService` + `PushMessage` (data `link`) + `NoPushService` registered; tap → deep
  link wired in `MauiProgram`; unregister on sign-out in `App`. Flow + Firebase setup checklist in architecture.md §6c.
- **Language (D25):** owner asked to drop Arabic and use an Indian language → `Strings.hi.resx` (Hindi, 61 keys,
  machine-assisted), `Languages.Supported` = en + hi. RTL support code stays (works for Urdu etc.).
- **Verified on the Android emulator** (`pixel_7_-_api_35`, adb at `C:\Program Files (x86)\Android\android-sdk`):
  cold-start link `apptemplate://gallery/atoms` → restored session → Atoms page; warm link `apptemplate://settings`
  → Settings; invalid link ignored, no crash. Part-3 rows (Change photo / Share / Help) render. **Arabic RTL on
  Android** (before removal): mirrored layout, chevrons, trend order correct. **Hindi** on Android: Settings, tabs,
  labels in Devanagari. Emulator and Windows left in English.
- **Tests:** 71 → 88 (router matching/rejection, inbox rules, push link parsing; localization tests moved to Hindi).
  Windows + Android Debug + Android Release (warnings as errors) builds clean.
- **Unverified:** iOS/Mac link handling (no Mac); https App/Universal Links (need a real domain); push with a real
  provider (design only); deep links on Windows (unpackaged: not supported, documented).

### 2026-11-29 — Phase 4 chunk 3: local cache + device services

- **Cache:** `ICacheStore` (Core/Caching) = key → JSON + saved time; `SqliteCacheStore` on **Microsoft.Data.Sqlite**
  (D24) in Core, file `AppDataDirectory/cache.db`, WAL, 5 s lock timeout, errors = miss; `InMemoryCacheStore` for tests.
  `CachedHomeRepository` decorator wraps the fake or real Home repository in `MauiProgram`: online → API → write
  cache; network/timeout/5xx → cache; offline → cache, no request; auth/validation errors never masked; MaxAge 7 days.
  `HomeFacade` offline first load now asks the repository. `App` clears the cache on sign-out (per-user data).
- **Device services:** Core/DeviceServices: `IPermissionService` (Granted/Denied/Blocked), `IMediaService`
  (camera + library → copy in cache dir), `IShareService`, `ILauncherService` + fakes. App: `Services/DeviceServices.cs`
  over MAUI (`MediaPicker.PickPhotosAsync` — .NET 10 API). Android `CAMERA` + `<queries>`; iOS/Mac
  `NSCamera`/`NSPhotoLibraryUsageDescription`. Settings: Change photo (action sheet → avatar), Share the app,
  Help & support (in-app browser to `AppSettings.SupportUrl`). 10 new strings (en + ar; ar later replaced by hi).
- **Bug caught by a test (G25):** deleting a corrupt cache entry while the SELECT reader was still open blocked for
  the 30 s busy timeout (twice, shared-cache mode) → read is closed before any write; shared cache removed.
- **Tests:** 58 → 71 (SQLite round-trip/restart/upsert/corrupt/broken path, decorator rules, facade offline + cache).
- **Verified:** Windows Debug + Android Debug + Android **Release with warnings as errors** builds clean; 71/71 tests;
  Windows run: signed in, Home loaded, `cache.db` written, Settings shows the new rows.
- **Unverified:** change-photo / share / help **not clicked** at runtime (would open OS pickers/browser on the owner's
  machine); camera + permission flow on Android/iOS; cold start offline from the cache on a device.
- **Note:** automated clicks during the RTL check flipped the owner's saved theme to Dark and language to System;
  restored to Light + English in `preferences.dat`.

### 2026-11-29 — Visual check: language switch + Arabic RTL (Windows)

- **Verified on Windows:** Settings → العربية rebuilds the Shell in Arabic, right-to-left, staying on Settings;
  Home, Molecules gallery (back arrow), sign-out dialog and Login all Arabic + RTL; the choice survives a restart;
  validation messages in Arabic. Restored English afterwards.
- **Fixed:** (1) directional glyphs did not mirror → `IconMirroring` (Atoms/Iconography): `AppIcon` and `IconButton`
  flip chevrons/arrows automatically in RTL (`ScaleX = -1`), `MirrorInRtl` to force on/off. (2) `StatCard` trends
  showed "4.2%+" → trend badge forced `FlowDirection=LeftToRight` (signed numbers reorder inside RTL text).
- **Gotcha (G24):** `PrintWindow` captures of an RTL window come out **mirrored** (title bar too) — a mirrored DC,
  not an app bug. The capture script flips the bitmap (`-Flip`). WinUI dialogs (`DisplayAlert`) are outside the
  window's UIA tree: click them by coordinates. MAUI `Entry` on Windows exposes no ValuePattern and SendKeys did not
  reach it; to change a saved setting for testing, edit `%LOCALAPPDATA%\User Name\com.companyname.apptemplate\
  Settings\preferences.dat` (sandboxed runs also write a copy under `Packages\<host>\LocalCache\Local\…`).
- **Unverified:** Android RTL (no emulator); `IconButton` press animation combined with the mirror (logic only).

### 2026-11-29 — Phase 4 chunk 2: localization + analytics

- **Localization:** `src/AppTemplate.Core/Resources/Strings.resx` (51 keys, English) + `Strings.ar.resx` (Arabic,
  machine-assisted — needs native review). Typed `Strings` class generated at **build** time by MSBuild
  (`StronglyTyped*` metadata on the EmbeddedResource in the Core csproj) — no VS designer file. `NeutralLanguage=en`.
  `Languages` (Supported list, `Resolve`, `Apply`) + `ILocalizationService` in Core; `LocalizationService` in the app
  (Preferences key `app.language`). Initialized in `MauiProgram` right after `Build()` (before any XAML).
  Language switch in Settings → `App.ReloadShell()`: new transient `AppShell`, `FlowDirection` RTL for Arabic,
  `AppShell.ShowTab(settings)` before swapping `Window.Page`. Translated: tabs, Login, Home, Settings, session toast,
  validation messages, Home offline texts. `LoginForm` got `EmailLabel` / `PasswordLabel` / `ForgotPasswordText`.
- **Decision:** strings in **Core**, not `src/AppTemplate/Resources/Strings/AppResources.resx` as plan.md said —
  validation + facade messages are user-facing and live in Core (D22).
- **Decision:** `{x:Static}` + Shell rebuild instead of a live-binding translate markup extension (D23).
- **Analytics:** `IAnalytics` (`Screen`, `Track`, `IsEnabled` consent) + `AnalyticsEvents` + `RecordingAnalytics`
  in Core/Diagnostics; `DebugAnalytics` (logs only, consent persisted) in the app. `BasePage` tracks screens and now
  reports `OnAppearing` failures to `ICrashReporter`. Events: login succeeded/failed (kind only), signed out, theme,
  language.
- **Gotchas:** (G21) `Strings.Culture` left null on purpose — lookups follow `CurrentUICulture` (per async flow), so
  tests can switch culture without leaking into parallel tests. (G22) PowerShell 5.1 reads a BOM-less UTF-8 `.ps1` as
  ANSI (garbles Arabic) and `Get-Content`/`Set-Content` default to ANSI (turned `§` into `Â§` in ci.yml) — use
  `[IO.File]` with explicit UTF-8. (G23) Some files are CRLF: multi-line `.Replace()` in PowerShell silently misses;
  use the Edit tool. In `@('a','b' + 'c')` the comma binds before `+` (dropped a line once — caught).
- **Tests:** 51 → 58 (resolve rules, every language has every key with the same placeholders, validation follows culture).
- **Verified:** Windows + Android builds 0 warnings; 58/58 tests.
- **Unverified (important):** the language switch and Arabic RTL were **not run on screen** — the Shell rebuild,
  `ShowTab`, and RTL layout of every component need a visual pass on Windows + Android. Directional glyphs
  (chevrons, back arrow) are not mirrored in RTL yet (Known issues). Gallery pages and component defaults stay English.

### 2026-11-29 — Phase 3 (repo, CI, versioning) + Phase 4 chunk 1 (refresh, connectivity, crash reporting)

- **Phase 3:** `git init`; private GitHub repo `kashyap369/maui-app-template` (created with `gh`, installed via winget;
  owner ran `gh auth login`), marked as a template repository. `.gitattributes`, `.github/workflows/ci.yml`,
  `CHANGELOG.md` (0.1.0 / 0.2.0 / 0.3.0), `TemplateInfo.TemplateVersion` = 0.3.0 printed by `new-app.ps1`, tag +
  GitHub release `v0.3.0`, CI badge in README, release + porting procedures in rules.md §10. CI green on `main`.
- **CI gotcha:** restore evaluates **every** TargetFramework in the csproj, so each runner needs the full `maui`
  workload (Windows also targets ios/maccatalyst) — installing only `maui-windows maui-android` failed with
  "workloads must be installed: ios". Actions bumped to v5 (Node 20 deprecation).
- **iOS CI** fails on Xcode version (Known issues). Owner decided to leave iOS for now; job stays optional.
- **Tag note:** `v0.3.0` points at the first commit, whose CI was red only because of the workflow bug; app code
  is identical to the green commit. Tag left in place (no re-tagging published tags).
- **Phase 4 chunk 1:**
  - Refresh tokens: `ITokenRefresher` / `TokenRefresher` (single-flight `SemaphoreSlim`, skips the call if another
    request already refreshed), `AuthHeaderHandler` retries once with a cloned request (body buffered first).
    Rejected → session expires; Unavailable (offline/5xx) → session kept. Separate `AuthRefresh` HttpClient without
    the handler (no recursion). DTOs `RefreshRequest` / `AuthTokens`.
  - Connectivity: `IConnectivityService` + `FakeConnectivityService` (Core/**Network** — not "Connectivity", G1/G2),
    `ConnectivityService` (MAUI; Internet only; events on UI thread). `HomeFacade` skips the API offline, keeps
    cached data, reloads when back online. `OfflineBanner` molecule (InlineAlert preset; `InlineAlert` got a
    protected `ShouldShow`/`UpdateVisibility` hook) on Home + Gallery + catalog. Plan said "organism"; it is one
    job with 2-3 atoms, so molecule (atomic-design §1 "pick the smaller level").
  - Logging/crashes: `Microsoft.Extensions.Logging.Abstractions` in Core; optional `ILogger<T>` on TokenRefresher,
    AuthHeaderHandler, HomeFacade. `ICrashReporter` + `RecordingCrashReporter` (Core/Diagnostics), `LocalCrashReporter`
    (app) as default; `CrashLogger.Attach` routes global crashes to it; user id tagged on session change.
  - Tests 34 → 51. Docs: architecture.md §6 (refresh flow, connectivity, logging), atomic-design catalog.
- **Verified:** Windows + Android Debug builds 0 warnings; 51/51 tests; Release + warnings-as-errors builds earlier
  in the session; CI green on `main` for the Phase 3 commit.
- **Unverified:** OfflineBanner and offline Home **not checked on screen** (toggle airplane mode on the emulator);
  refresh flow against a real API (only unit tests, mock mode never returns 401); `LocalCrashReporter` output on a
  real crash; `ApiClient` itself still has no logging.

### 2026-11-28 — Phase 2: platform verification (Windows + Android)

- **What:** First real visual pass. Android: API 35 emulator, screenshots via adb, driven with `adb input` +
  `uiautomator dump`. Windows: `PrintWindow` capture + UI Automation (G7 solved). Every Gallery page, login,
  Home, Settings, bottom sheet, OTP, carousel, sign-out, in light and dark.
- **Fixed (Android):** status-bar icons invisible on light theme → `Services/SystemBars.cs` (G19); keyboard hid the
  login button → `AuthLayout` SafeAreaEdges + scoped Resize (G14); BottomSheet sat under the tab bar → it hides the
  Shell tab bar while open (`GetParentPage` added to `Foundation.cs`); ChipGroup clipped → padded wrappers, no
  FlexLayout margins (G15); OTP keypad had "-"/"." and no autofill → `OneTimeCodeEntry` (plain digits,
  `smsOTPCode`; iOS `OneTimeCode` + NumberPad — **iOS part unverified**).
- **Fixed (Windows):** pill button drawn as an ellipse (G16); duplicate title-bar back arrow (G17); picker header /
  extra chevron / calendar glyph (G18).
- **Fixed (both):** compact `AppHeader` bottom padding 4 → 12 (scrolled content touched the subtitle); Tokens page
  swatches wider + outlined Background swatch; Atoms chip row no longer a margin FlexLayout.
- **Tried and reverted:** Windows title text in dark (WinUI root `RequestedTheme`) — no effect; logged in Known issues.
- **Verified:** Windows + Android builds 0 warnings; 34/34 tests; each fix re-checked on screen after the change.
- **Unverified:** iOS simulator + Mac Catalyst (no Mac) — safe areas, OTP autofill, pickers, swipe-back; Android API
  < 35 (keyboard handling); SMS autofill end to end; Android pill radius after the clamp (logic only).

### 2026-11-22 — Docs sync + roadmap

- **What:** Added [plan.md](plan.md): phases 0-1 done, 2-8 planned (platform verification, GitHub + CI, app
  infrastructure services, remaining components, scaffolding scripts, quality, reference app). Linked it from
  CLAUDE.md, README and this file; replaced "Next candidates" with a pointer to the plan.
- **Fixed stale docs:** platforms.md (borderless controls list), goal.md (pointer to the missing-components list).
- No code changes this session.

### 2026-11-22 — UI kit expansion + customization contract (v0.2)

- **What:** Asked for "as many atoms as needed to build any app", reusable molecules/organisms, and customizable
  colors and sizes. Added 14 atoms (AppText, AppLink, IconTile, AppCheckBox, AppPicker, AppDatePicker, AppTimePicker,
  OtpInput, RatingStars, CountBadge, AppSpinner, AppProgressBar, ProgressRing, AppImage), 14 molecules (SelectField,
  DateField, TextAreaField, RadioGroup, ChipGroup, QuantityStepper, MediaCard, ActionTile, SwitchRow, SectionHeader,
  KeyValueRow, AvatarGroup, LabeledProgress, TabStrip) and 6 organisms (RegisterForm, ListSection, FilterBar,
  BottomSheet, ProfileHeader, OnboardingCarousel). Totals: 26 / 22 / 9.
- **Customization:** introduced `Components/Foundation.cs` (Tone, ControlSize, TileShape, SetColor, Pick, TryExecute);
  retrofitted every existing component (AppButton ButtonColor/TextColor/BorderColor/CornerRadius, IconButton
  Size/AccentColor/ContentColor, AppBadge Tone/IsSolid/Size, AppChip Size/AccentColor, AppAvatar Size/Shape/colors,
  AppEntry/AppTextArea Size/CornerRadius/FieldColor/BorderColor/AccentColor, Card Tone/CardColor/BorderColor/HasBorder/
  CornerRadius, InlineAlert Tone/Icon/AccentColor, StatCard/ListItem icon tones, SegmentedControl colors/Size,
  FormField/PasswordField pass-through). **Breaking:** `BadgeVariant`/`AlertVariant` → `Tone` (property `Tone`),
  `ButtonSize` → `ControlSize`.
- **Infra:** `Tokens.ThemeChanged` (ThemeService raises it) so drawn components (ProgressRing) redraw; borderless
  handlers extended to Picker/DatePicker/TimePicker on all platforms.
- **Gallery:** split into hub + 4 pages (D18).
- **Verified:** Windows + Android builds 0 warnings / 0 errors; 34 tests pass; Windows runtime drive of every
  Gallery page, bottom sheet, dark theme — no crash log.
- **Unverified:** visuals (G7); platform look of the borderless picker/date/time controls on Android/iOS/Mac; OTP
  autofill on iOS; CarouselView swipe on Windows.

### 2026-11-22 — Template created (v0.1)

- **What:** Built the template from scratch: solution (MAUI app + Core + tests), design tokens (palette → semantic
  light/dark → styles), ThemeService (runtime swap + persistence), Lucide font + generator script, motion tokens +
  animation extensions + behaviors, Lottie atom, 12 atoms / 8 molecules / 3 organisms / 2 layouts, Startup / Login /
  Home / Gallery / Settings features on mock repositories, API client with ProblemDetails mapping, bearer handler,
  secure token store, session lifecycle, crash logger, `new-app.ps1` rename script, full `docs/` set, CLAUDE.md.
- **Decisions:** D1–D14 above (user chose native XAML + MVVM, Lucide, MAUI + Lottie).
- **Gotchas found:** G1–G10 above.
- **Verified:** Windows + Android builds 0 warnings / 0 errors; 34 tests pass; Windows app driven through UI
  Automation end to end (validation → error → sign-in → Home data → Gallery → Settings) with no crash; `new-app.ps1`
  produced a renamed copy that builds and passes tests.
- **Unverified:** visual appearance (screenshots blank in this environment — G7); theme switching and Lottie playback
  observed only indirectly; iOS / Mac Catalyst builds; Android on an emulator.

### 2026-12-03 — Public-release basics (Phase 9)
- Owner chose **MIT**. Added LICENSE, CONTRIBUTING.md, CODE_OF_CONDUCT.md (links Contributor Covenant 2.1), issue templates and a PR template; README links them.
- Still open before going public: merge `feature/phase-7-quality` into main, tag v1.0.0 + CHANGELOG, move internal notes to docs/internal/, README screenshots, flip repo visibility (owner does it).
