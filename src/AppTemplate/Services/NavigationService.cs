namespace AppTemplate.Services;

/// <summary>
/// Navigation behind an interface so ViewModels never touch Shell directly (and stay testable).
/// Routes are constants in <see cref="Routes"/>.
/// </summary>
public interface INavigationService
{
    /// <summary>Push a page onto the current stack, e.g. GoToAsync(Routes.Details, new() { ["id"] = 42 }).</summary>
    Task GoToAsync(string route, IDictionary<string, object>? parameters = null);

    /// <summary>Replace the whole stack (login -> main, sign out -> login). Uses an absolute "//route".</summary>
    Task GoToRootAsync(string route);

    Task GoBackAsync();
}

public sealed class NavigationService : INavigationService
{
    private static Shell Shell => Shell.Current ?? throw new InvalidOperationException("Shell is not ready yet.");

    public Task GoToAsync(string route, IDictionary<string, object>? parameters = null) =>
        parameters is null ? Shell.GoToAsync(route) : Shell.GoToAsync(route, parameters);

    // Queued on the dispatcher: navigating while Shell is still building the current page
    // (e.g. from the first page's OnAppearing) throws "Pending Navigations still processing".
    public Task GoToRootAsync(string route) =>
        Shell.Dispatcher.DispatchAsync(() => Shell.GoToAsync($"//{route}", animate: false));

    public Task GoBackAsync() => Shell.GoToAsync("..");
}
