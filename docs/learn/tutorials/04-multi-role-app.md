# Tutorial 04 — A multi-role app: add a "Support" area

**You will learn:** how an app gives each kind of user their own area (master layout + pages), how the app decides
which page appears when, and how to protect a page by role or permission.

**You will build:** a new **Support** area for support agents, with a sidebar holding *Tickets* and *Customers*, a
pushed *Ticket details* page that only agents may open, and a demo user `support@example.com`.

Before you start, read [roles-and-areas.md](../../roles-and-areas.md) §1–§2 (10 minutes). It has the map this
tutorial fills in.

| Step | File |
|---|---|
| 1. Role + permission | `src/AppTemplate.Core/Auth/Access.cs` |
| 2. Demo user | `src/AppTemplate.Core/Features/Auth/AuthRepository.cs` |
| 3. Routes | `src/AppTemplate/Routes.cs` |
| 4. Texts | `src/AppTemplate.Core/Resources/Strings.resx` + `Strings.hi.resx` |
| 5. Pages | `src/AppTemplate/Features/Support/*` |
| 6. Register pages | `src/AppTemplate/MauiProgram.cs` |
| 7. The area | `src/AppTemplate/Areas/AppAreas.cs` |
| 8. Tests | `tests/AppTemplate.Tests/AreaTests.cs` |
| 9. Run it | Windows + Android |

---

## 0. See what already exists (5 minutes)

Run the app. On the landing page, sign in with each demo account (any password except `wrong`):

| Email | Lands in | Try |
|---|---|---|
| *(none, browse)* | Public | "Request a quote": you are sent to **Login**, then **back** to the quote page |
| `manager@example.com` | Manager | "Try an admin-only page" → **No access** |
| `admin@example.com` | Admin | Dashboard → Audit log (a pushed admin-only page) |
| `accountant@example.com` | Accountant | Invoices (needs the `invoices.view` permission) |
| `owner@example.com` | Manager | No "Add lead" row (no permission); "Switch to Accountant" |
| anything else | Member | The original tabs |

Make the window wide, then narrow: the sidebar docks on the left, then turns into a **menu button**.

None of those pages has an `if (role == …)`. Everything comes from one table: `Areas/AppAreas.cs`. You are about
to add a row to it.

---

## 1. A role and a permission

The **role** decides which area someone gets. The **permission** decides single pages inside it.

```csharp
// src/AppTemplate.Core/Auth/Access.cs
public static class Roles
{
    ...
    public const string Support = "support";
}

public static class Permissions
{
    ...
    public const string TicketsView = "tickets.view";
}
```

Use the exact strings your API puts in the user's roles and permissions.

## 2. A demo user

Demo mode (`UseMockApi`) signs in through `FakeAuthRepository`. Teach it who `support@` is:

```csharp
// FakeAuthRepository.UserFor — add a case
"support" => Demo with { Id = "u_support", Email = email, DisplayName = "Sam Support",
    Roles = [Roles.Support], Permissions = [Permissions.TicketsView] },
```

With a real API, nothing changes in the app: the API returns `roles` and `permissions` in the user profile.

## 3. Routes

Route names are unique across **all** areas, so prefix them with the area:

```csharp
// src/AppTemplate/Routes.cs
// Support area (sidebar)
public const string SupportTickets = "support-tickets";
public const string SupportCustomers = "support-customers";
public const string SupportTicketDetails = "support-ticket-details"; // pushed
```

## 4. Texts

Every visible text lives in `Strings.resx`, and **every translation must have the same keys** (a test checks).
Add to `Strings.resx`:

```xml
<data name="Area_Support" xml:space="preserve"><value>Support</value></data>
<data name="Nav_Tickets" xml:space="preserve"><value>Tickets</value></data>
<data name="Nav_Customers" xml:space="preserve"><value>Customers</value></data>
```

…and the same keys to `Strings.hi.resx` (`सपोर्ट`, `टिकट`, `ग्राहक`).

## 5. Pages

An area page is a **normal `ScreenLayout` page**. It does not create the sidebar: `AreaShell` adds it. Create
`src/AppTemplate/Features/Support/`:

```xml
<!-- TicketsPage.xaml : a MENU page (no ShowBack) -->
<common:BasePage
    x:Class="AppTemplate.Features.Support.TicketsPage"
    xmlns="http://schemas.microsoft.com/dotnet/2021/maui"
    xmlns:x="http://schemas.microsoft.com/winfx/2009/xaml"
    xmlns:common="clr-namespace:AppTemplate.Common"
    xmlns:res="clr-namespace:AppTemplate.Core.Resources;assembly=AppTemplate.Core"
    xmlns:ui="http://schemas.apptemplate.app/ui"
    xmlns:vm="clr-namespace:AppTemplate.Features.Support"
    x:DataType="vm:TicketsViewModel">

    <ui:ScreenLayout Subtitle="{x:Static res:Strings.Area_Support}" Title="{x:Static res:Strings.Nav_Tickets}">
        <VerticalStackLayout Spacing="{StaticResource Space2}">
            <ui:ListItem Command="{Binding OpenCommand}" CommandParameter="T-311" Icon="{x:Static ui:Icons.MessageSquare}"
                         ShowChevron="True" Subtitle="Login fails on Android" Title="T-311" />
            <ui:ListItem Command="{Binding OpenCommand}" CommandParameter="T-309" Icon="{x:Static ui:Icons.MessageSquare}"
                         ShowChevron="True" Subtitle="Invoice shows wrong total" Title="T-309" />
        </VerticalStackLayout>
    </ui:ScreenLayout>
</common:BasePage>
```

