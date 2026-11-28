using AppTemplate.Core.Api;

namespace AppTemplate.Core.Features.Auth;

/// <summary>Data access for auth. One method per endpoint, no state, no UI.</summary>
public interface IAuthRepository
{
    Task<ApiResult<AuthResponse>> LoginAsync(LoginRequest request, CancellationToken ct = default);
    Task<ApiResult<UserProfile>> GetProfileAsync(CancellationToken ct = default);
}

/// <summary>Real implementation: calls your backend through <see cref="IApiClient"/>.</summary>
public sealed class AuthRepository(IApiClient api) : IAuthRepository
{
    public Task<ApiResult<AuthResponse>> LoginAsync(LoginRequest request, CancellationToken ct = default) =>
        api.PostAsync<LoginRequest, AuthResponse>(ApiEndpoints.Auth.Login, request, ct);

    public Task<ApiResult<UserProfile>> GetProfileAsync(CancellationToken ct = default) =>
        api.GetAsync<UserProfile>(ApiEndpoints.Auth.Me, ct);
}

/// <summary>
/// Fake implementation used while <c>AppSettings.UseMockApi</c> is true.
/// Any valid email works; the password <c>wrong</c> returns a 401-style error so the error UI can be built.
/// </summary>
public sealed class FakeAuthRepository : IAuthRepository
{
    private static readonly UserProfile Demo = new("u_1", "alex@example.com", "Alex Morgan");

    public async Task<ApiResult<AuthResponse>> LoginAsync(LoginRequest request, CancellationToken ct = default)
    {
        await Task.Delay(700, ct).ConfigureAwait(false);
        if (request.Password == "wrong")
            return ApiResult<AuthResponse>.Fail(new ApiError(ApiErrorKind.Unauthorized, "Email or password is incorrect.", 401));

        var user = Demo with { Email = request.Email };
        return ApiResult<AuthResponse>.Ok(new AuthResponse("fake-access-token", "fake-refresh-token", user));
    }

    public async Task<ApiResult<UserProfile>> GetProfileAsync(CancellationToken ct = default)
    {
        await Task.Delay(300, ct).ConfigureAwait(false);
        return ApiResult<UserProfile>.Ok(Demo);
    }
}
