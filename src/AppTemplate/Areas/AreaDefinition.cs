using AppTemplate.Core.Auth;

namespace AppTemplate.Areas;

/// <summary>How an area shows its menu pages.</summary>
public enum AreaNavigation
{
    /// <summary>No menu: pages are reached by buttons (the public area).</summary>
    None,

    /// <summary>A bottom tab bar (top tabs on Windows). Good for 2–5 pages everyone uses.</summary>
    Tabs,

    /// <summary>A sidebar: docked on wide windows, a drawer behind a menu button on phones. Good for staff areas.</summary>
    Sidebar,
}

/// <summary>
/// A MENU page of an area: a root of the area's Shell (a tab or a sidebar row).
/// <paramref name="Permission"/> hides the row, and blocks the route, for users without it.
/// </summary>
public sealed record AreaPage(string Route, string Title, string Icon, Type Page, string? Permission = null);

/// <summary>A PUSHED page (details, forms opened from a button): not in the menu, opened with GoToAsync.</summary>
public sealed record AreaRoute(string Route, Type Page, Access Access);

/// <summary>
/// One area = one master layout + its pages. Think of it as a web app's "layout + nested routes":
/// <list type="bullet">
/// <item><see cref="Access"/> — who may enter (e.g. <c>Access.ForRoles(Roles.Manager)</c>).</item>
/// <item><see cref="Navigation"/> — the master layout's menu: none, tabs or sidebar.</item>
/// <item><see cref="Pages"/> — the menu pages, in menu order. The first one is the area's home unless
///       <see cref="HomeRoute"/> says otherwise.</item>
/// <item><see cref="Routes"/> — pushed pages that belong to the area, with their own access rule.</item>
/// </list>
/// All areas are listed in <see cref="AppAreas"/>; <see cref="AreaShell"/> turns one into a Shell.
/// </summary>
public sealed record AreaDefinition(
    string Key, string Title, string Icon, Access Access, AreaNavigation Navigation, IReadOnlyList<AreaPage> Pages)
{
    public IReadOnlyList<AreaRoute> Routes { get; init; } = [];

    public string? HomeRouteOverride { get; init; }

    /// <summary>Where the area opens: <see cref="HomeRouteOverride"/>, else the first menu page.</summary>
    public string HomeRoute => HomeRouteOverride ?? Pages[0].Route;

    /// <summary>The access rule of one menu page: the area's rule plus the page's permission.</summary>
    public Access AccessFor(AreaPage page) =>
        page.Permission is null ? Access : Access with { RequiresSignIn = true, Permission = page.Permission };
}
