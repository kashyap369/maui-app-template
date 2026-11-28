# Start here

**Who this is for:** you know C# and .NET (maybe you build ASP.NET Core APIs), but you have never built a mobile or
desktop app. By the end of this track you will understand how this template turns C# and XAML into native apps for
**Android, iOS, Windows and macOS**, why it is organised the way it is, and how to build your own screens with it.

You do **not** need to know Kotlin, Swift, Objective-C, Android Studio or Xcode. Everything here is C#.

## The one-paragraph version

.NET MAUI lets one C# project produce four native apps. You describe screens in **XAML** (an XML language — think
"HTML for native apps"), put the screen's state and actions in a **ViewModel** (a C# class the XAML binds to), and
keep business logic in plain .NET classes that never know a UI exists. MAUI turns each XAML element into the real
native control of each platform — an Android `View`, an iOS `UIView`, a WinUI control — so the app looks and performs
like a native app, not a web page.

## Reading order

**Learning track** (read in order, ~1.5 hours):

| # | Read | You will understand |
|---|---|---|
| 1 | [01 — XAML for web & backend developers](01-xaml-for-web-developers.md) | XAML vs HTML/CSS, layouts, styles, resources, how a page file is built |
| 2 | [02 — MVVM and data binding](02-mvvm-and-binding.md) | How a property change reaches the screen; commands; ViewModels vs facades |
| 3 | [03 — How the app runs on four platforms](03-how-the-app-runs.md) | One project, four targets; startup; native controls; lifecycle; permissions; devices |
| 4 | [04 — Principles in this codebase](04-principles.md) | Component-Driven Development, design tokens, SOLID, reuse and shared logic — each shown in real files |
| 5 | [Tutorials: learn by building small apps](tutorials/README.md) | Three runnable mini-apps with screenshots: **Counter** (data flow), **To-do** (state management), **Notifications** (events across the app, push → deep link) |
| — | [Glossary](glossary.md) | Every term in one place |

**Then the reference docs** (read when you need them):

| Doc | When |
|---|---|
| [overview.md](../overview.md) | Map of the repository |
| [architecture.md](../architecture.md) | Layers, DI, navigation, errors, every app service |
| [atomic-design.md](../atomic-design.md) | Building components; the component catalog |
| [design-system.md](../design-system.md) | Tokens, themes, fonts, icons, motion, rebranding |
| [state-management.md](../state-management.md) | Where each kind of state lives |
| [guide.md](../guide.md) | **Step by step: build a real feature end to end** |
| [platforms.md](../platforms.md) | Running, debugging and publishing per platform |
| [performance.md](../performance.md) | Rules that keep the app fast |
| [rules.md](../rules.md) | The checklist every change must pass |

## Your first hour (hands-on)

1. **Run it.** Follow [platforms.md](../platforms.md) → "Setup once", then:
   ```powershell
   dotnet build src/AppTemplate/AppTemplate.csproj -t:Run -f net10.0-windows10.0.19041.0
   ```
   Sign in with any email (the API is faked). Open the **Components** tab: that is the whole UI kit, live.
2. **Read chapter 1**, then open [`src/AppTemplate/Features/Auth/LoginPage.xaml`](../../src/AppTemplate/Features/Auth/LoginPage.xaml)
   and find every idea from the chapter in it.
3. **Change a token.** In [`Resources/Styles/Tokens/Palette.xaml`](../../src/AppTemplate/Resources/Styles/Tokens/Palette.xaml)
   change `Brand500` / `Brand600` to another color, run again: every button, link and tab follows.
4. **Read chapter 2**, then follow one tap through the code: Sign in button → `LoginViewModel.LoginAsync` →
   `AuthFacade.LoginAsync` → `FakeAuthRepository.LoginAsync`.
5. **Read chapters 3 and 4**, then do the three [tutorials](tutorials/README.md) (Components tab → Learn by example).
6. Do [guide.md](../guide.md) Step 5 (build an Orders feature). That is the real job.

## How to read the code

- `src/AppTemplate.Core/` — plain .NET, no UI. Start here if you are a backend developer: it will feel familiar.
- `src/AppTemplate/` — the app: XAML pages, components, platform folders.
- `tests/` — unit tests for Core. Reading a test is often the fastest way to learn what a class does.
- Comments explain **why**. Files reference each other by name (`see memory.md G5`), so search for those names.
