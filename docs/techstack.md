# Tech stack

Every dependency, its pinned version, and why it was chosen. Versions are pinned on purpose: a template must
build the same way every time it is cloned. Upgrade deliberately (see "Upgrading" below) and log it in
[memory.md](memory.md).

## Platform

| | Version | Why |
|---|---|---|
| **.NET SDK** | 10.0.x (`global.json`: `10.0.100`, `rollForward: latestFeature`) | .NET 10 is the current LTS. `global.json` stops a newer SDK (e.g. .NET 11) from being picked silently. |
| **.NET MAUI** | `Microsoft.Maui.Controls` **10.0.130** | Native UI for Android, iOS, Mac Catalyst and Windows from one project. Pinned above the workload's default because CommunityToolkit.Maui 16 requires ≥ 10.0.90. |
| **C#** | 14 (default for net10.0) | Primary constructors, collection expressions, partial properties (used by the MVVM toolkit). |
| **Target frameworks** | `net10.0-android`, `net10.0-ios`, `net10.0-maccatalyst`, `net10.0-windows10.0.19041.0` | iOS/Mac targets build only on macOS (or Windows paired to a Mac). |
| **Minimum OS** | Android 5.0 (API 21), iOS 15, macOS (Catalyst) 15, Windows 10 1809 | MAUI 10 defaults. Raise them in the `.csproj` if you need newer APIs. |

## NuGet packages

| Package | Version | Project | Why |
|---|---|---|---|
| `CommunityToolkit.Mvvm` | 8.4.2 | Core | Source-generated MVVM: `[ObservableProperty]`, `[RelayCommand]`, `ObservableObject`. No reflection, AOT-friendly, no hand-written `INotifyPropertyChanged`. |
| `Microsoft.Data.Sqlite` | 10.0.15 | Core | Local cache (`SqliteCacheStore`). Microsoft-maintained ADO.NET provider with the native SQLite bundled for every platform; no reflection mapping, so trim/AOT-safe. Chosen over `sqlite-net-pcl` (memory.md D24). |
| `Microsoft.Extensions.Logging.Abstractions` | 10.0.15 | Core | `ILogger<T>` in Core services without depending on a logging provider; `NullLogger` in tests. |
| `CommunityToolkit.Maui` | 16.0.0 | App | Toasts/snackbars, behaviors, converters, popups, status bar color. The de-facto MAUI companion library. |
| `SkiaSharp.Extended.UI.Maui` | 3.0.0 | App | `SKLottieView` for Lottie animations (empty states, onboarding, success). |
| `Microsoft.Maui.Controls.Compatibility` | 10.0.130 | App | **Pinned only to override** the MAUI 9 version pulled in by SkiaSharp.Extended (its MAUI 9 files break the Windows build). Remove when SkiaSharp.Extended ships a MAUI 10 build. |
| `Microsoft.Extensions.Http` | 10.0.15 | App | `IHttpClientFactory` + `DelegatingHandler` pipeline (auth header middleware). |
| `Microsoft.Extensions.Logging.Debug` | 10.0.15 | App | Debug output logging in Debug builds. |
| `xunit` / `xunit.runner.visualstudio` / `Microsoft.NET.Test.Sdk` | 2.9.3 / 3.1.4 / 17.14.1 | Tests | Standard .NET test stack. |

Nothing else. Every extra package is a future upgrade problem; add one only when it saves real work, and record
the decision in [memory.md](memory.md).

## Assets

| Asset | Version | Why |
|---|---|---|
| **Lucide icons** (`Resources/Fonts/lucide.ttf`) | `lucide-static` **1.68.0** | 2,300+ consistent, MIT-licensed line icons; same set as the web reference project. Shipped as a **font**: crisp at any size, recolor like text, one file instead of thousands of images. `Icons.g.cs` is generated from the same version. |
| **Open Sans** (`OpenSans-Regular/Semibold.ttf`) | MAUI template default | Clean, readable, OFL-licensed. Registered under the aliases `FontRegular` / `FontSemibold` so swapping fonts touches one place. |
| **Lottie files** (`Resources/Raw/Lottie/`) | — | `empty.json`, `loading-dots.json`. Get more from lottiefiles.com. |

