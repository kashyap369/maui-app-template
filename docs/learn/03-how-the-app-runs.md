# 03 — How the app runs on four platforms

A web app runs in a browser that is the same everywhere. A MAUI app is compiled **four times** into four real native
apps. This chapter explains what that means for you as a C# developer.

## 1. One project, four targets

`src/AppTemplate/AppTemplate.csproj` declares several target frameworks:

```xml
<TargetFrameworks>net10.0-android;net10.0-ios;net10.0-maccatalyst;net10.0-windows10.0.19041.0</TargetFrameworks>
```

Each `-f` builds a different app from the same code:

| Command | Produces | Runs on | Needs |
|---|---|---|---|
| `dotnet build -f net10.0-android` | `.apk` / `.aab` | Android phones, tablets, emulator | Android SDK (comes with the workload) |
| `dotnet build -f net10.0-ios` | `.app` / `.ipa` | iPhone, iPad, simulator | **a Mac with Xcode** (Apple rule) |
| `dotnet build -f net10.0-maccatalyst` | `.app` | macOS | a Mac |
| `dotnet build -f net10.0-windows10.0.19041.0` | `.exe` (or MSIX) | Windows 10/11 | Windows |

`AppTemplate.Core` targets plain `net10.0`: it is compiled once and shared by all four, which is why business logic
lives there (and why it is testable with `dotnet test`).

## 2. Platform folders and platform code

```
src/AppTemplate/Platforms/
  Android/       MainApplication.cs, MainActivity.cs, AndroidManifest.xml (permissions, deep links)
  iOS/           AppDelegate.cs, Program.cs, Info.plist (permission texts, URL schemes)
  MacCatalyst/   AppDelegate.cs, Program.cs, Info.plist, Entitlements.plist
  Windows/       App.xaml(.cs), Package.appxmanifest, app.manifest
```

Files in `Platforms/Android` are compiled **only** for Android, and so on. For a small difference inside shared code,
use conditional compilation:

```csharp
#if ANDROID
    // Android-only API
#elif IOS || MACCATALYST
    // Apple
#elif WINDOWS
    // WinUI
#endif
```

Prefer **interfaces** for anything bigger: Core declares `IConnectivityService`, the app implements it with MAUI's
cross-platform API. The template rarely needs `#if` at all — see `BasePage.cs` (Windows back button) and
`MauiProgram.ForwardDeepLinks` (link hooks) for the few cases.

## 3. From tap on the icon to the first screen

```
OS starts the app
  Android: MainApplication ─► MainActivity          iOS/Mac: Program.Main ─► AppDelegate          Windows: App.xaml.cs
        └────────────────────────────── all call ──────────────────────────────┘
MauiProgram.CreateMauiApp()          ← like Program.cs in ASP.NET Core
  ├─ CrashLogger.Register()          global crash hooks first
  ├─ builder.Services…               dependency injection: AddPlatform / AddCore / AddFeatures
  ├─ builder.Build()
  └─ ILocalizationService.Initialize()   language before any XAML exists
App (App.xaml.cs)                    applies the saved theme, reacts to sign-out
  └─ CreateWindow ─► AreaRouter.CreateStartShell()   the PUBLIC area's Shell (docs/roles-and-areas.md)
        └─ StartupPage ─► StartupViewModel: restore session?
              ├─ yes ─► AreaRouter.EnterAsync(): the user's area (by role) becomes the window's Shell
              └─ no  ─► //landing (public; sign in / register from there)
```

If you know ASP.NET Core: `MauiProgram` is `Program.cs`, `Areas/AppAreas.cs` is the route table (one Shell per area, like a layout per role), pages are endpoints, and
`MauiProgram.AddFeatures` is where "endpoints" (pages + ViewModels) are registered.

## 4. Native controls and handlers

When the app runs, each XAML element gets a **handler** that creates and updates the native control:

```
<ui:AppEntry>  ─► MAUI Entry ─► EntryHandler ─► Android: AppCompatEditText
                                             ─► iOS:     UITextField
                                             ─► Windows: TextBox
```

You rarely see handlers. When a platform draws something you don't want (an underline under Android text fields, a
header above Windows pickers), you customize the handler once, globally — `Components/Atoms/Inputs/BorderlessControls.cs`
does exactly that. This is MAUI's equivalent of "normalize.css".

## 5. App lifecycle: phones kill apps

On a phone, the OS freely **pauses** your app when the user switches away and may **kill** it later to free memory,
without warning. On desktop, closing the window ends it.

