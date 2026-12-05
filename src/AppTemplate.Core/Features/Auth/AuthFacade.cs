using AppTemplate.Core.Api;
using AppTemplate.Core.Auth;
using CommunityToolkit.Mvvm.ComponentModel;

namespace AppTemplate.Core.Features.Auth;

/// <summary>
/// Feature orchestration for auth: calls the repository, updates the session, exposes busy/error state.
/// ViewModels call the facade; they never call repositories or <see cref="IApiClient"/> directly.
/// </summary>
public sealed partial class AuthFacade(IAuthRepository repository, SessionStore session) : ObservableObject
{
    [ObservableProperty]
    public partial bool IsBusy { get; private set; }

    /// <summary>Signs in. On failure returns the <see cref="ApiError"/> so the form can map field errors.</summary>
    public async Task<ApiError?> LoginAsync(string email, string password, CancellationToken ct = default)
    {
        if (IsBusy) return null; // ignore double taps
        IsBusy = true;
        try
        {
            var result = await repository.LoginAsync(new LoginRequest(email.Trim(), password), ct);
            if (!result.IsSuccess) return result.Error;

            await session.StartAsync(result.Data!);
            return null;
        }
        finally
        {
            IsBusy = false;
        }
    }

    /// <summary>Creates an account and signs in. On failure returns the <see cref="ApiError"/> (field errors map to the form).</summary>
    public async Task<ApiError?> RegisterAsync(string displayName, string email, string password, CancellationToken ct = default)
    {
        if (IsBusy) return null;
        IsBusy = true;
        try
        {
            var result = await repository.RegisterAsync(new RegisterRequest(displayName.Trim(), email.Trim(), password), ct);
            if (!result.IsSuccess) return result.Error;

            await session.StartAsync(result.Data!);
            return null;
        }
        finally
        {
            IsBusy = false;
        }
    }

    /// <summary>Restores a stored session on app start.</summary>
    public Task<bool> TryRestoreSessionAsync(CancellationToken ct = default) =>
        session.RestoreAsync(async () =>
        {
            var profile = await repository.GetProfileAsync(ct);
            return profile.IsSuccess ? profile.Data : null;
        });

    public Task SignOutAsync() => session.SignOutAsync();
}
