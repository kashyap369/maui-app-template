# Performance

The template starts from fast defaults. This page explains them so you keep them, and lists the rules that keep a
growing app fast. Order of importance: **startup → scrolling → perceived speed → network → memory → binary size.**

## 1. What is already on (don't turn it off)

| Default | Effect |
|---|---|
| XAML source generation (`MauiXamlInflator=SourceGen`) | XAML becomes C# at build time: no XML parsing at runtime, faster page creation. |
| Compiled bindings (`x:DataType` everywhere) | No reflection per binding; typos fail the build. |
| Components update children in `propertyChanged` (no internal bindings) | Zero binding overhead inside the UI kit. |
| JSON source generation (`AppJsonContext`) | Faster (de)serialization, no reflection, trim-safe. |
| `[GeneratedRegex]` | Regex compiled at build time. |
| One long-lived `HttpClient` | Connection reuse; no socket exhaustion. |
| Facade caching (`CacheDuration`) | Tabs don't refetch on every visit. |
| Lazy `StateView` empty/error views | Views that are never shown are never created. |
| Skeleton animation stops on unload | No hidden CPU/battery drain. |

## 2. Startup

1. **Do nothing heavy in constructors** — not in `App`, `MauiProgram`, pages or ViewModels. Load data in
   `OnAppearingAsync`, after the first frame.
2. **Keep `MauiProgram` registration-only.** Registering is cheap; *creating* is not. Don't resolve services there.
3. **Fewer, lighter first screens.** The startup page has two elements on purpose.
4. **Fonts**: only the weights you use (each TTF is loaded at startup).
5. Release builds on Android: keep the defaults (AOT/profiled AOT, trimming). Measure with `adb logcat -s ActivityTaskManager`
   ("Displayed … +XXXms").

## 3. Layout (the #1 cause of slow screens)

- **Flatten.** Every nested layout is a measure/arrange pass. Prefer one `Grid` with rows/columns over stacks inside
  stacks. A list row should be one `Grid`, not five nested layouts.
- **Avoid `Auto` sizing in repeated content** when you can give a fixed size (`HeightRequest` on avatars, icons, rows).
- **Don't toggle `IsVisible` on large subtrees repeatedly**; build once and show/hide, or create lazily.
- **Never animate size/margin/padding** (layout every frame). Animate `TranslationX/Y`, `Scale`, `Opacity`.
- `AppEntry` changes only border *color* on focus — never thickness — so focusing doesn't re-layout. Copy that idea.
- **No layout in `OnSizeAllocated` loops.** If you must react to size, debounce it.

## 4. Lists

- **`CollectionView` for anything long or unbounded** (it virtualizes: only visible rows exist).
- **Never put a `CollectionView` inside a `ScrollView`** (or `ScreenLayout` with `IsScrollable="True"`): virtualization
  is disabled and every row is created. Use `ScreenLayout IsScrollable="False"` and let the CollectionView scroll;
  put headers in `CollectionView.Header`.
- `BindableLayout` (stack + template) is fine for **short, bounded** lists (≤ ~20 items), like the Home dashboard.
- Give rows a consistent height; set `ItemSizingStrategy="MeasureFirstItem"` when all rows are the same size.
- Simple `DataTemplate`s: one `Grid`, compiled bindings (`x:DataType`), no converters doing work per scroll.
- Incremental loading: `RemainingItemsThreshold` + `RemainingItemsThresholdReachedCommand` to page from the API.

## 5. Images

- Size images to how they are displayed; ask the API for thumbnails, not 4000px originals.
- SVGs in `Resources/Images` are rasterized at build time per density — free at runtime. Prefer them for UI art.
- Icons are a font (`AppIcon`): no image decoding at all.
- Remote images: `UriImageSource` caches by default (`CachingEnabled`, `CacheValidity`) — keep it on.
- Don't use huge images as backgrounds in list rows.

## 6. Perceived performance (feels fast > is fast)

- **Skeletons, not spinners**, for content areas (`StateView` loading state). Shaped like the content, so nothing jumps.
- **Show cached/stale data immediately**, refresh in the background (`HomeFacade` keeps stale data on error).
- **Optimistic updates** for small actions (like, toggle, delete): update the UI first, roll back on failure.
- **Instant feedback** on every tap (press scale/opacity ≤ 100 ms — built into AppButton, IconButton, Card, ListItem).
- **Debounce search** (SearchField, 300 ms) and **cancel the previous request**.
- Keep animations short (`Motion.Fast`/`Normal`).

## 7. Async & network

