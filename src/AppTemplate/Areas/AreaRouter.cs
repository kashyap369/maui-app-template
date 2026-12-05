using AppTemplate.Core.Auth;
using AppTemplate.Core.Features.Auth;
using AppTemplate.Core.Localization;
using AppTemplate.Core.Resources;
using AppTemplate.Services;

namespace AppTemplate.Areas;

/// <summary>
/// What ViewModels need to move between areas. Behind an interface so ViewModels stay testable.
/// Inside an area, keep using <see cref="INavigationService"/> (GoToAsync / GoToRootAsync).
/// </summary>
public interface IAreaNavigator
{
    /// <summary>After sign-in / register / session restore: open the user's area (and the page that asked for sign-in).</summary>
    Task EnterAsync();

    /// <summary>Show the public area at <paramref name="route"/> (sign-out, session expired).</summary>
    Task ShowPublicAsync(string route);

    /// <summary>Open another area the user may enter (multi-role users).</summary>
    Task SwitchAsync(string areaKey);

    /// <summary>The current area's home page.</summary>
    Task GoHomeAsync();
}

/// <summary>
/// DECIDES WHICH SHELL (AREA) IS ON SCREEN. One instance; the only code that sets <c>Window.Page</c>.
/// <code>
/// app starts            → Public shell at Startup → session restored? EnterAsync : Landing
/// signed in / restored  → EnterAsync: the user's area (AreaPicker: last used if still allowed, else the first allowed)
///                         + the page they were sent to sign in for (_returnTo)
/// guard: not allowed    → signed out: remember the route, show Login · signed in: push Forbidden
/// sign-out / expired    → Public shell at Landing / Login
/// language changed      → the same area rebuilt (texts are read when pages are built), at Settings
/// </code>
/// The map it works from is <see cref="AppAreas"/>. Full story: docs/roles-and-areas.md.
/// </summary>
public sealed class AreaRouter(
    IServiceProvider services, SessionStore session, IPreferences preferences, ILocalizationService localization,
    IDialogService dialogs, AuthFacade auth) : IAreaNavigator
{
    public const string SwitchKeyPrefix = "area:";
    public const string SignOutKey = "sign-out";
    private const string LastAreaPreference = "areas.last";
    private static bool s_routesRegistered;
    private string? _returnTo;

    private static Window? Window => Application.Current?.Windows.FirstOrDefault();

    /// <summary>The area on screen (the public one before the first window exists).</summary>
    public AreaDefinition CurrentArea => (Window?.Page as AreaShell)?.Area ?? AppAreas.Public;

    /// <summary>The first Shell of a new window: the public area at Startup.</summary>
    public AreaShell CreateStartShell()
    {
        if (!s_routesRegistered)
        {
            AppAreas.RegisterRoutes();
            s_routesRegistered = true;
        }
        return Build(AppAreas.Public, Routes.Startup);
    }

    public Task EnterAsync()
    {
        var key = AreaPicker.Pick(session.CurrentUser, SignedInAccess(), preferences.Get(LastAreaPreference, string.Empty));
        if (key is null) return ShowPublicAsync(Routes.Landing);

        var area = AppAreas.Find(key);
        var target = _returnTo;
        _returnTo = null;
        var targetIsMenuPage = target is not null && area.Pages.Any(p => p.Route == target);
        return ShowAsync(area, targetIsMenuPage ? target! : area.HomeRoute, push: targetIsMenuPage ? null : target);
    }

    public Task ShowPublicAsync(string route)
    {
        if (route != Routes.Login) _returnTo = null;
        return ShowAsync(AppAreas.Public, route);
    }

    public Task SwitchAsync(string areaKey)
    {
        var area = AppAreas.Find(areaKey);
        return area.Access.RequiresSignIn && area.Access.Allows(session.CurrentUser)
            ? ShowAsync(area, area.HomeRoute)
            : Task.CompletedTask;
    }

    public Task GoHomeAsync() =>
        Window?.Page is AreaShell shell ? shell.GoToAsync("//" + shell.HomeRoute) : Task.CompletedTask;

    /// <summary>Rebuilds the current area (new texts after a language change) showing <paramref name="route"/>.</summary>
    public void Reload(string route)
    {
        if (Window is not { } window) return;
        var area = AppAreas.Find(CurrentArea.Key);
        window.Page = Build(area, area.Pages.Any(p => p.Route == route) ? route : area.HomeRoute);
    }

    /// <summary>True when the signed-in user (or a guest) may open <paramref name="route"/>. Routes not in the map are allowed.</summary>
    public bool IsAllowed(string route)
    {
        var rules = AppAreas.AccessFor(route);
        return rules.Count == 0 || rules.Any(r => r.Allows(session.CurrentUser));
    }

    /// <summary>Called by the guard in <see cref="AreaShell"/> after it cancelled a navigation to <paramref name="route"/>.</summary>
    public async Task DeniedAsync(string route)
    {
        if (!session.IsAuthenticated)
        {
            _returnTo = route; // EnterAsync opens it after sign-in
            if (CurrentArea.Key == AppAreas.PublicKey && Shell.Current is { } shell)
                await shell.GoToAsync("//" + Routes.Login);
            else
                await ShowAsync(AppAreas.Public, Routes.Login);
            return;
        }

        if (Shell.Current is { } current) await current.GoToAsync(Routes.Forbidden);
    }

    /// <summary>A sidebar row was tapped: a menu page, another area, or sign out.</summary>
    public async Task OnSidebarItemAsync(string key)
    {
        if (key == SignOutKey)
        {
            var confirmed = await dialogs.ConfirmAsync(
                Strings.Settings_SignOut, Strings.Settings_SignOutConfirm, Strings.Settings_SignOut, Strings.Common_Cancel, destructive: true);
            if (confirmed) await auth.SignOutAsync(); // SessionStore.Ended → App → ShowPublicAsync
            return;
        }

        if (key.StartsWith(SwitchKeyPrefix, StringComparison.Ordinal))
        {
            await SwitchAsync(key[SwitchKeyPrefix.Length..]);
            return;
        }

        if (Shell.Current is { } shell) await shell.GoToAsync("//" + key);
    }

    /// <summary>The last route segment of a Shell location ("//main/home/order-details?id=4" → "order-details").</summary>
    public static string? LastRoute(string? location) =>
        location?.Split('?')[0].Split('/', StringSplitOptions.RemoveEmptyEntries).LastOrDefault();

    private IEnumerable<AreaAccess> SignedInAccess() => AppAreas.SignedIn.Select(a => new AreaAccess(a.Key, a.Access));

    private AreaShell Build(AreaDefinition area, string route)
    {
        var others = area.Access.RequiresSignIn
            ? AreaPicker.Allowed(session.CurrentUser, SignedInAccess()).Where(a => a.Key != area.Key).Select(a => AppAreas.Find(a.Key)).ToList()
            : [];
        var shell = new AreaShell(area, session.CurrentUser, others, services, this)
        {
            // Right-to-left languages mirror the whole UI; children inherit FlowDirection.
            FlowDirection = localization.IsRightToLeft ? FlowDirection.RightToLeft : FlowDirection.LeftToRight,
        };
        // Set before it is shown: the area's first page is never created (G5). A route this user may not see → home.
        if (!shell.Show(route)) shell.Show(shell.HomeRoute);
        return shell;
    }

    /// <summary>Puts a new area Shell on screen and waits until it is loaded (so callers can navigate in it).</summary>
    private async Task ShowAsync(AreaDefinition area, string route, string? push = null)
    {
        if (Window is not { } window) return;
        if (area.Access.RequiresSignIn) preferences.Set(LastAreaPreference, area.Key);

        var shell = Build(area, route);
        var loaded = new TaskCompletionSource();
        shell.Loaded += (_, _) => loaded.TrySetResult();

        // Dispatched: the caller may be inside the old Shell's navigation or a page's OnAppearing.
        await window.Dispatcher.DispatchAsync(() => window.Page = shell);
        await Task.WhenAny(loaded.Task, Task.Delay(3000));

        if (push is not null && IsAllowed(push))
            await shell.Dispatcher.DispatchAsync(() => shell.GoToAsync(push));
    }
}
