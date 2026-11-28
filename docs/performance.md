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
