using AppTemplate.Core.Api;
using AppTemplate.Core.Common;
using AppTemplate.Core.Config;
using AppTemplate.Core.Features.Home;

namespace AppTemplate.Core.Tests;

public class HomeFacadeTests
{
    private readonly ManualClock _clock = new();
    private readonly AppSettings _settings = new() { ApiBaseUrl = "https://api.test/", CacheDuration = TimeSpan.FromMinutes(1) };

    [Fact]
    public async Task First_load_goes_Loading_then_Content()
    {
        var repo = new CountingRepository(Ok());
        var facade = new HomeFacade(repo, _settings, _clock);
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
        var facade = new HomeFacade(repo, _settings, _clock);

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
        var facade = new HomeFacade(new CountingRepository(ApiResult<DashboardSummary>.Fail(ApiErrorKind.Network, "offline")), _settings, _clock);

        await facade.LoadAsync();

        Assert.Equal(ScreenState.Error, facade.State);
        Assert.Equal("offline", facade.ErrorMessage);
    }

    [Fact]
    public async Task Empty_summary_shows_Empty_state()
    {
        var facade = new HomeFacade(new CountingRepository(ApiResult<DashboardSummary>.Ok(new([], []))), _settings, _clock);

        await facade.LoadAsync();

        Assert.Equal(ScreenState.Empty, facade.State);
    }

    [Fact]
    public async Task Reset_clears_cached_data()
    {
        var facade = new HomeFacade(new CountingRepository(Ok()), _settings, _clock);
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

        public Task<ApiResult<DashboardSummary>> GetSummaryAsync(CancellationToken ct = default)
        {
            Calls++;
            return Task.FromResult(result);
        }
    }

    private sealed class ManualClock : TimeProvider
    {
        private DateTimeOffset _now = new(2026, 1, 1, 0, 0, 0, TimeSpan.Zero);
        public override DateTimeOffset GetUtcNow() => _now;
        public void Advance(TimeSpan by) => _now += by;
    }
}
