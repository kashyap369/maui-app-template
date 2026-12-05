namespace AppTemplate;

/// <summary>
/// Every Shell route as a constant. Which area each route belongs to, and who may open it, is decided in
/// <see cref="Areas.AppAreas"/> (docs/roles-and-areas.md). Route names must be unique across ALL areas.
/// </summary>
public static class Routes
{
    // Public area (no sign-in)
    public const string Startup = "startup";
    public const string Landing = "landing";
    public const string Login = "login";
    public const string Register = "register";
    public const string RequestQuote = "request-quote"; // pushed; needs sign-in (the guard sends you to login first)
    public const string Forbidden = "forbidden";        // pushed; shown when a role may not open a page

    // Member area (tabs) - "main" is the TabBar route, so links like //main/home work
    public const string Main = "main";
    public const string Home = "home";
    public const string Gallery = "gallery";
    public const string Settings = "settings";

    // Manager area (sidebar)
    public const string ManagerDashboard = "manager-dashboard";
    public const string ManagerTeam = "manager-team";
    public const string ManagerAddLead = "manager-add-lead";

    // Admin area (sidebar)
    public const string AdminDashboard = "admin-dashboard";
    public const string AdminUsers = "admin-users";
    public const string AdminAuditLog = "admin-audit-log"; // pushed; admins only

    // Accountant area (sidebar)
    public const string AccountantDashboard = "accountant-dashboard";
    public const string AccountantInvoices = "accountant-invoices";

    // Pushed pages - add yours here, e.g. public const string OrderDetails = "order-details";
    // [scaffold] new-feature.ps1 adds routes above this line.
    public const string GalleryTokens = "gallery-tokens";
    public const string GalleryAtoms = "gallery-atoms";
    public const string GalleryMolecules = "gallery-molecules";
    public const string GalleryOrganisms = "gallery-organisms";

    // Tutorials (docs/learn/tutorials) - remove with the Gallery
    public const string LearnCounter = "learn-counter";
    public const string LearnTodo = "learn-todo";
    public const string LearnNotifications = "learn-notifications";
}
