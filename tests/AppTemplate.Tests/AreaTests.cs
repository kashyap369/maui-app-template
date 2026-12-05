using AppTemplate.Areas;
using AppTemplate.Components.Organisms.Navigation;
using AppTemplate.Core.Auth;
using AppTemplate.Core.Features.Auth;

namespace AppTemplate.Tests;

/// <summary>The area map (AppAreas) and the sidebar organism (docs/roles-and-areas.md).</summary>
public class AreaTests
{
    private static readonly UserProfile Manager = FakeAuthRepository.UserFor("manager@example.com");
    private static readonly UserProfile Admin = FakeAuthRepository.UserFor("admin@example.com");
    private static readonly UserProfile Owner = FakeAuthRepository.UserFor("owner@example.com");

    private static bool CanOpen(string route, UserProfile? user) => AppAreas.AccessFor(route).Any(a => a.Allows(user));

    [Fact]
    public void Every_route_belongs_to_one_area_except_shared_pages()
    {
        var shared = new[] { Routes.Settings };
        var routes = AppAreas.All
            .SelectMany(a => a.Pages.Select(p => p.Route).Concat(a.Routes.Select(r => r.Route)).Distinct())
            .Where(r => !shared.Contains(r));
        Assert.Empty(routes.GroupBy(r => r).Where(g => g.Count() > 1).Select(g => g.Key));
    }

    [Fact]
    public void Guests_may_open_public_pages_but_not_signed_in_actions()
    {
        Assert.True(CanOpen(Routes.Landing, null));
        Assert.True(CanOpen(Routes.Forbidden, null));
        Assert.False(CanOpen(Routes.RequestQuote, null));
        Assert.True(CanOpen(Routes.RequestQuote, Manager));
    }

    [Fact]
    public void Role_and_permission_rules_reach_pushed_and_menu_pages()
    {
        Assert.False(CanOpen(Routes.AdminAuditLog, Manager));
        Assert.True(CanOpen(Routes.AdminAuditLog, Admin));
        Assert.True(CanOpen(Routes.ManagerAddLead, Manager));
        Assert.False(CanOpen(Routes.ManagerAddLead, Owner)); // manager role, no leads.create
        Assert.True(CanOpen(Routes.Settings, Owner));          // shared by every area
    }

    [Fact]
    public void Home_route_is_the_first_menu_page_unless_overridden()
    {
        Assert.Equal(Routes.ManagerDashboard, AppAreas.Manager.HomeRoute);
        Assert.Equal(Routes.Landing, AppAreas.Public.HomeRoute);
    }

    [Theory]
    [InlineData("//main/home", "home")]
    [InlineData("//main/home/order-details?id=4", "order-details")]
    [InlineData("admin-audit-log", "admin-audit-log")]
    [InlineData("", null)]
    public void LastRoute_reads_the_target_page(string location, string? expected) =>
        Assert.Equal(expected, AreaRouter.LastRoute(location));

    [Fact]
    public void SideNav_runs_its_command_with_the_key_and_raises_ItemSelected()
    {
        string? ran = null, raised = null;
        var nav = new SideNav
        {
            Items = [new("a", "A", Components.Atoms.Iconography.Icons.House), new("b", "B", Components.Atoms.Iconography.Icons.Users)],
            SelectedKey = "a",
            ItemCommand = new Command<string>(k => ran = k),
        };
        nav.ItemSelected += (_, k) => raised = k;

        var rows = nav.GetVisualTreeDescendants().OfType<Border>().ToList();
        Assert.Equal(2, rows.Count);
        Ui.Tap(rows[1]);

        Assert.Equal("b", ran);
        Assert.Equal("b", raised);
    }
}
