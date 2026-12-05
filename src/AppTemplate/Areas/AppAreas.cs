using AppTemplate.Components.Atoms.Iconography;
using AppTemplate.Core.Auth;
using Permissions = AppTemplate.Core.Auth.Permissions;
using AppTemplate.Core.Resources;

namespace AppTemplate.Areas;

/// <summary>
/// THE MAP OF THE APP: every area, its menu pages, its pushed pages and who may open each one.
/// "Which page appears when" is decided here and in <see cref="AreaRouter"/> (docs/roles-and-areas.md):
/// <code>
/// signed out ─► Public area  (startup → landing / login / register; request-quote needs sign-in)
/// signed in  ─► the FIRST area in <see cref="SignedIn"/> the user may enter (or the one they used last)
///               Admin → Manager → Accountant → Member   (most specific first)
/// </code>
/// Add a role area: write its pages, add an <see cref="AreaDefinition"/> below, add it to <see cref="SignedIn"/>.
/// Titles are read from Strings each time (a language change rebuilds the Shell), so these are properties.
/// </summary>
public static class AppAreas
{
    public const string PublicKey = "public";
    public const string MemberKey = Routes.Main; // the TabBar route, so links like //main/home keep working
    public const string AdminKey = "admin";
    public const string ManagerKey = "manager";
    public const string AccountantKey = "accountant";

    /// <summary>Signed out. Startup is first so a new window starts there; it decides where to go.</summary>
    public static AreaDefinition Public => new(PublicKey, string.Empty, Icons.House, Access.Public, AreaNavigation.None,
    [
        new(Routes.Startup, string.Empty, Icons.House, typeof(Features.Startup.StartupPage)),
        new(Routes.Landing, string.Empty, Icons.House, typeof(Features.Public.LandingPage)),
        new(Routes.Login, string.Empty, Icons.LogIn, typeof(Features.Auth.LoginPage)),
        new(Routes.Register, string.Empty, Icons.UserPlus, typeof(Features.Auth.RegisterPage)),
    ])
    {
        HomeRouteOverride = Routes.Landing,
        Routes =
        [
            new(Routes.RequestQuote, typeof(Features.Public.RequestQuotePage), Access.SignedIn), // public page, signed-in action
            new(Routes.Forbidden, typeof(Features.Shared.ForbiddenPage), Access.Public),
        ],
    };

    /// <summary>Any signed-in user (the template's original tabs).</summary>
    public static AreaDefinition Member => new(MemberKey, Strings.Area_Member, Icons.House, Access.SignedIn, AreaNavigation.Tabs,
    [
        new(Routes.Home, Strings.Tab_Home, Icons.House, typeof(Features.Home.HomePage)),
        // Component gallery: remove this tab (and its routes below) before shipping.
        new(Routes.Gallery, Strings.Tab_Components, Icons.LayoutGrid, typeof(Features.Gallery.GalleryPage)),
        new(Routes.Settings, Strings.Tab_Settings, Icons.Settings, typeof(Features.Settings.SettingsPage)),
    ])
    {
        Routes =
        [
            // Pushed pages: add yours like new(Routes.OrderDetails, typeof(Features.Orders.OrderDetailsPage), Access.SignedIn),
            // [scaffold] new-feature.ps1 adds routes above this line.
            new(Routes.GalleryTokens, typeof(Features.Gallery.GalleryTokensPage), Access.SignedIn),
            new(Routes.GalleryAtoms, typeof(Features.Gallery.GalleryAtomsPage), Access.SignedIn),
            new(Routes.GalleryMolecules, typeof(Features.Gallery.GalleryMoleculesPage), Access.SignedIn),
            new(Routes.GalleryOrganisms, typeof(Features.Gallery.GalleryOrganismsPage), Access.SignedIn),
            // Tutorials (docs/learn/tutorials) - remove with the Gallery.
            new(Routes.LearnCounter, typeof(Features.Learn.CounterPage), Access.SignedIn),
            new(Routes.LearnTodo, typeof(Features.Learn.TodoPage), Access.SignedIn),
            new(Routes.LearnNotifications, typeof(Features.Learn.NotificationsPage), Access.SignedIn),
        ],
    };

