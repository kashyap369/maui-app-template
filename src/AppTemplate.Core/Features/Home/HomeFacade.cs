using AppTemplate.Core.Api;
using AppTemplate.Core.Common;
using AppTemplate.Core.Config;
using CommunityToolkit.Mvvm.ComponentModel;

namespace AppTemplate.Core.Features.Home;

/// <summary>
/// Feature state for the home dashboard. Registered as a singleton, so the data survives tab switches
/// and is only re-fetched when stale (see <see cref="AppSettings.CacheDuration"/>) or on pull-to-refresh.
/// </summary>
public sealed partial class HomeFacade(IHomeRepository repository, AppSettings settings, TimeProvider clock) : ObservableObject
{
    private DateTimeOffset _loadedAt = DateTimeOffset.MinValue;
    private CancellationTokenSource? _cts;

    [ObservableProperty]
    public partial ScreenState State { get; private set; } = ScreenState.Idle;

    [ObservableProperty]
    public partial DashboardSummary? Summary { get; private set; }

    [ObservableProperty]
    public partial string? ErrorMessage { get; private set; }

    public bool IsStale => clock.GetUtcNow() - _loadedAt > settings.CacheDuration;

    /// <param name="force">True for pull-to-refresh; false uses the cache when it is fresh.</param>
    public async Task LoadAsync(bool force = false)
    {
        if (!force && Summary is not null && !IsStale) return;

        // Cancel an in-flight load so a slow old response can never overwrite a newer one.
        _cts?.Cancel();
        _cts = new CancellationTokenSource();
        var ct = _cts.Token;

        // Keep showing old content while refreshing; only show skeletons on the first load.
        if (Summary is null) State = ScreenState.Loading;

        var result = await repository.GetSummaryAsync(ct);
        if (ct.IsCancellationRequested) return;

        if (result.IsSuccess)
        {
            Summary = result.Data;
            _loadedAt = clock.GetUtcNow();
            ErrorMessage = null;
            State = Summary!.Stats.Count == 0 && Summary.RecentActivity.Count == 0 ? ScreenState.Empty : ScreenState.Content;
        }
        else if (result.Error!.Kind != ApiErrorKind.Cancelled)
        {
            ErrorMessage = result.Error.Message;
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
}
