namespace AppTemplate;

public partial class AppShell : Shell
{
    public AppShell()
    {
        InitializeComponent();

        // Pushed (detail) pages: register each route once, then navigate with
        // navigation.GoToAsync(Routes.OrderDetails, new() { ["id"] = order.Id });
        // Routing.RegisterRoute(Routes.OrderDetails, typeof(Features.Orders.OrderDetailsPage));

        // Component gallery sections (remove together with the Gallery tab before shipping).
        Routing.RegisterRoute(Routes.GalleryTokens, typeof(Features.Gallery.GalleryTokensPage));
        Routing.RegisterRoute(Routes.GalleryAtoms, typeof(Features.Gallery.GalleryAtomsPage));
        Routing.RegisterRoute(Routes.GalleryMolecules, typeof(Features.Gallery.GalleryMoleculesPage));
        Routing.RegisterRoute(Routes.GalleryOrganisms, typeof(Features.Gallery.GalleryOrganismsPage));
    }
}
