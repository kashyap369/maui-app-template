# AppTemplate — .NET MAUI starter with Atomic Design

[![CI](https://github.com/kashyap369/maui-app-template/actions/workflows/ci.yml/badge.svg)](https://github.com/kashyap369/maui-app-template/actions/workflows/ci.yml)
![Template version](https://img.shields.io/badge/template-v0.3.0-blue)

A production-ready **frontend-only** starting point for cross-platform apps (Android, iOS, macOS, Windows) built with
**.NET MAUI 10**, **MVVM**, and a **component library organised by Atomic Design**. Your backend is a separate API;
this template already knows how to talk to one (and fakes it until yours exists).

Do the repetitive work once, then for every new app: **clone → rename → rebrand → build features.**

```
Atoms ──► Molecules ──► Organisms ──► Layouts ──► Pages
AppButton  FormField     LoginForm     ScreenLayout  LoginPage
AppEntry   SelectField   RegisterForm  AuthLayout    HomePage
IconTile   StatCard      StateView                   SettingsPage
OtpInput   MediaCard     BottomSheet
AppBadge   ListItem      ProfileHeader
...26      ...23         ...9
```

## What you get

| | |
|---|---|
| **Design tokens** | Palette → semantic tokens → styles. Rebrand by editing one file. |
| **Themes** | Light / Dark / System, switchable at runtime, persisted. |
| **UI kit** | 26 atoms, 23 molecules, 9 organisms, 2 layouts, plus every built-in control styled. |
| **Customization** | Every component: `Tone`, `Size` (Sm/Md/Lg), `CornerRadius` and per-instance `…Color` overrides; tokens for global changes. |
| **Icons** | Lucide (2,300+ icons) as a font, with a typed `Icons.*` class. |
| **Motion** | Motion tokens, reusable animations (fade, pop, shake, pulse, press), XAML behaviors, Lottie. |
| **Architecture** | MVVM (CommunityToolkit.Mvvm), DI, Shell navigation, facades + repositories, typed API client. |
| **API ready** | `ApiResult<T>`, ProblemDetails → field errors, bearer token handler, secure token storage, mock mode. |
| **Quality** | Compiled bindings, XAML source generation, JSON source generation, unit tests, crash log. |
| **Component gallery** | An in-app "Storybook" page showing every component in every state. |
| **Docs for humans and AI** | `docs/` explains every decision; `CLAUDE.md` makes AI assistants follow the rules. |

## Quick start

Requirements: .NET 10 SDK with the MAUI workload (`dotnet workload install maui`). See [docs/platforms.md](docs/platforms.md).

```powershell
# or click "Use this template" on GitHub, then clone your new repo
git clone https://github.com/kashyap369/maui-app-template.git MyApp
cd MyApp
./scripts/new-app.ps1 -Name MyApp -AppId com.mycompany.myapp -DisplayName "My App"
dotnet build src/MyApp/MyApp.csproj -t:Run -f net10.0-windows10.0.19041.0
```

Sign in with any email (mock mode). Use the password `wrong` to see the error state. Open the **Components** tab to browse the UI kit.

## Repository map

```
docs/                     everything you need to know (start with docs/overview.md)
scripts/new-app.ps1       rename the template into your app
scripts/update-icons.ps1  update the Lucide icon font + Icons class
src/AppTemplate.Core/     plain .NET: API client, session, validation, feature facades & repositories
src/AppTemplate/          the MAUI app: components, layouts, features (pages), styles, services
tests/                    unit tests for Core
```

## Documentation

| | |
|---|---|
| [Overview](docs/overview.md) | What is in the box and where it lives |
| [Goal](docs/goal.md) | Why this exists, goals and non-goals |
| [Tech stack](docs/techstack.md) | Every package and why |
| [Architecture](docs/architecture.md) | Layers, data flow, DI, navigation, errors |
| [Atomic design](docs/atomic-design.md) | How to build and choose components + full catalog |
| [Design system](docs/design-system.md) | Tokens, themes, fonts, icons, motion, rebranding |
| [State management](docs/state-management.md) | Where each kind of state lives |
| [Performance](docs/performance.md) | Principles that keep apps fast |
| [Guide](docs/guide.md) | Build a real feature end to end, step by step |
| [Platforms](docs/platforms.md) | Run, debug and publish on each platform |
| [Rules](docs/rules.md) | The conventions every change follows |
| [Plan](docs/plan.md) | Roadmap: what is done and what comes next |
| [Memory](docs/memory.md) | Decisions, gotchas and the session log |