    public static AreaDefinition Admin => new(AdminKey, Strings.Area_Admin, Icons.ShieldCheck, Access.ForRoles(Roles.Admin), AreaNavigation.Sidebar,
    [
        new(Routes.AdminDashboard, Strings.Nav_Dashboard, Icons.LayoutDashboard, typeof(Features.Admin.AdminDashboardPage)),
        new(Routes.AdminUsers, Strings.Nav_Users, Icons.UserCog, typeof(Features.Admin.AdminUsersPage), Permissions.UsersManage),
        new(Routes.Settings, Strings.Tab_Settings, Icons.Settings, typeof(Features.Settings.SettingsPage)),
    ])
    {
        Routes = [new(Routes.AdminAuditLog, typeof(Features.Admin.AdminAuditLogPage), Access.ForRoles(Roles.Admin))],
    };

    public static AreaDefinition Manager => new(ManagerKey, Strings.Area_Manager, Icons.Briefcase, Access.ForRoles(Roles.Manager), AreaNavigation.Sidebar,
    [
        new(Routes.ManagerDashboard, Strings.Nav_Dashboard, Icons.LayoutDashboard, typeof(Features.Manager.ManagerDashboardPage)),
        new(Routes.ManagerTeam, Strings.Nav_Team, Icons.Users, typeof(Features.Manager.TeamPage)),
        new(Routes.ManagerAddLead, Strings.Nav_AddLead, Icons.UserPlus, typeof(Features.Manager.AddLeadPage), Permissions.LeadsCreate),
        new(Routes.Settings, Strings.Tab_Settings, Icons.Settings, typeof(Features.Settings.SettingsPage)),
    ]);

    public static AreaDefinition Accountant => new(AccountantKey, Strings.Area_Accountant, Icons.Calculator, Access.ForRoles(Roles.Accountant), AreaNavigation.Sidebar,
    [
        new(Routes.AccountantDashboard, Strings.Nav_Dashboard, Icons.LayoutDashboard, typeof(Features.Accountant.AccountantDashboardPage)),
        new(Routes.AccountantInvoices, Strings.Nav_Invoices, Icons.Receipt, typeof(Features.Accountant.InvoicesPage), Permissions.InvoicesView),
        new(Routes.Settings, Strings.Tab_Settings, Icons.Settings, typeof(Features.Settings.SettingsPage)),
    ]);

    /// <summary>Signed-in areas, MOST SPECIFIC FIRST: a user lands in the first one they may enter.</summary>
    public static IReadOnlyList<AreaDefinition> SignedIn => [Admin, Manager, Accountant, Member];

    public static IEnumerable<AreaDefinition> All => [Public, .. SignedIn];

    public static AreaDefinition Find(string key) => All.FirstOrDefault(a => a.Key == key) ?? Public;

    /// <summary>
    /// The access rule of a route, from any area (menu page or pushed page). Null = not in the map (not guarded).
    /// A route shared by several areas (Settings) is allowed when ANY of them allows it.
    /// </summary>
    public static IReadOnlyList<Access> AccessFor(string route) =>
    [
        .. All.SelectMany(a => a.Pages.Where(p => p.Route == route).Select(a.AccessFor)),
        .. All.SelectMany(a => a.Routes.Where(r => r.Route == route).Select(r => r.Access)),
    ];

    /// <summary>Registers every pushed route with Shell (global in MAUI). Called once at startup.</summary>
    public static void RegisterRoutes()
    {
        foreach (var route in All.SelectMany(a => a.Routes))
            Routing.RegisterRoute(route.Route, route.Page);
    }
}
