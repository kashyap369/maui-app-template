# Roles, areas and access

How to build an app where **different kinds of users get different parts of the app**: for example a public part
anyone can browse, and staff areas for Admin, Manager and Accountant, each with its own sidebar, header and pages.
This doc answers one question: **which page appears when, and why**.

> New to this? Read §1 and §2 first, then follow the tutorial
> [04 — A multi-role app](learn/tutorials/04-multi-role-app.md), which adds a new role area step by step.

---

## 1. The idea in one picture

If you know web apps: an **area** is a *master layout* (sidebar + header) plus the pages that render inside it.

```
                       ┌──────────────────── AppAreas.cs (THE MAP) ────────────────────┐
                       │ Public      no sign-in     landing · login · register         │
                       │ Admin       role admin     dashboard · users · settings       │
                       │ Manager     role manager   dashboard · team · add lead*       │
                       │ Accountant  role acct.     dashboard · invoices* · settings   │
                       │ Member      any signed-in  home · components · settings (tabs)│
                       └───────────────────────────────────────────────────────────────┘
                                              * needs a permission as well

  AreaRouter ─── decides WHICH area is on screen (one Shell per area, swapped as Window.Page)
  AreaShell  ─── builds one area's Shell from its definition: tabs, or a sidebar on every menu page
  guard      ─── AreaShell.OnNavigating: stops pages the user may not open (→ login, or → Forbidden)
```

| Web idea | In this template | File |
|---|---|---|
| Master layout / `_Layout` per role | One **area** = one Shell, built by `AreaShell` | `Areas/AreaShell.cs` |
| Route table + `[Authorize(Roles=…)]` | `AppAreas` — every area, its pages and their `Access` | `Areas/AppAreas.cs` |
| Login redirect with `returnUrl` | The guard remembers the route, `EnterAsync` opens it after sign-in | `Areas/AreaRouter.cs` |
| 403 page | `ForbiddenPage` (pushed by the guard, or by you on an API 403) | `Features/Shared/` |
| Claims / `User.IsInRole` | `UserProfile.Roles` / `Permissions`, `IsInRole`, `Can` | `Core/Features/Auth/AuthModels.cs` |
| Policy | `Access` (public, signed-in, roles, permission) | `Core/Auth/Access.cs` |

<p>
<img src="images/roles/public-landing.png" width="180" alt="Public landing page" />
<img src="images/roles/manager-drawer.png" width="180" alt="Manager area on a phone: sidebar as a drawer" />
<img src="images/roles/forbidden.png" width="180" alt="Forbidden page" />
<img src="images/roles/multi-role-menu.png" width="180" alt="Multi-role user: switch area rows" />
</p>
<img src="images/roles/manager-docked.png" width="560" alt="Manager area on a wide window: docked sidebar" />

**The UI hides what a user can't use. It is not security.** Your API must check the role or permission on every
request and answer 403. The app then shows the Forbidden page.

---

## 2. Which page appears when

There are two separate decisions, each made in **one** place:

1. **Which area (Shell) is on screen.** `AreaRouter` decides, from the session and the user's roles.
2. **Which page inside that area.** The area's menu decides; the guard blocks pages the user may not open.

| Situation | Area (Shell) | Page shown | Who decides |
|---|---|---|---|
| App starts, no saved session | Public | Startup → **Landing** | `StartupViewModel` |
| App starts, session restored | User's area | That area's **home** (first menu page) | `StartupViewModel` → `AreaRouter.EnterAsync` |
| Sign-in / register succeeds | User's area | Home, **or the page that asked for sign-in** | `LoginViewModel` → `EnterAsync` |
| Guest opens a page marked `Access.SignedIn` (e.g. "Request a quote") | Public | **Login**; after sign-in, that page | guard → `AreaRouter.DeniedAsync` |
| Signed-in user opens a page their role may not open | Stays | **Forbidden** (pushed, with Back) | guard → `DeniedAsync` |
| API answers 403 | Stays | Forbidden (`navigation.GoToAsync(Routes.Forbidden)`) | your ViewModel |
| User has two or more roles | **Last-used area** if still allowed, else the first allowed | Its home; the sidebar footer offers "Switch to …" | `AreaPicker` |
| Sign out | Public | **Landing** | `App` (`SessionStore.Ended`) |
| Session expired (refresh rejected) | Public | **Login** + "session expired" toast | `App` |
| Language changed | Same area, rebuilt | **Settings** | `App` → `AreaRouter.Reload` |

**How "the user's area" is picked** (`AreaPicker.Pick`, unit-tested in Core):

```
AppAreas.SignedIn = [Admin, Manager, Accountant, Member]     ← MOST SPECIFIC FIRST
1. the area used last time, if the user may still enter it   (saved in Preferences: "areas.last")
2. otherwise the FIRST area in that list the user may enter
```

So an admin lands in Admin, a manager in Manager, someone with no role in Member. A user with Manager and
Accountant roles lands in Manager the first time and in their last-used area after that.

