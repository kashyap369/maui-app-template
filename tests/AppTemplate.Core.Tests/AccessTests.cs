using AppTemplate.Core.Auth;
using AppTemplate.Core.Features.Auth;

namespace AppTemplate.Core.Tests;

/// <summary>Who may open what, and which area a user lands in (docs/roles-and-areas.md).</summary>
public class AccessTests
{
    private static readonly UserProfile Member = new("u1", "alex@example.com", "Alex Morgan");
    private static readonly UserProfile Manager = FakeAuthRepository.UserFor("manager@example.com");
    private static readonly UserProfile Owner = FakeAuthRepository.UserFor("owner@example.com");

    private static readonly AreaAccess[] Areas =
    [
        new("admin", Access.ForRoles(Roles.Admin)),
        new("manager", Access.ForRoles(Roles.Manager)),
        new("accountant", Access.ForRoles(Roles.Accountant)),
        new("member", Access.SignedIn),
    ];

    [Fact]
    public void Public_allows_everyone_signed_in_or_not()
    {
        Assert.True(Access.Public.Allows(null));
        Assert.True(Access.Public.Allows(Member));
    }

    [Fact]
    public void SignedIn_needs_a_user()
    {
        Assert.False(Access.SignedIn.Allows(null));
        Assert.True(Access.SignedIn.Allows(Member));
    }

    [Fact]
    public void Role_rule_needs_one_of_the_roles_case_insensitive()
    {
        Assert.False(Access.ForRoles(Roles.Manager).Allows(Member));
        Assert.True(Access.ForRoles(Roles.Admin, Roles.Manager).Allows(Manager));
        Assert.True(Access.ForRoles("MANAGER").Allows(Manager));
        Assert.False(Access.ForRoles(Roles.Manager).Allows(null));
    }

    [Fact]
    public void Permission_is_checked_on_top_of_the_role()
    {
        var addLead = Access.ForRoles(Roles.Manager) with { Permission = Permissions.LeadsCreate };

        Assert.True(addLead.Allows(Manager));
        Assert.False(addLead.Allows(Owner)); // a manager too, but without leads.create
        Assert.False(Access.ForPermission(Permissions.LeadsCreate).Allows(Member));
    }

    [Fact]
    public void Picker_opens_the_first_area_the_user_may_enter()
    {
        Assert.Equal("manager", AreaPicker.Pick(Manager, Areas));
        Assert.Equal("member", AreaPicker.Pick(Member, Areas));
        Assert.Null(AreaPicker.Pick(null, Areas));
    }

    [Fact]
    public void Picker_keeps_the_preferred_area_only_while_it_is_still_allowed()
    {
        Assert.Equal("accountant", AreaPicker.Pick(Owner, Areas, preferred: "accountant"));
        Assert.Equal("manager", AreaPicker.Pick(Owner, Areas, preferred: "admin")); // role was taken away
    }

    [Fact]
    public void Multi_role_user_gets_every_area_in_order()
    {
        var keys = AreaPicker.Allowed(Owner, Areas).Select(a => a.Key);
        Assert.Equal(["manager", "accountant", "member"], keys);
    }

    [Fact]
    public async Task Fake_repository_restores_the_same_demo_user()
    {
        var tokens = new InMemoryTokenStore();
        var repo = new FakeAuthRepository(tokens);
        var login = await repo.LoginAsync(new LoginRequest("accountant@example.com", "secret"));
        await tokens.SaveAsync(login.Data!.AccessToken, login.Data.RefreshToken);

        var restored = await repo.GetProfileAsync();

        Assert.True(restored.Data!.IsInRole(Roles.Accountant));
        Assert.True(restored.Data.Can(Permissions.InvoicesView));
    }

    [Fact]
    public async Task Register_signs_in_as_a_member_without_roles()
    {
        var session = new SessionStore(new InMemoryTokenStore());
        var auth = new AuthFacade(new FakeAuthRepository(), session);

        var error = await auth.RegisterAsync(" Sam Lee ", "admin@example.com", "secret");

        Assert.Null(error);
        Assert.Equal("Sam Lee", session.CurrentUser!.DisplayName);
        Assert.Empty(session.CurrentUser.Roles ?? []); // even an "admin@" email: roles are granted, never self-chosen
    }
}
