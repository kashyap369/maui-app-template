using AppTemplate.Core.Api;
using AppTemplate.Core.Caching;
using AppTemplate.Core.Network;

namespace AppTemplate.Core.Features.Home;

/// <summary>
/// Decorator that adds a persistent cache to any <see cref="IHomeRepository"/> (state-management.md §9):
/// <code>
/// online  → API ─ ok ──► write cache, return fresh data
///               └ fail ─► cached data if any (network/timeout/5xx), else the error
/// offline → cached data if any, else a Network error (no request is made)
/// </code>
/// The facade and UI don't change — that is the point of the repository boundary. Copy this class per feature
/// that needs offline reads (one key per read model). Auth errors are never masked by stale data.
/// </summary>
public sealed class CachedHomeRepository(
    IHomeRepository inner, ICacheStore cache, IConnectivityService connectivity, TimeProvider clock) : IHomeRepository
{
    public const string CacheKey = "home.summary";

    /// <summary>Older cached data is ignored (better an error than week-old numbers presented as current).</summary>
    public static readonly TimeSpan MaxAge = TimeSpan.FromDays(7);

    public async Task<ApiResult<DashboardSummary>> GetSummaryAsync(CancellationToken ct = default)
    {
        if (!connectivity.IsOnline)
            return await FromCacheAsync(new ApiError(ApiErrorKind.Network, "You're offline."), ct);

        var result = await inner.GetSummaryAsync(ct);
        if (result.IsSuccess)
        {
            await cache.SetAsync(CacheKey, result.Data!, ct);
            return result;
        }

        return result.Error!.Kind is ApiErrorKind.Network or ApiErrorKind.Timeout or ApiErrorKind.Server
            ? await FromCacheAsync(result.Error, ct)
            : result; // Unauthorized / Validation / Cancelled …: the caller must see the real error
    }

    private async Task<ApiResult<DashboardSummary>> FromCacheAsync(ApiError error, CancellationToken ct)
    {
        var cached = await cache.GetAsync<DashboardSummary>(CacheKey, ct);
        return cached is not null && clock.GetUtcNow() - cached.SavedAt <= MaxAge
            ? ApiResult<DashboardSummary>.Ok(cached.Value)
            : ApiResult<DashboardSummary>.Fail(error);
    }
}
