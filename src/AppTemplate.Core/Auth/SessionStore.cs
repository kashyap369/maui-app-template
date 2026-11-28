using AppTemplate.Core.Features.Auth;
using CommunityToolkit.Mvvm.ComponentModel;

namespace AppTemplate.Core.Auth;

public enum SessionEndReason { SignedOut, Expired }

/// <summary>
/// App-wide state: who is signed in. A singleton every feature can read.
/// It is observable, so XAML can bind to <see cref="CurrentUser"/> directly, and it raises
/// <see cref="Ended"/> so the shell can route to the login page from one place.
/// </summary>
public sealed partial class SessionStore(ITokenStore tokens) : ObservableObject
{
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(IsAuthenticated))]
    public partial UserProfile? CurrentUser { get; private set; }

    public bool IsAuthenticated => CurrentUser is not null;

    /// <summary>Raised after sign-out or expiry. The app navigates to login in response.</summary>
    public event EventHandler<SessionEndReason>? Ended;

    public async Task StartAsync(AuthResponse auth)
    {
        await tokens.SaveAsync(auth.AccessToken, auth.RefreshToken);
        CurrentUser = auth.User;
    }

    /// <summary>Called on app start. Returns true when a stored session was found.</summary>
    public async Task<bool> RestoreAsync(Func<Task<UserProfile?>> loadProfile)
    {
        var token = await tokens.GetAccessTokenAsync();
        if (string.IsNullOrEmpty(token)) return false;

        var user = await loadProfile();
        if (user is null)
        {
            await tokens.ClearAsync();
            return false;
        }

        CurrentUser = user;
        return true;
    }

    public Task SignOutAsync() => EndAsync(SessionEndReason.SignedOut);

    public Task ExpireAsync() => IsAuthenticated ? EndAsync(SessionEndReason.Expired) : Task.CompletedTask;

    private async Task EndAsync(SessionEndReason reason)
    {
        await tokens.ClearAsync();
        CurrentUser = null;
        Ended?.Invoke(this, reason);
    }
}
