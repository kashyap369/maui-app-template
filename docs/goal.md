# Goal

## The problem

Every new app repeats the same first weeks: pick a folder structure, define colors and fonts, build a button that
looks right in dark mode, an input with an error state, a loading skeleton, an empty state, a login form, an HTTP
client that handles errors, token storage, theme switching, navigation… and each app does it slightly differently,
so nothing is reusable and quality depends on how rushed the project was.

## The goal

**Do the repetitive work once, properly, and start every new app from it.**

1. **Clone and go.** A new app should be: clone → `scripts/new-app.ps1` → change the palette → build features.
2. **Component-Driven.** Screens are assembled from a tested library of atoms, molecules and organisms. New UI is
   built as components first, pages second.
3. **Fully customisable.** Nothing is locked. Rebrand through tokens; replace or extend any component; add themes.
4. **Every platform.** Android, iOS, macOS and Windows from one codebase, with platform quirks handled once.
5. **Frontend only, API-ready.** Talks to a separate backend through a typed client with consistent error handling,
   and works offline-of-backend via fakes so UI work never waits for the API.
6. **Fast and accessible by default.** Compiled bindings, source generators, virtualized lists, 44pt touch targets,
   screen-reader labels — the defaults are the good choices.
7. **Readable by humans and AI.** The docs explain *why*, `CLAUDE.md` encodes the rules, and conventions are strict
   enough that an assistant (or a new teammate) produces code that fits.

## Non-goals

- **Not a backend.** No database, no server code. Pair it with your API repository.
- **Not a UI framework/NuGet package.** It is a starting point you own and change. Copy, don't depend.
- **Not every component imaginable.** It ships the components almost every app needs. Build the rest with the same
  rules when an app needs them (see [atomic-design.md](atomic-design.md) §7 and Phase 5 of [plan.md](plan.md)).
- **Not Blazor Hybrid.** UI is native XAML for native performance and feel.
- **Not a state-management framework.** Plain MVVM + facades covers most apps; see [state-management.md](state-management.md).

## Principles (in priority order)

1. **Consistency over cleverness.** One way to do each thing. If a second way appears, document it or remove it.
2. **Tokens over values.** No hex colors or magic numbers in components or pages.
3. **Dumb components, smart features.** UI components never know where data comes from.
4. **Small before big.** When unsure, make the smaller component; compose up later.
5. **Every screen has four states.** Loading, content, empty, error — `StateView` makes this the default.
6. **Measure before optimising, but start from fast defaults.** See [performance.md](performance.md).
7. **Leave it documented.** A change that affects how others build must update `docs/` in the same session.

## Definition of done (for any change)

- Builds with **0 warnings** for Windows and Android.
- `dotnet test` passes; new Core logic has tests.
- New/changed components appear in the Gallery in all states, in light and dark theme.
- Uses tokens only; touch targets ≥ 44pt; icons and inputs have screen-reader names.
- `docs/memory.md` has a session entry; other docs updated if a rule or pattern changed.
