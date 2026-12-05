namespace AppTemplate.Core.Features.Auth;

// DTOs mirror the backend contract exactly. Keep UI-only shapes out of here.

public sealed record LoginRequest(string Email, string Password);

public sealed record AuthResponse(string AccessToken, string? RefreshToken, UserProfile User);

/// <summary>Body of <c>POST auth/refresh</c>.</summary>
public sealed record RefreshRequest(string RefreshToken);

/// <summary>Response of <c>POST auth/refresh</c>. <see cref="RefreshToken"/> is null when the API doesn't rotate it.</summary>
public sealed record AuthTokens(string AccessToken, string? RefreshToken);

/// <summary>Body of <c>POST auth/register</c>.</summary>
public sealed record RegisterRequest(string DisplayName, string Email, string Password);

/// <summary>
/// The signed-in user. <see cref="Roles"/> pick the user's area (docs/roles-and-areas.md); <see cref="Permissions"/>
/// gate single pages and buttons. Both come from your API (from the token's claims or <c>auth/me</c>).
/// </summary>
public sealed record UserProfile(
    string Id, string Email, string DisplayName, string? AvatarUrl = null,
    IReadOnlyList<string>? Roles = null, IReadOnlyList<string>? Permissions = null)
{
    public string FirstName => DisplayName.Split(' ', StringSplitOptions.RemoveEmptyEntries).FirstOrDefault() ?? DisplayName;

    public bool IsInRole(string role) => Roles?.Contains(role, StringComparer.OrdinalIgnoreCase) == true;

    public bool Can(string permission) => Permissions?.Contains(permission, StringComparer.OrdinalIgnoreCase) == true;
}
