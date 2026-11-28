namespace AppTemplate.Core.Auth;

/// <summary>
/// Where tokens live. The app implements it with SecureStorage (Keychain / Keystore / DPAPI);
/// tests use <see cref="InMemoryTokenStore"/>.
/// </summary>
public interface ITokenStore
{
    Task<string?> GetAccessTokenAsync();
    Task<string?> GetRefreshTokenAsync();
    Task SaveAsync(string accessToken, string? refreshToken);
    Task ClearAsync();
}

public sealed class InMemoryTokenStore : ITokenStore
{
    private string? _access;
    private string? _refresh;

    public Task<string?> GetAccessTokenAsync() => Task.FromResult(_access);
    public Task<string?> GetRefreshTokenAsync() => Task.FromResult(_refresh);

    public Task SaveAsync(string accessToken, string? refreshToken)
    {
        _access = accessToken;
        _refresh = refreshToken;
        return Task.CompletedTask;
    }

    public Task ClearAsync()
    {
        _access = _refresh = null;
        return Task.CompletedTask;
    }
}
