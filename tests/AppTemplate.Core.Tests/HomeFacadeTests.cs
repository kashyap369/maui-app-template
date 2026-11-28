using AppTemplate.Core.Api;
using AppTemplate.Core.Common;
using AppTemplate.Core.Config;
using AppTemplate.Core.Features.Home;
using AppTemplate.Core.Network;

namespace AppTemplate.Core.Tests;

public class HomeFacadeTests
{
    private readonly ManualClock _clock = new();
    private readonly AppSettings _settings = new() { ApiBaseUrl = "https://api.test/", CacheDuration = TimeSpan.FromMinutes(1) };
    private readonly FakeConnectivityService _net = new();

    [Fact]
    public async Task Offline_first_load_without_a_cache_shows_the_offline_message()
    {
        _net.Set(false);
        var repo = new CountingRepository(ApiResult<DashboardSummary>.Fail(ApiErrorKind.Network, "raw network error"));
        var facade = new HomeFacade(repo, _settings, _clock, _net);

        await facade.LoadAsync();

        Assert.Equal(1, repo.Calls); // asked once: a caching repository could have answered from disk
        Assert.Equal(ScreenState.Error, facade.State);
        Assert.Equal(HomeFacade.OfflineMessage, facade.ErrorMessage);
    }

    [Fact]
    public async Task Offline_first_load_shows_what_the_repository_cached()
    {
        var cache = new Caching.InMemoryCacheStore(_clock);
        var api = new CountingRepository(Ok());
        var cached = new CachedHomeRepository(api, cache, _net, _clock);
        await cached.GetSummaryAsync(); // online once: fills the cache
        _net.Set(false);

        var facade = new HomeFacade(cached, _settings, _clock, _net);
        await facade.LoadAsync();

        Assert.Equal(1, api.Calls); // no network call while offline
        Assert.Equal(ScreenState.Content, facade.State);
    }

    [Fact]
    public async Task Offline_refresh_keeps_cached_content_and_skips_the_api()
    {
        var repo = new CountingRepository(Ok());
        var facade = new HomeFacade(repo, _settings, _clock, _net);
        await facade.LoadAsync();

        _net.Set(false);
        await facade.LoadAsync(force: true);

        Assert.Equal(1, repo.Calls);
        Assert.Equal(ScreenState.Content, facade.State);
        Assert.NotNull(facade.Summary);
    }

    [Fact]
    public async Task Coming_back_online_reloads_after_an_offline_error()
    {
        _net.Set(false);
        var repo = new CountingRepository(ApiResult<DashboardSummary>.Fail(ApiErrorKind.Network, "offline"));
        var facade = new HomeFacade(repo, _settings, _clock, _net);
        await facade.LoadAsync();
        Assert.Equal(ScreenState.Error, facade.State);

        repo.Result = Ok();
        _net.Set(true); // the fake repository completes synchronously, so the reload is done here

        Assert.Equal(2, repo.Calls);
        Assert.Equal(ScreenState.Content, facade.State);
    }

    [Fact]
    public void Coming_back_online_does_nothing_for_a_screen_never_opened()
    {
        var repo = new CountingRepository(Ok());
        _ = new HomeFacade(repo, _settings, _clock, _net);

        _net.Set(false);
        _net.Set(true);

        Assert.Equal(0, repo.Calls);
    }

    [Fact]
    public async Task First_load_goes_Loading_then_Content()
    {
        var repo = new CountingRepository(Ok());
        var facade = new HomeFacade(repo, _settings, _clock, _net);
        var states = new List<ScreenState>();
        facade.PropertyChanged += (_, e) => { if (e.PropertyName == nameof(HomeFacade.State)) states.Add(facade.State); };

        await facade.LoadAsync();

        Assert.Equal([ScreenState.Loading, ScreenState.Content], states);
        Assert.NotNull(facade.Summary);
    }

    [Fact]
    public async Task Fresh_cache_is_not_refetched_but_force_and_stale_are()
    {
        var repo = new CountingRepository(Ok());
        var facade = new HomeFacade(repo, _settings, _clock, _net);

        await facade.LoadAsync();
        await facade.LoadAsync();
        Assert.Equal(1, repo.Calls);

        await facade.LoadAsync(force: true);
        Assert.Equal(2, repo.Calls);

        _clock.Advance(TimeSpan.FromMinutes(2));
        await facade.LoadAsync();
        Assert.Equal(3, repo.Calls);
    }

    [Fact]
    public async Task Error_without_data_shows_Error_state()
    {
        var facade = new HomeFacade(new CountingRepository(ApiResult<DashboardSummary>.Fail(ApiErrorKind.Network, "offline")), _settings, _clock, _net);

        await facade.LoadAsync();

        Assert.Equal(ScreenState.Error, facade.State);
        Assert.Equal("offline", facade.ErrorMessage);
    }

    [Fact]
    public async Task Empty_summary_shows_Empty_state()
    {
        var facade = new HomeFacade(new CountingRepository(ApiResult<DashboardSummary>.Ok(new([], []))), _settings, _clock, _net);

        await facade.LoadAsync();

        Assert.Equal(ScreenState.Empty, facade.State);
    }

    [Fact]
    public async Task Reset_clears_cached_data()
    {
        var facade = new HomeFacade(new CountingRepository(Ok()), _settings, _clock, _net);
        await facade.LoadAsync();

        facade.Reset();

        Assert.Null(facade.Summary);
        Assert.Equal(ScreenState.Idle, facade.State);
    }

    private static ApiResult<DashboardSummary> Ok() =>
        ApiResult<DashboardSummary>.Ok(new([new StatItem("orders", "Orders", "1")], []));

    private sealed class CountingRepository(ApiResult<DashboardSummary> result) : IHomeRepository
    {
        public int Calls { get; private set; }
        public ApiResult<DashboardSummary> Result { get; set; } = result;

        public Task<ApiResult<DashboardSummary>> GetSummaryAsync(CancellationToken ct = default)
        {
            Calls++;
            return Task.FromResult(Result);
        }
    }

    private sealed class ManualClock : TimeProvider
    {
        private DateTimeOffset _now = new(2026, 1, 1, 0, 0, 0, TimeSpan.Zero);
        public override DateTimeOffset GetUtcNow() => _now;
        public void Advance(TimeSpan by) => _now += by;
    }
}
