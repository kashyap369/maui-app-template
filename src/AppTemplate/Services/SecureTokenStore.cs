using AppTemplate.Core.Auth;

namespace AppTemplate.Services;

/// <summary>
/// Tokens in the platform keychain (iOS/Mac Keychain, Android Keystore, Windows DPAPI).
/// Never store tokens in Preferences: those are plain text on disk.
/// </summary>
public sealed class SecureTokenStore(ISecureStorage storage) : ITokenStore
{
    private const string AccessKey = "auth.access";
    private const string RefreshKey = "auth.refresh";

    // Fallback for environments where secure storage is unavailable (some emulators / unpackaged desktop).
    private readonly InMemoryTokenStore _fallback = new();
    private bool _useFallback;

    public async Task<string?> GetAccessTokenAsync() => await GetAsync(AccessKey, _fallback.GetAccessTokenAsync);

    public async Task<string?> GetRefreshTokenAsync() => await GetAsync(RefreshKey, _fallback.GetRefreshTokenAsync);

    public async Task SaveAsync(string accessToken, string? refreshToken)
    {
        if (!_useFallback)
        {
            try
            {
                await storage.SetAsync(AccessKey, accessToken);
                if (refreshToken is null) storage.Remove(RefreshKey);
                else await storage.SetAsync(RefreshKey, refreshToken);
                return;
            }
            catch (Exception ex) { UseFallback(ex); }
        }
        await _fallback.SaveAsync(accessToken, refreshToken);
    }

    public async Task ClearAsync()
    {
        try { storage.Remove(AccessKey); storage.Remove(RefreshKey); }
        catch (Exception ex) { UseFallback(ex); }
        await _fallback.ClearAsync();
    }

    private async Task<string?> GetAsync(string key, Func<Task<string?>> fallback)
    {
        if (_useFallback) return await fallback();
        try { return await storage.GetAsync(key); }
        catch (Exception ex) { UseFallback(ex); return await fallback(); }
    }

    private void UseFallback(Exception ex)
    {
        _useFallback = true;
        System.Diagnostics.Debug.WriteLine($"[SecureTokenStore] Secure storage unavailable, using memory: {ex.Message}");
    }
}
