using AppTemplate.Core.Api;
using AppTemplate.Core.Caching;
using AppTemplate.Core.Features.Home;
using AppTemplate.Core.Network;
using Microsoft.Data.Sqlite;

namespace AppTemplate.Core.Tests;

public sealed class SqliteCacheStoreTests : IDisposable
{
    private readonly string _path = Path.Combine(Path.GetTempPath(), $"apptemplate-cache-{Guid.NewGuid():N}.db");
    private readonly ManualClock _clock = new();
    private readonly SqliteCacheStore _store;

    public SqliteCacheStoreTests() => _store = new SqliteCacheStore(_path, _clock);

    public void Dispose()
    {
        _store.Dispose();
        foreach (var f in new[] { _path, _path + "-wal", _path + "-shm" })
            if (File.Exists(f)) File.Delete(f);
    }

    [Fact]
    public async Task Round_trips_a_DTO_with_its_save_time()
    {
        await _store.SetAsync("home.summary", Summary("Orders"));

        var entry = await _store.GetAsync<DashboardSummary>("home.summary");

        Assert.NotNull(entry);
        Assert.Equal("Orders", entry.Value.Stats[0].Title);
        Assert.Equal(_clock.GetUtcNow(), entry.SavedAt);
    }

    [Fact]
    public async Task Survives_a_new_store_instance_like_an_app_restart()
    {
        await _store.SetAsync("k", Summary("Persisted"));

        using var reopened = new SqliteCacheStore(_path, _clock);
        var entry = await reopened.GetAsync<DashboardSummary>("k");

        Assert.Equal("Persisted", entry!.Value.Stats[0].Title);
    }

    [Fact]
    public async Task Set_overwrites_and_Remove_and_Clear_delete()
    {
        await _store.SetAsync("a", Summary("v1"));
        await _store.SetAsync("a", Summary("v2"));
        await _store.SetAsync("b", Summary("b"));
        Assert.Equal("v2", (await _store.GetAsync<DashboardSummary>("a"))!.Value.Stats[0].Title);

        await _store.RemoveAsync("a");
        Assert.Null(await _store.GetAsync<DashboardSummary>("a"));

        await _store.ClearAsync();
        Assert.Null(await _store.GetAsync<DashboardSummary>("b"));
    }

    [Fact]
    public async Task Unreadable_entry_is_a_miss_and_gets_deleted()
    {
        await _store.SetAsync("x", Summary("ok"));
        await using (var db = new SqliteConnection($"Data Source={_path}"))
        {
            await db.OpenAsync();
            var cmd = db.CreateCommand();
            cmd.CommandText = "UPDATE cache SET json = '{not json' WHERE key = 'x'";
            await cmd.ExecuteNonQueryAsync();
        }

        Assert.Null(await _store.GetAsync<DashboardSummary>("x"));
        Assert.Null(await _store.GetAsync<DashboardSummary>("x")); // still a miss, no exception
    }

    [Fact]
    public async Task A_broken_database_path_never_throws()
    {
        using var broken = new SqliteCacheStore(Path.Combine(_path + ".missing-dir", "nested", "cache.db"));

        await broken.SetAsync("k", Summary("x"));

        Assert.Null(await broken.GetAsync<DashboardSummary>("k"));
    }

    internal static DashboardSummary Summary(string title) => new([new StatItem("orders", title, "1")], []);
}

public class CachedHomeRepositoryTests
{
    private readonly ManualClock _clock = new();
    private readonly InMemoryCacheStore _cache;
    private readonly FakeConnectivityService _net = new();

    public CachedHomeRepositoryTests() => _cache = new InMemoryCacheStore(_clock);

    [Fact]
    public async Task Success_is_returned_and_cached()
    {
        var repo = Create(Ok("fresh"));

        var result = await repo.GetSummaryAsync();

        Assert.Equal("fresh", result.Data!.Stats[0].Title);
        Assert.NotNull(await _cache.GetAsync<DashboardSummary>(CachedHomeRepository.CacheKey));
    }

    [Theory]
    [InlineData(ApiErrorKind.Network)]
    [InlineData(ApiErrorKind.Timeout)]
    [InlineData(ApiErrorKind.Server)]
    public async Task Transient_failures_fall_back_to_the_cache(ApiErrorKind kind)
    {
        await _cache.SetAsync(CachedHomeRepository.CacheKey, SqliteCacheStoreTests.Summary("cached"));
        var repo = Create(ApiResult<DashboardSummary>.Fail(kind, "x"));

        var result = await repo.GetSummaryAsync();

        Assert.True(result.IsSuccess);
        Assert.Equal("cached", result.Data!.Stats[0].Title);
    }

    [Fact]
    public async Task Auth_errors_are_never_hidden_behind_cached_data()
    {
        await _cache.SetAsync(CachedHomeRepository.CacheKey, SqliteCacheStoreTests.Summary("cached"));
        var repo = Create(ApiResult<DashboardSummary>.Fail(ApiErrorKind.Unauthorized, "x"));

        var result = await repo.GetSummaryAsync();

        Assert.Equal(ApiErrorKind.Unauthorized, result.Error!.Kind);
    }

    [Fact]
    public async Task Offline_reads_the_cache_without_calling_the_api()
    {
        await _cache.SetAsync(CachedHomeRepository.CacheKey, SqliteCacheStoreTests.Summary("cached"));
        var inner = new StubRepository(Ok("fresh"));
        _net.Set(false);

        var result = await new CachedHomeRepository(inner, _cache, _net, _clock).GetSummaryAsync();

        Assert.Equal("cached", result.Data!.Stats[0].Title);
        Assert.Equal(0, inner.Calls);
    }

    [Fact]
    public async Task Cache_older_than_MaxAge_is_ignored()
    {
        await _cache.SetAsync(CachedHomeRepository.CacheKey, SqliteCacheStoreTests.Summary("ancient"));
        _clock.Advance(CachedHomeRepository.MaxAge + TimeSpan.FromMinutes(1));
        _net.Set(false);

        var result = await Create(Ok("fresh")).GetSummaryAsync();

        Assert.Equal(ApiErrorKind.Network, result.Error!.Kind);
    }

    private CachedHomeRepository Create(ApiResult<DashboardSummary> result) =>
        new(new StubRepository(result), _cache, _net, _clock);

    private static ApiResult<DashboardSummary> Ok(string title) =>
        ApiResult<DashboardSummary>.Ok(SqliteCacheStoreTests.Summary(title));

    private sealed class StubRepository(ApiResult<DashboardSummary> result) : IHomeRepository
    {
        public int Calls { get; private set; }

        public Task<ApiResult<DashboardSummary>> GetSummaryAsync(CancellationToken ct = default)
        {
            Calls++;
            return Task.FromResult(result);
        }
    }
}

internal sealed class ManualClock : TimeProvider
{
    private DateTimeOffset _now = new(2026, 1, 1, 0, 0, 0, TimeSpan.Zero);
    public override DateTimeOffset GetUtcNow() => _now;
    public void Advance(TimeSpan by) => _now += by;
}
