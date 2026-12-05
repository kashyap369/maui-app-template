# Tutorials: learn by building small apps

Three tiny apps live **inside** the template (plus a fourth tutorial that extends the template's role areas), so you can run them, read them and change them. Each one teaches one
idea that every real app depends on.

| # | Tutorial | Teaches | Files |
|---|---|---|---|
| 1 | [Counter](01-counter-data-flow.md) | **Data flow**: tap → command → property → screen | `Features/Learn/Counter*` |
| 2 | [To-do list](02-todo-state.md) | **State management**: page state vs shared state vs saved state | `Features/Learn/Todo*`, `Core/Features/Learn/TodoFacade.cs` |
| 3 | [Notifications](03-notifications.md) | **Events across the app**: one source of truth, many listeners, push → deep link | `Features/Learn/Notifications*`, `Core/Features/Learn/NotificationCenter.cs` |
| 4 | [A multi-role app](04-multi-role-app.md) | **Roles and areas**: a sidebar area per role, public pages, sign-in-only actions, which page appears when | `Areas/*`, `Features/Manager|Admin|Accountant/*`, `Core/Auth/Access.cs` |

<p>
<img src="../../images/learn/counter-3.png" width="200" alt="Counter tutorial" />
<img src="../../images/learn/todo-items.png" width="200" alt="To-do tutorial" />
<img src="../../images/learn/notifications.png" width="200" alt="Notifications tutorial" />
</p>

## How to open them

- In the app: **Components** tab → **Learn by example**.
- Or by deep link (Android emulator), which also shows chapter 03's deep links at work:
  ```powershell
  adb shell am start -a android.intent.action.VIEW -d "apptemplate://learn/counter"
  ```
  (`learn/todo`, `learn/notifications` for the others.)

## Before you start

Read [01 — XAML](../01-xaml-for-web-developers.md) and [02 — MVVM](../02-mvvm-and-binding.md) first; the tutorials
assume those words. Each tutorial lists the files, walks through the code in order, and ends with exercises.
Do the exercises — changing code is how it sticks.

## Building your own

After the three tutorials, [guide.md Step 5](../../guide.md) builds a complete feature (list, details, API, tests)
with the same patterns. When you ship a real app, delete `Features/Learn`, `Core/Features/Learn`, the
`learn-*` routes in `Routes.cs` / `Areas/AppAreas.cs` / `MauiProgram.cs` / `DeepLinkService.cs`, and the "Learn by
example" section of `GalleryPage.xaml` — together with the Gallery itself.
