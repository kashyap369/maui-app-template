using AppTemplate.Core.Api;
using AppTemplate.Core.Common;
using AppTemplate.Core.Config;
using AppTemplate.Core.Network;
using AppTemplate.Core.Resources;
using CommunityToolkit.Mvvm.ComponentModel;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;

namespace AppTemplate.Core.Features.Home;

/// <summary>
/// Feature state for the home dashboard. Registered as a singleton, so the data survives tab switches
/// and is only re-fetched when stale (see <see cref="AppSettings.CacheDuration"/>) or on pull-to-refresh.
/// Offline: data already on screen stays (no call); a first load asks the repository, which serves its disk
/// cache when it has one (<see cref="CachedHomeRepository"/>); the load re-runs when the device comes back online.
/// </summary>
public sealed partial class HomeFacade : ObservableObject
{
    /// <summary>Shown on a first load while offline. Translated (Strings.Home_Offline).</summary>
    public static string OfflineMessage => Strings.Home_Offline;

    private readonly IHomeRepository _repository;
    private readonly AppSettings _settings;
    private readonly TimeProvider _clock;
    private readonly IConnectivityService _connectivity;
    private readonly ILogger _log;
    private DateTimeOffset _loadedAt = DateTimeOffset.MinValue;
    private CancellationTokenSource? _cts;

    public HomeFacade(IHomeRepository repository, AppSettings settings, TimeProvider clock,
        IConnectivityService connectivity, ILogger<HomeFacade>? logger = null)
    {
        _repository = repository;
        _settings = settings;
        _clock = clock;
        _connectivity = connectivity;
        _log = logger ?? NullLogger<HomeFacade>.Instance;

        // Singleton facade + singleton service: subscribing for the app's lifetime is safe (no page leak).
        _connectivity.Changed += OnConnectivityChanged;
    }

    [ObservableProperty]
    public partial ScreenState State { get; private set; } = ScreenState.Idle;

    [ObservableProperty]
    public partial DashboardSummary? Summary { get; private set; }

    [ObservableProperty]
    public partial string? ErrorMessage { get; private set; }

    public bool IsStale => _clock.GetUtcNow() - _loadedAt > _settings.CacheDuration;

    /// <param name="force">True for pull-to-refresh; false uses the cache when it is fresh.</param>
    public async Task LoadAsync(bool force = false)
    {
        if (!force && Summary is not null && !IsStale) return;

        // Offline with data on screen: keep it, don't call anything. Offline WITHOUT data: still ask the repository —
        // a caching repository (CachedHomeRepository) answers from disk without touching the network.
        if (!_connectivity.IsOnline && Summary is not null) return;

        // Cancel an in-flight load so a slow old response can never overwrite a newer one.
        _cts?.Cancel();
        _cts = new CancellationTokenSource();
        var ct = _cts.Token;

        // Keep showing old content while refreshing; only show skeletons on the first load.
        if (Summary is null) State = ScreenState.Loading;

        var result = await _repository.GetSummaryAsync(ct);
        if (ct.IsCancellationRequested) return;

        if (result.IsSuccess)
        {
            Summary = result.Data;
            _loadedAt = _clock.GetUtcNow();
            ErrorMessage = null;
            State = Summary!.Stats.Count == 0 && Summary.RecentActivity.Count == 0 ? ScreenState.Empty : ScreenState.Content;
        }
        else if (result.Error!.Kind != ApiErrorKind.Cancelled)
        {
            _log.LogWarning("Dashboard load failed: {Kind} {Status}", result.Error.Kind, result.Error.StatusCode);
            ErrorMessage = _connectivity.IsOnline ? result.Error.Message : OfflineMessage;
            State = Summary is null ? ScreenState.Error : ScreenState.Content; // stale data beats an error screen
        }
    }

    /// <summary>Forget cached data (call on sign-out so the next user never sees it).</summary>
    public void Reset()
    {
        _cts?.Cancel();
        Summary = null;
        ErrorMessage = null;
        _loadedAt = DateTimeOffset.MinValue;
        State = ScreenState.Idle;
    }

    private void OnConnectivityChanged(object? sender, bool isOnline)
    {
        // Back online: recover an offline error screen, or refresh stale data. Idle = never requested; leave it.
        if (isOnline && State != ScreenState.Idle && (State == ScreenState.Error || IsStale))
            _ = LoadAsync(force: true);
    }
}
