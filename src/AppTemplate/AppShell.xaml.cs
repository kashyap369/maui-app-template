namespace AppTemplate;

public partial class AppShell : Shell
{
    public AppShell()
    {
        InitializeComponent();

        // Pushed (detail) pages: register each route once, then navigate with
        // navigation.GoToAsync(Routes.OrderDetails, new() { ["id"] = order.Id });
        // Routing.RegisterRoute(Routes.OrderDetails, typeof(Features.Orders.OrderDetailsPage));
        // [scaffold] new-feature.ps1 adds RegisterRoute lines above this line.

        // Component gallery sections (remove together with the Gallery tab before shipping).
        Routing.RegisterRoute(Routes.GalleryTokens, typeof(Features.Gallery.GalleryTokensPage));
        Routing.RegisterRoute(Routes.GalleryAtoms, typeof(Features.Gallery.GalleryAtomsPage));
        Routing.RegisterRoute(Routes.GalleryMolecules, typeof(Features.Gallery.GalleryMoleculesPage));
        Routing.RegisterRoute(Routes.GalleryOrganisms, typeof(Features.Gallery.GalleryOrganismsPage));

        // Tutorials (docs/learn/tutorials) - remove with the Gallery.
        Routing.RegisterRoute(Routes.LearnCounter, typeof(Features.Learn.CounterPage));
        Routing.RegisterRoute(Routes.LearnTodo, typeof(Features.Learn.TodoPage));
        Routing.RegisterRoute(Routes.LearnNotifications, typeof(Features.Learn.NotificationsPage));
    }

    /// <summary>
    /// Selects a tab of the main TabBar without navigating (no Startup page, no pending-navigation race, memory.md G5).
    /// Use on a Shell that is not on screen yet, e.g. after a language change.
    /// </summary>
    public void ShowTab(string tabRoute)
    {
        var main = Items.FirstOrDefault(i => i.Route == Routes.Main);
        var section = main?.Items.FirstOrDefault(s => s.Items.Any(c => c.Route == tabRoute));
        if (main is null || section is null) return;
        main.CurrentItem = section;
        CurrentItem = main;
    }
}