| Event | When | What to do |
|---|---|---|
| Created / Activated | app starts or returns to foreground | refresh stale data (facades check `IsStale`) |
| Deactivated / Stopped | user switches away, screen locks | save anything important *now* |
| Resumed | back from background | data may be old; network may have changed |
| (killed) | OS needs memory | nothing runs — in-memory state is gone |

Consequences built into the template: settings and tokens are persisted immediately (Preferences, SecureStorage);
the dashboard is cached on disk (`ICacheStore`); the session is restored on start (`StartupViewModel`). Window
lifecycle events (`Window.Stopped`, `Window.Resumed`) are available on `App`'s window when you need them.

## 6. Devices are not browsers

| Topic | What to know | Where handled |
|---|---|---|
| Screen sizes | phones, tablets, desktop windows of any size; units are device-independent | layouts, [design-system.md](../design-system.md) |
| Safe areas | notches, rounded corners, gesture bars | `ScreenLayout`, `AuthLayout` |
| Keyboard | covers the bottom of the screen on phones | `AuthLayout` (memory.md G14) |
| Back | Android has a system back button/gesture; iOS swipes from the edge; Windows has a title-bar arrow | Shell + `AppHeader` |
| Dark mode | the OS has a theme; users expect apps to follow it | `ThemeService` |
| Touch | no hover; fingers need ≥ 44×44 targets | component sizes |
| Network | changes all the time (Wi-Fi ↔ mobile ↔ none) | `IConnectivityService`, offline cache |
| Language / right-to-left | from the OS or the app's setting | `ILocalizationService` |

## 7. Calling your API from a device

`localhost` means "this device". From an emulator or phone, your PC's API is somewhere else:

| Where the app runs | Use for the API on your PC |
|---|---|
| Windows app | `http://localhost:5000` |
| Android emulator | `http://10.0.2.2:5000` (the emulator's alias for the host PC) |
| iOS simulator (on a Mac) | `http://localhost:5000` (shares the Mac's network) |
| Physical phone | your PC's LAN IP (`http://192.168.x.x:5000`) or a dev tunnel |

`Config/AppEnvironment.cs` already picks `10.0.2.2` on Android in Debug. Plain `http://` is blocked by default on
Android; the template allows it only for `10.0.2.2` and `localhost` (`Platforms/Android/Resources/xml/network_security_config.xml`).
iOS also blocks plain HTTP to real domains (App Transport Security). Production must be HTTPS.

## 8. Permissions and platform settings

Phones protect the camera, photos, location, microphone and notifications. Two parts are always needed:

1. **Declare** it: Android `AndroidManifest.xml` (`<uses-permission>`), iOS/Mac `Info.plist` (a usage text the user
   sees, e.g. `NSCameraUsageDescription`). App stores reject apps that declare permissions they don't explain.
2. **Ask at runtime**, right before use: `IPermissionService.RequestAsync(AppPermission.Camera)`. If the user blocked
   it, only the system Settings app can change it — `SettingsViewModel.ChangePhotoAsync` shows the full flow.

## 9. Where data is stored on the device

| API | Is | Like on the web |
|---|---|---|
| `Preferences` | small key/value, not secret | `localStorage` |
| `SecureStorage` | encrypted by the OS (Keychain, Keystore, DPAPI) | HttpOnly cookie |
| `FileSystem.AppDataDirectory` | private app folder, kept | IndexedDB / files |
| `FileSystem.CacheDirectory` | private, the OS may clear it | browser cache |

Uninstalling the app deletes all of it.

## 10. Debugging and logs

| Platform | Run & debug | Logs |
|---|---|---|
| Windows | `dotnet build -t:Run -f net10.0-windows…`, or F5 in Visual Studio | debugger Output window; `crash.log` in the app data folder |
| Android | start an emulator (Android Device Manager), then `-t:Run -f net10.0-android` | `adb logcat`; Visual Studio Output |
| iOS | on a Mac (or Windows with a paired Mac) | Xcode Console / VS Output |

Details, device setup and publishing: [platforms.md](../platforms.md).

## 11. Shipping

Each store has its own package and signing: Android `.aab` signed with your keystore (Google Play), iOS `.ipa`
signed with an Apple certificate and provisioning profile (App Store, needs an Apple Developer account), Windows
MSIX (Microsoft Store) or a signed installer, macOS `.pkg` (notarized). See [platforms.md → Publishing](../platforms.md).

## Try it

1. Build for Android and Windows and compare the output folders under `bin/Debug/`.
2. Put a breakpoint in `MauiProgram.CreateMauiApp` and in `StartupViewModel.OnAppearingAsync` and watch the order.
3. Open `Platforms/Android/AndroidManifest.xml` and `Platforms/iOS/Info.plist`: find the camera permission in both.

Next: [04 — Principles in this codebase](04-principles.md).
