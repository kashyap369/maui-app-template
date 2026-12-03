# Platforms

One project, four targets. This page covers running, debugging and the platform-specific setup the template already
did for you, plus what's needed to publish.

## Targets

| Platform | TFM | Build on | Min OS |
|---|---|---|---|
| Android | `net10.0-android` | Windows, macOS | Android 5.0 (API 21) |
| iOS | `net10.0-ios` | macOS (or Windows paired to a Mac) | iOS 15 |
| macOS | `net10.0-maccatalyst` | macOS | macOS via Mac Catalyst 15 |
| Windows | `net10.0-windows10.0.19041.0` | Windows | Windows 10 1809 |

On Windows the iOS/Mac targets are still in the project; they just can't be built without a Mac.

## Setup once

```powershell
dotnet workload install maui          # or: Visual Studio installer → ".NET Multi-platform App UI development"
dotnet workload list                  # android, ios, maccatalyst, maui-windows
```

- **Android**: Android SDK + an emulator (Visual Studio → Tools → Android → Device Manager), or a phone with USB
  debugging on.
- **iOS/Mac**: Xcode on a Mac (+ `sudo xcode-select -s /Applications/Xcode.app`), an Apple ID for device builds.

## Run

```powershell
# Windows
dotnet build src/AppTemplate/AppTemplate.csproj -t:Run -f net10.0-windows10.0.19041.0

# Android (starts on the running emulator / connected device)
dotnet build src/AppTemplate/AppTemplate.csproj -t:Run -f net10.0-android

# iOS simulator / Mac (on a Mac)
dotnet build src/AppTemplate/AppTemplate.csproj -t:Run -f net10.0-ios
dotnet build src/AppTemplate/AppTemplate.csproj -t:Run -f net10.0-maccatalyst
```

In Visual Studio / VS Code pick the target in the debug dropdown instead. Hot Reload (XAML and C#) works in Debug.

## Already configured by the template

| Platform | What | Where |
|---|---|---|
| All | App icon + splash from SVG, brand-colored | `Resources/AppIcon`, `Resources/Splash`, `.csproj` |
| All | Fonts (OpenSans + Lucide) | `Resources/Fonts`, `MauiProgram.cs` |
| All | Borderless inputs (native underline/border removed only inside the kit's framed inputs: AppEntry, AppTextArea, AppPicker, AppDatePicker, AppTimePicker, OtpInput) | `Components/Atoms/Inputs/BorderlessControls.cs` |
| Android | Plain HTTP allowed **only** to `10.0.2.2` / `localhost` (dev API) | `Platforms/Android/Resources/xml/network_security_config.xml` |
| Android | Brand colors for system UI | `Platforms/Android/Resources/values/colors.xml` |
| iOS / Mac | Plain HTTP allowed **only** to local network (`NSAllowsLocalNetworking`) | `Platforms/iOS/Info.plist`, `Platforms/MacCatalyst/Info.plist` |
| Windows | Crash capture for WinUI UI-thread exceptions | `Platforms/Windows/App.xaml.cs` |
| Windows | Unpackaged app (runs as a plain .exe) | `<WindowsPackageType>None</WindowsPackageType>` |

## Platform notes and gotchas

**Android**
- The emulator reaches your PC as `10.0.2.2` (already used by `AppEnvironment` in Debug).
- Permissions: add `<uses-permission>` to `Platforms/Android/AndroidManifest.xml` **and** request at runtime with
  `Permissions.RequestAsync<Permissions.Camera>()`.
- Back button: Shell handles it. To intercept, override `OnBackButtonPressed` in the page.

**iOS / Mac**
- Every privacy-sensitive API (camera, location, photos, contacts) needs a usage string in `Info.plist`
  (`NSCameraUsageDescription` …) or the app crashes when it asks.
- `PrivacyInfo.xcprivacy` (in `Platforms/iOS/Resources`) must declare required-reason APIs for App Store submission.
- SecureStorage uses the Keychain; on the simulator you may need a Keychain entitlement (`Entitlements.plist`).

**Windows**
- Unpackaged by default (simple to run). For the Microsoft Store, switch to MSIX (`WindowsPackageType` = `MSIX`).
- Toasts: `IToastService` shows in-app toasts (`ToastHost`) on ScreenLayout / AuthLayout pages, so they work in unpackaged Windows builds too; only pages without a layout fall back to CommunityToolkit toasts (Windows notifications, which some unpackaged setups do not show).
  `ToastService` swallows that and logs to Debug output.
- Window size/position: set in `App.CreateWindow` (`Width`, `Height`, `MinimumWidth`) if you want a desktop-sized window.

**Safe areas / notches** — pages respect the safe area by default. For edge-to-edge headers, look at
`SafeAreaEdges` on the page (MAUI 10).

## Writing platform-specific code

Prefer, in this order:

1. **Cross-platform API** (MAUI Essentials: `Launcher`, `Share`, `Geolocation`, `Connectivity`, `FilePicker`, …).
2. **XAML `OnPlatform` / `OnIdiom`** for small value differences.
3. **Handler mappers** for native look tweaks (pattern in `BorderlessControls.cs`).
4. **`#if ANDROID` / `IOS` / `MACCATALYST` / `WINDOWS`** blocks, or partial classes in `Platforms/<X>/` for bigger code.

Hide platform code behind an interface in `Services/` so ViewModels stay cross-platform.

## Publishing (short version)

| Platform | Command (Release) | Then |
|---|---|---|
| Android | `dotnet publish -f net10.0-android -c Release -p:AndroidPackageFormat=aab -p:AndroidKeyStore=true -p:AndroidSigningKeyStore=…` | Upload the `.aab` to Google Play Console |
| iOS | `dotnet publish -f net10.0-ios -c Release -p:ArchiveOnBuild=true -p:CodesignKey="Apple Distribution: …" -p:CodesignProvision="…"` | Upload with Transporter / Xcode |
| Mac | `dotnet publish -f net10.0-maccatalyst -c Release -p:CreatePackage=true` | Notarize, distribute or upload to the Mac App Store |
| Windows | `dotnet publish -f net10.0-windows10.0.19041.0 -c Release` | Zip the folder, or switch to MSIX for the Store / winget |

Before publishing: bump `ApplicationDisplayVersion` (user-visible, e.g. `1.2.0`) and `ApplicationVersion`
(integer build number, must increase every upload) in the `.csproj`, and run the release checklist in
[guide.md](guide.md#step-10--release-checklist).

Keep signing keys and store credentials **out of the repository** (CI secrets / local keychain).
