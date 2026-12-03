# AppTemplate — .NET MAUI starter with Atomic Design

[![CI](https://github.com/kashyap369/maui-app-template/actions/workflows/ci.yml/badge.svg)](https://github.com/kashyap369/maui-app-template/actions/workflows/ci.yml)
![Template version](https://img.shields.io/badge/template-v1.0.0-blue)

A production-ready **frontend-only** starting point for cross-platform apps (Android, iOS, macOS, Windows) built with
**.NET MAUI 10**, **MVVM**, and a **component library organised by Atomic Design**. Your backend is a separate API;
this template already knows how to talk to one (and fakes it until yours exists).

Do the repetitive work once, then for every new app: **clone → rename → rebrand → build features.**

> **New to app development?** If you know C# / .NET (for example ASP.NET Core APIs) but have never built a mobile or
> desktop app, start with **[docs/learn/00-start-here.md](docs/learn/00-start-here.md)**: XAML explained for web and
> backend developers, MVVM and data binding, how one project becomes four native apps, the principles behind the
> code (CDD, design tokens, SOLID, reuse), and three small runnable tutorials.

<p>
<img src="docs/images/learn/todo-items.png" width="180" alt="To-do tutorial" />
<img src="docs/images/learn/notifications.png" width="180" alt="Notifications tutorial" />
<img src="docs/images/learn/counter-3.png" width="180" alt="Counter tutorial" />
</p>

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
| **UI kit** | 26 atoms, 30 molecules, 14 organisms, 3 layouts, plus every built-in control styled. |
| **Customization** | Every component: `Tone`, `Size` (Sm/Md/Lg), `CornerRadius` and per-instance `…Color` overrides; tokens for global changes. |
| **Icons** | Lucide (2,300+ icons) as a font, with a typed `Icons.*` class. |
| **Motion** | Motion tokens, reusable animations (fade, pop, shake, pulse, press), XAML behaviors, Lottie. |
| **Architecture** | MVVM (CommunityToolkit.Mvvm), DI, Shell navigation, facades + repositories, typed API client. |
| **API ready** | `ApiResult<T>`, ProblemDetails → field errors, bearer token handler, secure token storage, mock mode. |
| **Sessions** | Refresh tokens (one refresh for many failed calls), sign-out clears every per-user cache. |
| **Offline** | Connectivity service, offline banner, SQLite cache behind the repository, reload when back online. |
| **Translations** | All user-facing text in `Strings.resx`; English + Hindi; language switch in Settings; right-to-left ready. |
| **Device features** | Permissions, camera/photo library, share sheet, links/email/phone — behind small interfaces. |
| **Deep links & push** | `apptemplate://…` links on Android/iOS (wait for sign-in); push notifications designed (`IPushService`), tap → deep link. |
| **Diagnostics** | `ILogger`, pluggable crash reporting and analytics (swap in Sentry/Firebase with one line). |
| **Quality** | Compiled bindings, XAML/JSON/regex source generation, 94 unit tests, CI on every push (0 warnings). |
| **Component gallery** | An in-app "Storybook" page showing every component in every state. |
| **Learning track** | XAML for web/backend developers, MVVM, how the app runs on four platforms, SOLID/CDD/tokens in this code, and three runnable tutorials with screenshots. |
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
docs/                     reference docs (map: docs/overview.md)
docs/learn/               learning track + tutorials for newcomers (start: docs/learn/00-start-here.md)
.github/workflows/        CI
scripts/new-app.ps1       rename the template into your app
scripts/new-feature.ps1   scaffold a feature (Core + page + tests + wiring) in one command
scripts/new-component.ps1 scaffold an atom / molecule / organism (+ Gallery section)
tools/snippets/           Visual Studio snippets (VS Code: .vscode/apptemplate.code-snippets)
scripts/update-icons.ps1  update the Lucide icon font + Icons class
src/AppTemplate.Core/     plain .NET: API client, session, validation, feature facades & repositories
src/AppTemplate/          the MAUI app: components, layouts, features (pages), styles, services
tests/                    unit tests for Core
```

## Documentation

**Learning track** (read in order): [Start here](docs/learn/00-start-here.md) ·
[01 XAML for web & backend developers](docs/learn/01-xaml-for-web-developers.md) ·
[02 MVVM & data binding](docs/learn/02-mvvm-and-binding.md) ·
[03 How the app runs on four platforms](docs/learn/03-how-the-app-runs.md) ·
[04 Principles: CDD, tokens, SOLID, reuse](docs/learn/04-principles.md) ·
[Tutorials](docs/learn/tutorials/README.md) · [Glossary](docs/learn/glossary.md)

**Reference**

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

## Contributing

See [CONTRIBUTING.md](CONTRIBUTING.md) and the [Code of Conduct](CODE_OF_CONDUCT.md).

## License

[MIT](LICENSE)
