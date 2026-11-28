using AppTemplate.Core.Api;
using AppTemplate.Core.Features.Auth;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;

namespace AppTemplate.Core.Auth;

/// <summary>What happened when the app tried to swap an expired access token for a new one.</summary>
public enum RefreshOutcome
{
    /// <summary>New tokens are stored (by this call or by a concurrent one). Retry the request.</summary>
    Refreshed,

    /// <summary>The API refused the refresh token (or there is none). The session is over.</summary>
    Rejected,

    /// <summary>The refresh could not be attempted (offline, timeout, 5xx). Keep the session; the call fails.</summary>
    Unavailable,
}

/// <summary>Exchanges the refresh token for new tokens. Used by <see cref="AuthHeaderHandler"/> on a 401.</summary>
public interface ITokenRefresher
{
    /// <param name="failedAccessToken">The access token the API just rejected.</param>
    Task<RefreshOutcome> RefreshAsync(string failedAccessToken, CancellationToken ct = default);
}

/// <summary>
/// Single-flight refresh: when five requests get a 401 at the same moment, only the first one calls
/// <c>POST auth/refresh</c>; the others wait, see the token already changed, and simply retry.
/// <para>
/// The <paramref name="api"/> passed in MUST use an <see cref="HttpClient"/> without
/// <see cref="AuthHeaderHandler"/> in its pipeline, otherwise a 401 on refresh would recurse.
/// </para>
/// </summary>
public sealed class TokenRefresher(ITokenStore tokens, IApiClient api, ILogger<TokenRefresher>? logger = null) : ITokenRefresher
{
    private readonly SemaphoreSlim _gate = new(1, 1);
    private readonly ILogger _log = logger ?? NullLogger<TokenRefresher>.Instance;

    public async Task<RefreshOutcome> RefreshAsync(string failedAccessToken, CancellationToken ct = default)
    {
        await _gate.WaitAsync(ct).ConfigureAwait(false);
        try
        {
            // Someone else refreshed while we waited for the gate: nothing to do but retry.
            var current = await tokens.GetAccessTokenAsync().ConfigureAwait(false);
            if (!string.IsNullOrEmpty(current) && current != failedAccessToken)
                return RefreshOutcome.Refreshed;

            var refreshToken = await tokens.GetRefreshTokenAsync().ConfigureAwait(false);
            if (string.IsNullOrEmpty(refreshToken))
                return RefreshOutcome.Rejected;

            var result = await api.PostAsync<RefreshRequest, AuthTokens>(
                ApiEndpoints.Auth.Refresh, new RefreshRequest(refreshToken), ct).ConfigureAwait(false);

            if (result.IsSuccess && !string.IsNullOrEmpty(result.Data?.AccessToken))
            {
                // Rotating APIs send a new refresh token; others keep the old one valid.
                await tokens.SaveAsync(result.Data.AccessToken, result.Data.RefreshToken ?? refreshToken).ConfigureAwait(false);
                _log.LogInformation("Access token refreshed");
                return RefreshOutcome.Refreshed;
            }

            var kind = result.Error?.Kind ?? ApiErrorKind.Unknown;
            var outcome = kind is ApiErrorKind.Unauthorized or ApiErrorKind.Forbidden or ApiErrorKind.Validation or ApiErrorKind.NotFound
                || result.IsSuccess // 200 without a token is a broken contract: treat as rejected
                ? RefreshOutcome.Rejected
                : RefreshOutcome.Unavailable;
            _log.LogWarning("Token refresh failed: {Kind} -> {Outcome}", kind, outcome);
            return outcome;
        }
        finally
        {
            _gate.Release();
        }
    }
}
