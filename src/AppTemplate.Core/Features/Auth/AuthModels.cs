namespace AppTemplate.Core.Features.Auth;

// DTOs mirror the backend contract exactly. Keep UI-only shapes out of here.

public sealed record LoginRequest(string Email, string Password);

public sealed record AuthResponse(string AccessToken, string? RefreshToken, UserProfile User);

public sealed record UserProfile(string Id, string Email, string DisplayName, string? AvatarUrl = null)
{
    public string FirstName => DisplayName.Split(' ', StringSplitOptions.RemoveEmptyEntries).FirstOrDefault() ?? DisplayName;
}