- `async`/`await` all I/O. **Never `.Result` or `.Wait()`** on the UI thread — that freezes or deadlocks the app.
- `async void` only for event handlers, always with try/catch.
- Every request is cancellable; cancel on new input and when leaving a page if the result is no longer needed.
- Batch on the server: one endpoint that returns the dashboard beats six parallel calls on a mobile network.
- Use `HttpCompletionOption.ResponseHeadersRead` + streaming deserialization (already in `ApiClient`) for big payloads.
- Gzip/Brotli: enable response compression on the API; `HttpClient` decompresses automatically on all platforms.

## 8. Memory

- Unsubscribe events from singletons (see [state-management.md](state-management.md) §7).
- Dispose `CancellationTokenSource`s you replace if they are long-lived; stop timers.
- Don't keep pages alive in fields or static collections.
- Big collections: release them in `Reset()` when the user leaves the feature for good (or signs out).

## 9. Binary size & release

- Release builds use trimming on iOS/Android. Trim warnings mean reflection the linker can't see — fix them
  (source-generated JSON, compiled bindings and the MVVM toolkit generators already avoid the common ones).
- **Our code has 0 trim warnings**, and the trim analyzer runs on every build (`IsTrimmable` on Core,
  `EnableTrimAnalyzer` on the app; CI treats warnings as errors), so new reflection fails the build.
- **JSON is source-generated only.** `ApiClient.JsonOptions` uses `AppJsonContext` with no reflection fallback:
  a DTO missing its `[JsonSerializable]` line throws `NotSupportedException` in Debug too, not only in a trimmed
  Release. `new-feature.ps1` adds the line for you; add it by hand for any other request/response/cached type.
- Android normally hides trim warnings. To see them:
  `dotnet build src/AppTemplate/AppTemplate.csproj -f net10.0-android -c Release -p:SuppressTrimAnalysisWarnings=false -p:TrimmerSingleWarn=false`.
  The 21 that remain (2026-11-29) are inside MAUI (HybridWebView, Shell query attributes, hot reload, string-path
  bindings), CommunityToolkit.Maui (`Expander`), SkiaSharp and SQLitePCLRaw. They are not ours to fix; re-check when
  you update those packages.
- Remove unused fonts, Lottie files and images before shipping.
- Remove the Gallery tab for release.

## 10. Measure

| Tool | For |
|---|---|
| `dotnet-trace` + `dotnet-counters` | CPU hotspots, GC, allocations (Android/desktop) |
| Android Studio profiler / `adb logcat` | startup time, frame drops, memory on device |
| Xcode Instruments (Time Profiler, Allocations) | iOS/Mac |
| Visual Studio Diagnostic Tools / PerfView | Windows |
| `Stopwatch` logs around suspicious code | quick checks — remove afterwards |

Always measure **Release builds on a real mid-range device**. Debug builds and emulators are not representative.

## 11. Baseline (keep these from getting worse)

**How to measure (Android).** A normal Release build calls the real API, so the template has a measuring build:
Release speed + the mock API + `[perf]` lines. Never ship it.

```powershell
dotnet build src/AppTemplate/AppTemplate.csproj -f net10.0-android -c Release -p:PerfBaseline=true
adb install -r src/AppTemplate/bin/Release/net10.0-android/com.companyname.apptemplate-Signed.apk
adb shell cmd package resolve-activity --brief com.companyname.apptemplate                     # last line = <activity> (changes when the app is renamed)
adb shell am start -W -S -n <activity>                                                         # TotalTime = cold start to first frame
adb logcat -s DOTNET                                                                           # "[perf] Home ready in 309 ms"
adb shell am start -a android.intent.action.VIEW -d "apptemplate://gallery/atoms" com.companyname.apptemplate
```

`[perf] <Screen> ready in N ms` comes from `BasePage` (Debug and `PerfBaseline` builds only): page construction →
first `Loaded` = XAML inflate + handlers + first layout. Run each number 5×, drop the first run after an install
(it builds caches), report the median.

**Numbers** (2026-11-29, v0.3.x, Android 15 emulator `pixel_7_-_api_35` x86_64 on the dev PC — an emulator, so
use them to spot regressions, not as real-device speed; mid-range phone and iPhone not measured yet):

| Measure | Value |
|---|---|
| Cold start to first frame (`am start -W`, signed in) | **~1.13 s** (1.08–1.16; first run after install 2.1 s) |
| Startup page ready / Home ready after it | ~210 ms / ~320 ms |
| Gallery Atoms open (~350 elements, the heaviest page) | **~240 ms** warm (190–350), 0.78–1.0 s the first time in a process |
| Gallery Molecules open, first time | ~970 ms |
| Release APK (universal: arm64 + x64) | 44.6 MB; AAB 43.5 MB. Native libs ~17–18 MB per ABI, so a Play install (one ABI) is ≈ 27 MB |
| Trim warnings in our code | **0** (21 in MAUI / Toolkit / SkiaSharp / SQLitePCLRaw, see §9) |

If a change moves a number by more than ~20 %, find out why before merging.