---

## 3. The pieces

### 3.1 Roles and permissions — Core

```csharp
// Core/Auth/Access.cs — replace the demo values with your API's names
public static class Roles       { public const string Admin = "admin"; public const string Manager = "manager"; ... }
public static class Permissions { public const string LeadsCreate = "leads.create"; ... }

// Core/Features/Auth/AuthModels.cs — your API returns them (token claims or GET auth/me)
public sealed record UserProfile(string Id, string Email, string DisplayName, string? AvatarUrl = null,
    IReadOnlyList<string>? Roles = null, IReadOnlyList<string>? Permissions = null)
{
    public bool IsInRole(string role) => ...;      // case-insensitive
    public bool Can(string permission) => ...;
}
```

- A **role** decides the **area**: which master layout and menu the user gets.
- A **permission** decides single **pages or buttons** inside an area. Two managers can see different menus.

### 3.2 Access rules — Core

```csharp
Access.Public                                   // anyone, signed in or not
Access.SignedIn                                 // any signed-in user
Access.ForRoles(Roles.Manager, Roles.Admin)     // signed in AND one of these roles
Access.ForRoles(Roles.Manager) with { Permission = Permissions.LeadsCreate }   // ...AND this permission
access.Allows(user)                             // user = null means signed out
```

The rules are plain records with no MAUI types, so they are tested with `dotnet test`
(`tests/AppTemplate.Core.Tests/AccessTests.cs`).

### 3.3 The map — `Areas/AppAreas.cs`

Every area is one `AreaDefinition`:

```csharp
public static AreaDefinition Manager => new(
    ManagerKey,                     // "manager": remembered as the last-used area
    Strings.Area_Manager,           // sidebar title
    Icons.Briefcase,
    Access.ForRoles(Roles.Manager), // who may enter the area
    AreaNavigation.Sidebar,         // None | Tabs | Sidebar
    [                               // MENU pages, in menu order; the first one is the area's home
        new(Routes.ManagerDashboard, Strings.Nav_Dashboard, Icons.LayoutDashboard, typeof(ManagerDashboardPage)),
        new(Routes.ManagerTeam,      Strings.Nav_Team,      Icons.Users,           typeof(TeamPage)),
        new(Routes.ManagerAddLead,   Strings.Nav_AddLead,   Icons.UserPlus,        typeof(AddLeadPage),
            Permissions.LeadsCreate),                  // hidden (and blocked) without this permission
        new(Routes.Settings,         Strings.Tab_Settings,  Icons.Settings,        typeof(SettingsPage)),
    ])
{
    // PUSHED pages: not in the menu, opened with navigation.GoToAsync(route), each with its own rule
    Routes = [ new(Routes.OrderDetails, typeof(OrderDetailsPage), Access.ForRoles(Roles.Manager)) ],
    // HomeRouteOverride = Routes.ManagerTeam,   // optional: open somewhere other than the first menu page
};
```

| Kind of page | Where it is listed | How you open it | Header |
|---|---|---|---|
| **Menu page** (tab or sidebar row) | `Pages` | the menu, or `navigation.GoToRootAsync(route)` | Sidebar areas: menu button on phones, docked sidebar on wide screens |
| **Pushed page** (details, forms) | `Routes` | `navigation.GoToAsync(route, parameters)` | Back button (`ShowBack="True"`) |

Rules for the map:

- **Route names are unique across all areas.** Prefix them with the area (`manager-team`, `admin-users`).
  Only truly shared pages (Settings) appear in several areas. A test enforces this.
- **Order `SignedIn` from most to least specific.** That order decides where users land.
- Menu pages are **roots** of their area's Shell: another area's menu pages don't exist there at all.
  Pushed routes are global in MAUI, so **the guard** checks them.
- Titles come from `Strings` and are read each time (the definitions are properties, not fields), so a language
  change gets new texts.

### 3.4 The master layout — `AreaShell` + `ScreenLayout.Sidebar`

You never write a Shell in XAML. `AreaShell` builds it from the definition:

- **Tabs** → a TabBar (the Member area).
- **Sidebar** → one root per menu page. When a page is created, the Shell gives its `ScreenLayout` a `SideNav`
  (area title, user name, the menu rows the user may see, "Switch to …" rows, "Sign out"). `ScreenLayout` then:
  - **wide windows (≥ 840)**: docks the sidebar on the left;
  - **phones**: shows a **menu button** in the header that opens it as a drawer.
- **None** → plain roots (the Public area: pages move with buttons).

So **an area page is a normal `ScreenLayout` page**. It doesn't know it has a sidebar, and the same page (Settings)
works in a tabs area and in a sidebar area.

### 3.5 The guard — `AreaShell.OnNavigating`

Before every navigation it reads the target route, looks up its rules in `AppAreas`, and when
`IsAllowed(route)` is false it **cancels** and calls `AreaRouter.DeniedAsync(route)`:

