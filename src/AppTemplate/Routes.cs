namespace AppTemplate;

/// <summary>
/// Every Shell route as a constant. Root routes are declared in AppShell.xaml;
/// pushed (detail) routes are registered in AppShell.xaml.cs with Routing.RegisterRoute.
/// </summary>
public static class Routes
{
    // Roots (AppShell.xaml)
    public const string Startup = "startup";
    public const string Login = "login";
    public const string Main = "main";
    public const string Home = "home";
    public const string Gallery = "gallery";
    public const string Settings = "settings";

    // Pushed pages (AppShell.xaml.cs) - add yours here, e.g. public const string OrderDetails = "order-details";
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
