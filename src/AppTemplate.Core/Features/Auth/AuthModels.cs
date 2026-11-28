namespace AppTemplate.Core.Features.Auth;

// DTOs mirror the backend contract exactly. Keep UI-only shapes out of here.

public sealed record LoginRequest(string Email, string Password);

public sealed record AuthResponse(string AccessToken, string? RefreshToken, UserProfile User);

/// <summary>Body of <c>POST auth/refresh</c>.</summary>
public sealed record RefreshRequest(string RefreshToken);

/// <summary>Response of <c>POST auth/refresh</c>. <see cref="RefreshToken"/> is null when the API doesn't rotate it.</summary>
public sealed record AuthTokens(string AccessToken, string? RefreshToken);

public sealed record UserProfile(string Id, string Email, string DisplayName, string? AvatarUrl = null)
{
    public string FirstName => DisplayName.Split(' ', StringSplitOptions.RemoveEmptyEntries).FirstOrDefault() ?? DisplayName;
}