```
signed out ─► remember the route ─► Login ─► (sign-in) ─► EnterAsync opens the user's area + that route
signed in  ─► push Forbidden
```

This is why the Landing page's "Request a quote" button is one line with no `if`:

```csharp
[RelayCommand]
private Task RequestQuoteAsync() => navigation.GoToAsync(Routes.RequestQuote); // marked Access.SignedIn in the map
```

### 3.6 Moving between areas — `IAreaNavigator`

ViewModels use `INavigationService` inside an area, and `IAreaNavigator` (implemented by `AreaRouter`) only to
change area:

| Call | Used by |
|---|---|
| `EnterAsync()` | Login, Register, Startup (after restore) |
| `ShowPublicAsync(route)` | `App` on sign-out / expiry |
| `SwitchAsync(areaKey)` | the sidebar's "Switch to …" rows |
| `GoHomeAsync()` | the Forbidden page's button |

Both are interfaces, so ViewModel tests use fakes (`FakeNavigation`, `FakeAreas` in `tests/AppTemplate.Tests`).

---

## 4. Recipes

**Add a role area.** Follow [tutorial 04](learn/tutorials/04-multi-role-app.md). In short: role constant →
pages (`ScreenLayout`) → DI → routes → `AreaDefinition` → add it to `SignedIn` → fake user → test.

**Add a page to an existing area.** Write the page (`scripts/new-feature.ps1` puts it in the Member area's pushed
routes; move the line to the area you want). For a **menu** page, add an `AreaPage` to that area's `Pages`. For a
**pushed** page, add an `AreaRoute` with its `Access` to `Routes`.

**Hide a page from some users of an area.** Give the `AreaPage` a permission: `new(..., Permissions.X)`.
The row disappears and the route is blocked. For a button, add `public bool CanX => session.CurrentUser?.Can(Permissions.X) == true;` to the ViewModel and bind
`IsVisible`.

**A public page with one action that needs sign-in.** List the action's page in `Public.Routes` with
`Access.SignedIn`, and navigate to it. The guard handles guests.

**Show Forbidden on an API 403.** `if (error.Kind == ApiErrorKind.Forbidden) await navigation.GoToAsync(Routes.Forbidden);`

**Don't show the Member area to staff.** Give it a narrower rule, e.g. `Access.ForRoles(Roles.Customer)`, or remove
it from `SignedIn`. A user who may enter no area gets the Landing page after sign-in, so make sure every user
has at least one area.

**Make another area the default for multi-role users.** Reorder `SignedIn`, or clear the remembered area
(`Preferences.Remove("areas.last")`).

**Deep links into an area.** `DeepLinkService` maps a link to an absolute route. That route only exists in its
area's Shell: `//main/home` works in the Member area, `//manager-team` in the Manager area. A link to another
area's menu page fails safely (it is logged and ignored), so map links to **pushed** routes when users of several
areas must open them.

---

## 5. Checklist for a new area

- [ ] Role (and permission) constants in `Core/Auth/Access.cs`, matching your API's names.
- [ ] Pages in `Features/<Area>/`, each a `ScreenLayout` page (menu pages: no `ShowBack`; pushed pages: `ShowBack="True"`).
- [ ] Pages and ViewModels registered in `MauiProgram.AddFeatures`.
- [ ] Route constants in `Routes.cs`, prefixed with the area name.
- [ ] `AreaDefinition` in `AppAreas`, added to `SignedIn` in the right order.
- [ ] Texts in `Strings.resx` **and** every translation (`Strings.hi.resx`); a test fails if one is missing.
- [ ] Fake user for the role in `FakeAuthRepository.UserFor` (demo mode).
- [ ] Tests: `AccessFor` rules in `AreaTests`, landing area in `AccessTests`.
- [ ] Checked on a phone (drawer) and a wide window (docked sidebar).
- [ ] The API enforces the same roles (403); the app is not the security boundary.

---

## 6. Files

```
src/AppTemplate.Core/Auth/Access.cs              Roles, Permissions, Access, AreaAccess, AreaPicker
src/AppTemplate.Core/Features/Auth/              UserProfile.Roles/Permissions, RegisterAsync, fake users per role
src/AppTemplate/Areas/AreaDefinition.cs          AreaDefinition, AreaPage, AreaRoute, AreaNavigation
src/AppTemplate/Areas/AppAreas.cs                THE MAP
src/AppTemplate/Areas/AreaShell.cs               builds a Shell from a definition; the route guard
src/AppTemplate/Areas/AreaRouter.cs              which Shell is on screen; IAreaNavigator
src/AppTemplate/Components/Organisms/Navigation/SideNav.cs   the sidebar organism (Gallery → Organisms)
src/AppTemplate/Layouts/ScreenLayout.cs          Sidebar: docked on wide windows, drawer on phones
src/AppTemplate/Features/Public|Auth|Shared|Manager|Admin|Accountant/   demo pages
```
