using System.Net;
using System.Text;
using AppTemplate.Core.Api;
using AppTemplate.Core.Auth;
using AppTemplate.Core.Features.Auth;

namespace AppTemplate.Core.Tests;

public class TokenRefreshTests
{
    private readonly InMemoryTokenStore _tokens = new();
    private readonly SessionStore _session;

    public TokenRefreshTests() => _session = new SessionStore(_tokens);

    private Task SignInAsync(string access = "old", string? refresh = "r1") =>
        _session.StartAsync(new AuthResponse(access, refresh, new UserProfile("u1", "a@b.co", "Alex Morgan")));

    // ---------- AuthHeaderHandler ----------

    [Fact]
    public async Task On_401_it_refreshes_once_and_retries_with_the_new_token_and_same_body()
    {
        await SignInAsync();
        var seen = new List<(string? Auth, string Body)>();
        var http = Client(new StubRefresher(_tokens, RefreshOutcome.Refreshed, newAccess: "new"), req =>
        {
            seen.Add((req.Headers.Authorization?.Parameter, req.Content?.ReadAsStringAsync().Result ?? ""));
            return req.Headers.Authorization?.Parameter == "new" ? HttpStatusCode.OK : HttpStatusCode.Unauthorized;
        });

        var response = await http.PostAsync("orders", new StringContent("{\"qty\":2}", Encoding.UTF8, "application/json"));

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal([("old", "{\"qty\":2}"), ("new", "{\"qty\":2}")], seen);
        Assert.True(_session.IsAuthenticated);
    }

    [Fact]
    public async Task Rejected_refresh_expires_the_session()
    {
        await SignInAsync();
        SessionEndReason? ended = null;
        _session.Ended += (_, reason) => ended = reason;
        var http = Client(new StubRefresher(_tokens, RefreshOutcome.Rejected), _ => HttpStatusCode.Unauthorized);

        var response = await http.GetAsync("me");

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
        Assert.False(_session.IsAuthenticated);
        Assert.Equal(SessionEndReason.Expired, ended);
    }

    [Fact]
    public async Task Unavailable_refresh_keeps_the_user_signed_in()
    {
        await SignInAsync();
        var http = Client(new StubRefresher(_tokens, RefreshOutcome.Unavailable), _ => HttpStatusCode.Unauthorized);

        var response = await http.GetAsync("me");

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
        Assert.True(_session.IsAuthenticated);
    }

    [Fact]
    public async Task Anonymous_401_does_not_try_to_refresh()
    {
        var refresher = new StubRefresher(_tokens, RefreshOutcome.Refreshed);
        var http = Client(refresher, _ => HttpStatusCode.Unauthorized);

        await http.PostAsync("auth/login", new StringContent("{}"));

        Assert.Equal(0, refresher.Calls);
    }

    [Fact]
    public async Task A_401_even_after_refreshing_ends_the_session()
    {
        await SignInAsync();
        var http = Client(new StubRefresher(_tokens, RefreshOutcome.Refreshed, newAccess: "new"), _ => HttpStatusCode.Unauthorized);

        await http.GetAsync("me");

        Assert.False(_session.IsAuthenticated);
    }

    // ---------- TokenRefresher ----------

    [Fact]
    public async Task Concurrent_refreshes_call_the_api_only_once()
    {
        await SignInAsync();
        var api = new RefreshApi(ApiResult<AuthTokens>.Ok(new AuthTokens("new", "r2")), delay: TimeSpan.FromMilliseconds(50));
        var refresher = new TokenRefresher(_tokens, api);

        var outcomes = await Task.WhenAll(Enumerable.Range(0, 5).Select(_ => refresher.RefreshAsync("old")));

        Assert.All(outcomes, o => Assert.Equal(RefreshOutcome.Refreshed, o));
        Assert.Equal(1, api.Calls);
        Assert.Equal("new", await _tokens.GetAccessTokenAsync());
        Assert.Equal("r2", await _tokens.GetRefreshTokenAsync());
    }

    [Fact]
    public async Task Non_rotating_api_keeps_the_old_refresh_token()
    {
        await SignInAsync();
        var refresher = new TokenRefresher(_tokens, new RefreshApi(ApiResult<AuthTokens>.Ok(new AuthTokens("new", null))));

        await refresher.RefreshAsync("old");

        Assert.Equal("r1", await _tokens.GetRefreshTokenAsync());
    }

    [Theory]
    [InlineData(ApiErrorKind.Unauthorized, RefreshOutcome.Rejected)]
    [InlineData(ApiErrorKind.Validation, RefreshOutcome.Rejected)]
    [InlineData(ApiErrorKind.Network, RefreshOutcome.Unavailable)]
    [InlineData(ApiErrorKind.Timeout, RefreshOutcome.Unavailable)]
    [InlineData(ApiErrorKind.Server, RefreshOutcome.Unavailable)]
    public async Task Refresh_errors_map_to_outcomes(ApiErrorKind kind, RefreshOutcome expected)
    {
        await SignInAsync();
        var refresher = new TokenRefresher(_tokens, new RefreshApi(ApiResult<AuthTokens>.Fail(kind, "x")));

        Assert.Equal(expected, await refresher.RefreshAsync("old"));
    }

    [Fact]
    public async Task No_refresh_token_is_rejected_without_calling_the_api()
    {
        await SignInAsync(refresh: null);
        var api = new RefreshApi(ApiResult<AuthTokens>.Ok(new AuthTokens("new", null)));

        Assert.Equal(RefreshOutcome.Rejected, await new TokenRefresher(_tokens, api).RefreshAsync("old"));
        Assert.Equal(0, api.Calls);
    }

    // ---------- helpers ----------

    private HttpClient Client(ITokenRefresher refresher, Func<HttpRequestMessage, HttpStatusCode> respond) =>
        new(new AuthHeaderHandler(_tokens, _session, refresher) { InnerHandler = new StatusHandler(respond) })
        { BaseAddress = new Uri("https://api.test/") };

    private sealed class StatusHandler(Func<HttpRequestMessage, HttpStatusCode> respond) : HttpMessageHandler
    {
        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken ct) =>
            Task.FromResult(new HttpResponseMessage(respond(request)));
    }

    private sealed class StubRefresher(ITokenStore tokens, RefreshOutcome outcome, string? newAccess = null) : ITokenRefresher
    {
        public int Calls { get; private set; }

        public async Task<RefreshOutcome> RefreshAsync(string failedAccessToken, CancellationToken ct = default)
        {
            Calls++;
            if (outcome == RefreshOutcome.Refreshed && newAccess is not null)
                await tokens.SaveAsync(newAccess, await tokens.GetRefreshTokenAsync());
            return outcome;
        }
    }

    private sealed class RefreshApi(ApiResult<AuthTokens> result, TimeSpan delay = default) : IApiClient
    {
        public int Calls { get; private set; }

        public async Task<ApiResult<TResponse>> PostAsync<TRequest, TResponse>(string path, TRequest body, CancellationToken ct = default)
        {
            Calls++;
            if (delay > TimeSpan.Zero) await Task.Delay(delay, ct);
            return (ApiResult<TResponse>)(object)result;
        }

        public Task<ApiResult<T>> GetAsync<T>(string path, CancellationToken ct = default) => throw new NotSupportedException();
        public Task<ApiResult<TResponse>> PutAsync<TRequest, TResponse>(string path, TRequest body, CancellationToken ct = default) => throw new NotSupportedException();
        public Task<ApiResult<Unit>> DeleteAsync(string path, CancellationToken ct = default) => throw new NotSupportedException();
    }
}
