using AppTemplate.Components.Atoms.Iconography;
using AppTemplate.Components.Organisms.Navigation;
using AppTemplate.Core.Auth;
using AppTemplate.Core.Features.Auth;
using AppTemplate.Core.Resources;
using AppTemplate.Layouts;

namespace AppTemplate.Areas;

/// <summary>
/// The Shell of ONE area, built from its <see cref="AreaDefinition"/>. It is the area's master layout:
/// <list type="bullet">
/// <item>Tabs: a TabBar with one tab per menu page.</item>
/// <item>Sidebar: every menu page gets a <see cref="SideNav"/> in its <see cref="ScreenLayout"/>
///       (docked on wide windows, a drawer on phones). Pages stay plain ScreenLayout pages.</item>
/// <item>Menu pages the user lacks the permission for are left out.</item>
/// <item>The route guard (<see cref="OnNavigating"/>) stops pushed pages the user may not open.</item>
/// </list>
/// Created by <see cref="AreaRouter"/>; never registered in DI or written in XAML.
/// </summary>
public sealed class AreaShell : Shell
{
    private readonly IServiceProvider _services;
    private readonly AreaRouter _router;
    private readonly UserProfile? _user;

    public AreaShell(AreaDefinition area, UserProfile? user, IReadOnlyList<AreaDefinition> otherAreas,
                     IServiceProvider services, AreaRouter router)
    {
        Area = area;
        _user = user;
        _services = services;
        _router = router;
        SetNavBarIsVisible(this, false); // pages draw their own header (ScreenLayout → AppHeader)
        FlyoutBehavior = FlyoutBehavior.Disabled;

        var menu = area.Pages.Where(p => area.AccessFor(p).Allows(user)).ToList();
        // Home = the area's home when this user may see it, else their first visible menu page.
        HomeRoute = menu.Any(p => p.Route == area.HomeRoute) ? area.HomeRoute : menu.FirstOrDefault()?.Route ?? area.HomeRoute;
        var sideItems = menu.Select(p => new SideNavItem(p.Route, p.Title, p.Icon)).ToList();
        var footerItems = otherAreas
            .Select(a => new SideNavItem(AreaRouter.SwitchKeyPrefix + a.Key, string.Format(Strings.Nav_SwitchTo, a.Title), Icons.ArrowLeftRight))
            .Append(new SideNavItem(AreaRouter.SignOutKey, Strings.Settings_SignOut, Icons.LogOut))
            .ToList();

        if (area.Navigation == AreaNavigation.Tabs)
        {
            var bar = new TabBar { Route = area.Key };
            foreach (var page in menu) bar.Items.Add(CreateContent(page, sidebar: null));
            Items.Add(bar);
        }
        else
        {
            var hasSidebar = area.Navigation == AreaNavigation.Sidebar;
            foreach (var page in menu)
                Items.Add(CreateContent(page, hasSidebar ? (sideItems, footerItems) : null));
        }
    }

    public AreaDefinition Area { get; }

    /// <summary>Where this user's copy of the area opens (see the constructor).</summary>
    public string HomeRoute { get; }

    /// <summary>
    /// Makes <paramref name="route"/> the current page WITHOUT navigating. Use on a Shell that is not on screen
    /// yet: the first page is never created, and there is no pending-navigation race (memory.md G5).
    /// </summary>
    public bool Show(string route)
    {
        foreach (var item in Items)
            foreach (var section in item.Items)
                foreach (var content in section.Items)
                {
                    if (content.Route != route) continue;
                    section.CurrentItem = content;
                    item.CurrentItem = section;
                    CurrentItem = item;
                    return true;
                }
        return false;
    }

    /// <summary>A menu page. Pages come from DI; sidebar pages also get their sidebar before they are shown.</summary>
    private ShellContent CreateContent(AreaPage page, (List<SideNavItem> Items, List<SideNavItem> Footer)? sidebar)
    {
        var content = new ShellContent
        {
            Route = page.Route,
            Title = page.Title,
            ContentTemplate = new DataTemplate(() =>
            {
                var view = (Page)_services.GetRequiredService(page.Page);
                if (sidebar is { } nav) AttachSidebar(view, page.Route, nav.Items, nav.Footer);
                return view;
            }),
        };
        if (Area.Navigation == AreaNavigation.Tabs)
            content.Icon = new FontImageSource { FontFamily = "Lucide", Glyph = page.Icon, Size = 22 };
        return content;
    }

    private void AttachSidebar(Page page, string route, List<SideNavItem> items, List<SideNavItem> footer)
    {
        if (page is not ContentPage { Content: ScreenLayout layout }) return; // menu pages use ScreenLayout
        layout.MenuDescription = Strings.Nav_OpenMenu;
        layout.Sidebar = new SideNav
        {
            Title = Area.Title,
            Subtitle = _user?.DisplayName,
            Items = items,
            FooterItems = footer,
            SelectedKey = route,
            ItemCommand = new Command<string>(key => _ = _router.OnSidebarItemAsync(key)),
        };
    }

    /// <summary>
    /// THE ROUTE GUARD. Runs before every navigation; a route the user may not open is cancelled and handed to the
    /// router (signed out → login, then back here; signed in → Forbidden page).
    /// </summary>
    protected override void OnNavigating(ShellNavigatingEventArgs args)
    {
        base.OnNavigating(args);
        if (args.Cancelled || !args.CanCancel) return;

        var route = AreaRouter.LastRoute(args.Target?.Location?.OriginalString);
        if (route is null || _router.IsAllowed(route)) return;

        args.Cancel();
        Dispatcher.Dispatch(() => _ = _router.DeniedAsync(route));
    }
}