## Built-in .NET / MAUI features we rely on

| Feature | Where | Why |
|---|---|---|
| **XAML source generation** (`MauiXamlInflator=SourceGen`) | `.csproj` | XAML compiled to C# at build time: faster startup, XAML errors at build time. |
| **Compiled bindings** (`x:DataType`) | every page | Binding typos fail the build; no reflection at runtime. |
| **System.Text.Json source generation** (`AppJsonContext`) | Core/Api | Faster serialization, trim-safe on iOS/Android release builds. |
| **Regex source generation** (`[GeneratedRegex]`) | Core/Validation | No runtime regex compilation. |
| **Shell** | `Areas/AreaShell.cs` (one per area, built from `AppAreas`) | URI navigation, tabs, DI-created pages, query parameters, route guard (`OnNavigating`). |
| **Dependency injection** | `MauiProgram.cs` | Same `IServiceCollection` as ASP.NET Core. |
| **SecureStorage / Preferences** | Services | Keychain/Keystore/DPAPI for tokens; preferences for settings. |
| **`TimeProvider`** | Core facades | Testable time (cache expiry tests use a fake clock). |
| **Strongly typed resources** (MSBuild `StronglyTyped*` on `Strings.resx`) | Core `.csproj` | The `Strings` class is generated at build time — no Visual Studio designer file; satellite assemblies per language. |
| **MAUI Essentials** (`Connectivity`, `Permissions`, `MediaPicker`, `Share`, `Browser`, `Launcher`, `Email`, `PhoneDialer`) | `Services/*` | Cross-platform device APIs, wrapped behind Core interfaces so ViewModels stay testable. |
| **Lifecycle events** (`ConfigureLifecycleEvents`) | `MauiProgram.cs` | Android intents and iOS/Mac URL callbacks for deep links, without editing the platform classes. |
| **GitHub Actions** | `.github/workflows/ci.yml` | Builds Windows + Android with warnings as errors and runs the tests on every push. |

## Architecture choices (and what was rejected)

| Choice | Alternatives considered | Why this one |
|---|---|---|
| Native XAML + MVVM | Blazor Hybrid, C# Markup, MauiReactor | Native controls and performance; largest MAUI community and docs; designers can read XAML. |
| CommunityToolkit.Mvvm | Prism, ReactiveUI | Zero runtime cost, minimal concepts, Microsoft-supported. |
| Facades + repositories | Redux-style store, Mediator | Familiar to ASP.NET developers (application service + repository), easy to test, no framework. |
| Font icons | SVG/PNG per icon | One asset, any size, tintable, tiny. |
| Separate Core library | Everything in the app project | Business logic testable with plain `dotnet test`, no emulator. |
| Custom header (`AppHeader`) | Native navigation bar | Identical look on every platform; full control of typography and actions. |
| Key/JSON cache on SQLite behind a repository decorator | `sqlite-net-pcl` ORM, JSON files | Trim-safe, testable in Core, facades and UI unchanged. |
| Translations in Core `Strings.resx` + `{x:Static}` + Shell rebuild on language change | App-only resx, live-binding translate extension | Validation/facade messages are translated too; no per-string binding cost; compile-checked keys. |
| Device features and infrastructure behind Core interfaces (`IConnectivityService`, `ICrashReporter`, `IAnalytics`, `IMediaService`…) | Calling MAUI/vendor SDKs from ViewModels | Testable with fakes; swapping Sentry/Firebase is one registration. |
| Push notifications as an interface + documented flow (`IPushService`, `NoPushService`) | Shipping a provider pre-wired | Provider, Firebase project and certificates are per app. |

## Upgrading

1. Create a branch. Bump one thing at a time.
2. MAUI: change `Microsoft.Maui.Controls` (and the Compatibility pin) together; run `dotnet workload update`.
3. Toolkit: check its required MAUI version on nuget.org (`Dependencies` tab) first.
4. Lucide: `./scripts/update-icons.ps1 -Version x.y.z` — never swap the TTF by hand (codepoints change).
5. Build Windows + Android with 0 warnings, run tests, click through the Gallery in both themes.
6. Update this file and add a [memory.md](memory.md) entry.
