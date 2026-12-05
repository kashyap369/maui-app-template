using AppTemplate.Core.Features.Auth;

namespace AppTemplate.Core.Auth;

/// <summary>
/// The role names your API puts in <see cref="UserProfile.Roles"/>. Replace these demo values with your own.
/// Roles pick the user's AREA (which master layout and menu they get).
/// </summary>
public static class Roles
{
    public const string Admin = "admin";
    public const string Manager = "manager";
    public const string Accountant = "accountant";
}

/// <summary>
/// The permission names your API puts in <see cref="UserProfile.Permissions"/>. Replace these demo values.
/// Permissions gate single pages or buttons INSIDE an area (two managers can see different menus).
/// </summary>
public static class Permissions
{
    public const string LeadsCreate = "leads.create";
    public const string UsersManage = "users.manage";
    public const string InvoicesView = "invoices.view";
}

/// <summary>
/// Who may open something (a page, an area). Immutable; combine with <c>with</c>:
/// <code>
/// Access.Public                                   anyone, signed in or not
/// Access.SignedIn                                 any signed-in user
/// Access.ForRoles(Roles.Manager, Roles.Admin)     signed in AND has one of these roles
/// Access.ForRoles(Roles.Manager) with { Permission = Permissions.LeadsCreate }   ...AND has this permission
/// </code>
/// This is for the UI only (what to show, where to go). The API must still check every request itself (403).
/// </summary>
public sealed record Access
{
    public static readonly Access Public = new();
    public static readonly Access SignedIn = new() { RequiresSignIn = true };

    public bool RequiresSignIn { get; init; }

    /// <summary>The user needs at least ONE of these roles. Empty = any role (or none).</summary>
    public IReadOnlyList<string> AnyOfRoles { get; init; } = [];

    /// <summary>The user needs this permission. Null = no permission needed.</summary>
    public string? Permission { get; init; }

    public static Access ForRoles(params string[] roles) => new() { RequiresSignIn = true, AnyOfRoles = roles };

    public static Access ForPermission(string permission) => new() { RequiresSignIn = true, Permission = permission };

    /// <summary>True when <paramref name="user"/> (null = signed out) may open it.</summary>
    public bool Allows(UserProfile? user)
    {
        if (!RequiresSignIn && AnyOfRoles.Count == 0 && Permission is null) return true;
        if (user is null) return false;
        if (AnyOfRoles.Count > 0 && !AnyOfRoles.Any(user.IsInRole)) return false;
        return Permission is null || user.Can(Permission);
    }
}

/// <summary>An area's key and who may enter it (the app's AreaDefinition reduced to what Core needs).</summary>
public sealed record AreaAccess(string Key, Access Access);

/// <summary>Decides which area a user lands in. Pure, so it is unit-tested.</summary>
public static class AreaPicker
{
    /// <summary>
    /// The area to open for <paramref name="user"/>: the <paramref name="preferred"/> one (e.g. last used) when the user
    /// may still enter it, otherwise the FIRST area in <paramref name="areas"/> the user may enter (so order the areas
    /// from most to least specific). Null when the user may enter none.
    /// </summary>
    public static string? Pick(UserProfile? user, IEnumerable<AreaAccess> areas, string? preferred = null)
    {
        var allowed = Allowed(user, areas);
        if (preferred is not null && allowed.Any(a => a.Key == preferred)) return preferred;
        return allowed.FirstOrDefault()?.Key;
    }

    /// <summary>Every area the user may enter, in order (more than one → show an area switcher).</summary>
    public static IReadOnlyList<AreaAccess> Allowed(UserProfile? user, IEnumerable<AreaAccess> areas) =>
        areas.Where(a => a.Access.Allows(user)).ToList();
}
