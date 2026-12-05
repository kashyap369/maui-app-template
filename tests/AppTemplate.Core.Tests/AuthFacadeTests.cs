using AppTemplate.Core.Api;
using AppTemplate.Core.Auth;
using AppTemplate.Core.Features.Auth;

namespace AppTemplate.Core.Tests;

public class AuthFacadeTests
{
    private readonly InMemoryTokenStore _tokens = new();
    private readonly SessionStore _session;
    private readonly AuthFacade _auth;

    public AuthFacadeTests()
    {
        _session = new SessionStore(_tokens);
        _auth = new AuthFacade(new FakeAuthRepository(), _session);
    }

    [Fact]
    public async Task Login_success_starts_session_and_stores_token()
    {
        var error = await _auth.LoginAsync(" alex@example.com ", "secret");

        Assert.Null(error);
        Assert.True(_session.IsAuthenticated);
        Assert.Equal("alex@example.com", _session.CurrentUser!.Email); // trimmed
        Assert.Equal("fake-access-token:alex@example.com", await _tokens.GetAccessTokenAsync());
        Assert.False(_auth.IsBusy);
    }

    [Fact]
    public async Task Login_failure_returns_error_and_keeps_signed_out()
    {
        var error = await _auth.LoginAsync("alex@example.com", "wrong");

        Assert.Equal(ApiErrorKind.Unauthorized, error!.Kind);
        Assert.False(_session.IsAuthenticated);
        Assert.Null(await _tokens.GetAccessTokenAsync());
    }

    [Fact]
    public async Task Sign_out_clears_tokens_and_raises_Ended()
    {
        await _auth.LoginAsync("alex@example.com", "secret");
        SessionEndReason? reason = null;
        _session.Ended += (_, r) => reason = r;

        await _auth.SignOutAsync();

        Assert.Equal(SessionEndReason.SignedOut, reason);
        Assert.False(_session.IsAuthenticated);
        Assert.Null(await _tokens.GetAccessTokenAsync());
    }

    [Fact]
    public async Task Restore_without_token_returns_false()
    {
        Assert.False(await _auth.TryRestoreSessionAsync());
    }

    [Fact]
    public async Task Restore_with_token_loads_profile()
    {
        await _tokens.SaveAsync("stored", null);

        Assert.True(await _auth.TryRestoreSessionAsync());
        Assert.NotNull(_session.CurrentUser);
    }

    [Fact]
    public async Task Expire_only_fires_when_signed_in()
    {
        var fired = 0;
        _session.Ended += (_, _) => fired++;

        await _session.ExpireAsync();
        Assert.Equal(0, fired);

        await _auth.LoginAsync("alex@example.com", "secret");
        await _session.ExpireAsync();
        Assert.Equal(1, fired);
    }
}
