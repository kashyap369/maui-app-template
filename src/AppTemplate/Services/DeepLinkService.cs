using AppTemplate.Core.Auth;
using AppTemplate.Core.Config;
using AppTemplate.Core.Links;
using Microsoft.Extensions.Logging;

namespace AppTemplate.Services;

/// <summary>
/// Receives URLs from the platform (Android intent, iOS OpenUrl / universal link, a tapped push notification),
/// matches them with <see cref="DeepLinkRouter"/>, and opens them as soon as the app can:
/// <code>
/// link arrives ─► Match ─► inbox ─► app ready?  ── no ──► wait (StartupViewModel calls MarkReady)
///                                    signed in?  ── no ──► wait (LoginViewModel calls OpenPendingAsync after sign-in)
///                                    └ yes ─► Shell.GoToAsync(route)
/// </code>
/// Add your links in <see cref="CreateRouter"/>. Parameters arrive UNTRUSTED: pages validate them like user input,
/// and a link never performs an action by itself (it opens a page; the user confirms there).
/// </summary>
public sealed class DeepLinkService(AppSettings settings, SessionStore session, ILogger<DeepLinkService> log)
{
    private readonly DeepLinkRouter _router = CreateRouter(settings);
    private readonly DeepLinkInbox _inbox = new();
    private bool _ready;

    /// <summary>The template's links. Pattern → absolute Shell route (null rejects the value).</summary>
    private static DeepLinkRouter CreateRouter(AppSettings settings) =>
        new DeepLinkRouter(settings.DeepLinkScheme, settings.WebLinkBase)
            .Map("home", _ => $"//{Routes.Main}/{Routes.Home}")
            .Map("settings", _ => $"//{Routes.Main}/{Routes.Settings}")
            // [scaffold] new-feature.ps1 adds .Map lines above this line.
            .Map("gallery", _ => $"//{Routes.Main}/{Routes.Gallery}")
            .Map("gallery/{section}", p => p["section"].ToLowerInvariant() switch
            {
                "tokens" => $"//{Routes.Main}/{Routes.Gallery}/{Routes.GalleryTokens}",
                "atoms" => $"//{Routes.Main}/{Routes.Gallery}/{Routes.GalleryAtoms}",
                "molecules" => $"//{Routes.Main}/{Routes.Gallery}/{Routes.GalleryMolecules}",
                "organisms" => $"//{Routes.Main}/{Routes.Gallery}/{Routes.GalleryOrganisms}",
                _ => null,
            })
            // Tutorials (docs/learn/tutorials) - remove with the Gallery.
            .Map("learn/{name}", p => p["name"].ToLowerInvariant() switch
            {
                "counter" => $"//{Routes.Main}/{Routes.Gallery}/{Routes.LearnCounter}",
                "todo" => $"//{Routes.Main}/{Routes.Gallery}/{Routes.LearnTodo}",
                "notifications" => $"//{Routes.Main}/{Routes.Gallery}/{Routes.LearnNotifications}",
                _ => null,
            });
            // Your feature, e.g. apptemplate://orders/42 (OrderDetailsPage registered in AppShell.xaml.cs):
            // .Map("orders/{id}", p => int.TryParse(p["id"], out var id) && id > 0
            //     ? $"//{Routes.Main}/{Routes.Home}/{Routes.OrderDetails}?id={id}" : null);

    /// <summary>Entry point for every platform hook. Safe to call from any thread, before the UI exists.</summary>
    public void Receive(string? url)
    {
        if (string.IsNullOrWhiteSpace(url) || !Uri.TryCreate(url, UriKind.Absolute, out var uri)) return;
        var link = _router.Match(uri);
        if (link is null)
        {
            log.LogWarning("Ignored unknown deep link {Scheme}://{Host}", uri.Scheme, uri.Host); // no path/query: may hold personal data
            return;
        }

        _inbox.Put(link);
        MainThread.BeginInvokeOnMainThread(async () => await OpenPendingAsync());
    }

    /// <summary>A new window (and Startup page) is being created: hold links until <see cref="MarkReadyAsync"/> runs again.</summary>
    public void WindowCreated() => _ready = false;

    /// <summary>Called once the main UI is reachable (after Startup decided where to go).</summary>
    public Task MarkReadyAsync()
    {
        _ready = true;
        return OpenPendingAsync();
    }

    /// <summary>Opens the waiting link if it can be opened now (call after sign-in).</summary>
    public async Task OpenPendingAsync()
    {
        // No Shell yet (Android: the intent arrives in OnCreate, before the window exists): keep the link waiting.
        if (Shell.Current is null) return;
        var link = _inbox.TakeIfOpenable(_ready, session.IsAuthenticated);
        if (link is null) return;
        try
        {
            // Dispatched like NavigationService.GoToRootAsync: never navigate while Shell is mid-navigation (G5).
            await Shell.Current.Dispatcher.DispatchAsync(() => Shell.Current.GoToAsync(link.Route, animate: false));
        }
        catch (Exception ex) when (ex is ArgumentException or InvalidOperationException)
        {
            log.LogWarning(ex, "Deep link route failed: {Route}", link.Route);
        }
    }

    /// <summary>Sign-out: a link waiting for one user must not open for the next.</summary>
    public void Reset() => _inbox.Clear();
}