```csharp
// TicketsViewModel.cs : opening a pushed page is one line; the guard checks who may open it
public sealed partial class TicketsViewModel(INavigationService navigation) : ViewModelBase
{
    [RelayCommand]
    private Task OpenAsync(string id) =>
        navigation.GoToAsync(Routes.SupportTicketDetails, new Dictionary<string, object> { ["id"] = id });
}
```

```csharp
// TicketsPage.xaml.cs
public partial class TicketsPage : BasePage
{
    public TicketsPage(TicketsViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }
}
```

Add `CustomersPage` the same way (a menu page; static content is fine for now) and `TicketDetailsPage`, a
**pushed** page: `<ui:ScreenLayout ShowBack="True" Title="{Binding Id}">`, with a ViewModel that implements
`IQueryAttributable` to read `id` ([guide.md §5.6](../../guide.md) shows the pattern).

> Real data comes from a facade and a repository in Core, like every feature. `scripts/new-feature.ps1 -Name
> Tickets -Item Ticket` generates all of that; then move its route line into the Support area (step 7).

## 6. Register the pages

Shell creates pages through dependency injection, so each page and ViewModel is registered once:

```csharp
// MauiProgram.AddFeatures
services.AddTransient<Features.Support.TicketsPage>().AddTransient<Features.Support.TicketsViewModel>();
services.AddTransient<Features.Support.CustomersPage>();
services.AddTransient<Features.Support.TicketDetailsPage>().AddTransient<Features.Support.TicketDetailsViewModel>();
```

## 7. The area: one entry in the map

This is the step that answers *"which page appears when"* for support agents:

```csharp
// src/AppTemplate/Areas/AppAreas.cs
public const string SupportKey = "support";

public static AreaDefinition Support => new(SupportKey, Strings.Area_Support, Icons.Headset,
    Access.ForRoles(Roles.Support),            // who may enter the area
    AreaNavigation.Sidebar,                    // master layout: sidebar (drawer on phones)
    [                                          // menu, in order; the first one is the area's home
        new(Routes.SupportTickets, Strings.Nav_Tickets, Icons.MessageSquare, typeof(Features.Support.TicketsPage),
            Permissions.TicketsView),          // hidden and blocked without the permission
        new(Routes.SupportCustomers, Strings.Nav_Customers, Icons.Users, typeof(Features.Support.CustomersPage)),
        new(Routes.Settings, Strings.Tab_Settings, Icons.Settings, typeof(Features.Settings.SettingsPage)),
    ])
{
    Routes =
    [
        new(Routes.SupportTicketDetails, typeof(Features.Support.TicketDetailsPage), Access.ForRoles(Roles.Support)),
    ],
};

// and put it in the list - MOST SPECIFIC FIRST, because users land in the first area they may enter:
public static IReadOnlyList<AreaDefinition> SignedIn => [Admin, Manager, Accountant, Support, Member];
```

Read it back as sentences:

- *Someone with the support role lands in Support, on Tickets.*
- *Tickets only shows for agents who have `tickets.view`.* Without it, the area opens on Customers, because the
  first menu page they may see becomes home.
- *Ticket details can be pushed from anywhere, but only agents get in. Everyone else sees "No access".*
- *A manager who is also an agent lands in Manager and sees "Switch to Support" in the sidebar.*

Nothing else in the app changes. The router, the guard, the sidebar and the switcher all read this table.

## 8. Tests

The map is plain data, so test it without a device:

```csharp
// tests/AppTemplate.Tests/AreaTests.cs
[Fact]
public void Only_support_agents_open_ticket_details()
{
    var agent = FakeAuthRepository.UserFor("support@example.com");
    Assert.True(CanOpen(Routes.SupportTicketDetails, agent));
    Assert.False(CanOpen(Routes.SupportTicketDetails, Manager));
    Assert.False(CanOpen(Routes.SupportTicketDetails, null));
}
```

The existing test `Every_route_belongs_to_one_area_except_shared_pages` now also guards your new routes.

```powershell
dotnet test tests/AppTemplate.Tests
```

## 9. Run it

Sign in as `support@example.com`:

1. You land on **Tickets**. The sidebar says *Support · Sam Support*.
2. Narrow the window (or use a phone): the sidebar becomes a menu button.
3. Open a ticket: a pushed page with a Back button.
4. Sign out, sign in as `manager@example.com`, and trigger `GoToAsync(Routes.SupportTicketDetails)` (for example
   from a button): **No access**.

---

## What you learned

| Question | Answer |
|---|---|
| Where is "who sees what" decided? | `AppAreas.cs`, one `AreaDefinition` per area |
| Which area does a user land in? | The last-used one if still allowed, else the first one in `SignedIn` they may enter |
| Where does the sidebar come from? | `AreaShell` gives each menu page's `ScreenLayout` a `SideNav` |
| How is a page protected? | Its `Access` in the map. The guard in `AreaShell.OnNavigating` sends guests to login, others to Forbidden |
| Is that security? | No, it's user experience. **The API must return 403 itself.** |

## Exercises

1. Make **Customers** the Support area's home with `HomeRouteOverride`.
2. Give `owner@example.com` the support role too. Where does Olivia land? What does the sidebar footer show?
3. Add a public "Contact support" page that guests can read, with a "Start a chat" button that needs sign-in.
   (Hint: two `AreaRoute`s in `AppAreas.Public.Routes`, one `Access.Public`, one `Access.SignedIn`.)
4. Hide a *button* (not a page) from agents without `tickets.view`: expose `CanViewTickets` from the ViewModel
   using `SessionStore.CurrentUser.Can(...)` and bind `IsVisible`.
