using AppTemplate.Core.Auth;
using AppTemplate.Core.Api;

namespace AppTemplate.Core.Features.Auth;

/// <summary>Data access for auth. One method per endpoint, no state, no UI.</summary>
public interface IAuthRepository
{
    Task<ApiResult<AuthResponse>> LoginAsync(LoginRequest request, CancellationToken ct = default);
    Task<ApiResult<AuthResponse>> RegisterAsync(RegisterRequest request, CancellationToken ct = default);
    Task<ApiResult<UserProfile>> GetProfileAsync(CancellationToken ct = default);
}

/// <summary>Real implementation: calls your backend through <see cref="IApiClient"/>.</summary>
public sealed class AuthRepository(IApiClient api) : IAuthRepository
{
    public Task<ApiResult<AuthResponse>> LoginAsync(LoginRequest request, CancellationToken ct = default) =>
        api.PostAsync<LoginRequest, AuthResponse>(ApiEndpoints.Auth.Login, request, ct);

    public Task<ApiResult<AuthResponse>> RegisterAsync(RegisterRequest request, CancellationToken ct = default) =>
        api.PostAsync<RegisterRequest, AuthResponse>(ApiEndpoints.Auth.Register, request, ct);

    public Task<ApiResult<UserProfile>> GetProfileAsync(CancellationToken ct = default) =>
        api.GetAsync<UserProfile>(ApiEndpoints.Auth.Me, ct);
}

/// <summary>
/// Fake implementation used while <c>AppSettings.UseMockApi</c> is true.
/// Any valid email works; the password <c>wrong</c> returns a 401-style error so the error UI can be built.
/// The part before the @ picks the demo user's roles (docs/roles-and-areas.md):
/// <c>admin@</c>, <c>manager@</c>, <c>accountant@</c>, <c>owner@</c> (manager + accountant, without
/// <see cref="Permissions.LeadsCreate"/>); any other email is a member with no role.
/// </summary>
public sealed class FakeAuthRepository(ITokenStore? tokens = null) : IAuthRepository
{
    private const string TokenPrefix = "fake-access-token:";
    private static readonly UserProfile Demo = new("u_1", "alex@example.com", "Alex Morgan");

    public async Task<ApiResult<AuthResponse>> LoginAsync(LoginRequest request, CancellationToken ct = default)
    {
        await Task.Delay(700, ct).ConfigureAwait(false);
        if (request.Password == "wrong")
            return ApiResult<AuthResponse>.Fail(new ApiError(ApiErrorKind.Unauthorized, "Email or password is incorrect.", 401));

        return ApiResult<AuthResponse>.Ok(SignIn(UserFor(request.Email)));
    }

    public async Task<ApiResult<AuthResponse>> RegisterAsync(RegisterRequest request, CancellationToken ct = default)
    {
        await Task.Delay(700, ct).ConfigureAwait(false);
        // A new account never gets a staff role by itself: an admin grants roles later.
        var user = Demo with { Id = "u_new", Email = request.Email, DisplayName = request.DisplayName };
        return ApiResult<AuthResponse>.Ok(SignIn(user));
    }

    public async Task<ApiResult<UserProfile>> GetProfileAsync(CancellationToken ct = default)
    {
        await Task.Delay(300, ct).ConfigureAwait(false);
        // The fake token remembers the email, so a restored session gets the same demo user (and area) back.
        var token = tokens is null ? null : await tokens.GetAccessTokenAsync().ConfigureAwait(false);
        var email = token?.StartsWith(TokenPrefix, StringComparison.Ordinal) == true ? token[TokenPrefix.Length..] : null;
        return ApiResult<UserProfile>.Ok(email is null ? Demo : UserFor(email));
    }

    /// <summary>The demo user for an email: its local part picks the roles and permissions.</summary>
    public static UserProfile UserFor(string email)
    {
        var name = email.Split('@')[0].ToLowerInvariant();
        return name switch
        {
            "admin" => Demo with { Id = "u_admin", Email = email, DisplayName = "Ada Admin",
                Roles = [Roles.Admin], Permissions = [Permissions.UsersManage] },
            "manager" => Demo with { Id = "u_manager", Email = email, DisplayName = "Maya Manager",
                Roles = [Roles.Manager], Permissions = [Permissions.LeadsCreate] },
            "accountant" => Demo with { Id = "u_accountant", Email = email, DisplayName = "Arjun Accountant",
                Roles = [Roles.Accountant], Permissions = [Permissions.InvoicesView] },
            "owner" => Demo with { Id = "u_owner", Email = email, DisplayName = "Olivia Owner",
                Roles = [Roles.Manager, Roles.Accountant], Permissions = [Permissions.InvoicesView] },
            _ => Demo with { Email = email },
        };
    }

    private static AuthResponse SignIn(UserProfile user) =>
        new(TokenPrefix + user.Email, "fake-refresh-token", user);
}
