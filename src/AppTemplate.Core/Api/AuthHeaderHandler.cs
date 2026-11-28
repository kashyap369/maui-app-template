using System.Net;
using System.Net.Http.Headers;
using AppTemplate.Core.Auth;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;

namespace AppTemplate.Core.Api;

/// <summary>
/// HTTP middleware (the MAUI equivalent of an Angular interceptor):
/// <list type="number">
/// <item>attaches the bearer token;</item>
/// <item>on a 401 to an authenticated request, refreshes the token once (<see cref="ITokenRefresher"/>,
/// single-flight) and retries the request with the new token;</item>
/// <item>ends the session when the refresh is rejected. When the refresh is merely unavailable
/// (offline, 5xx) the session is kept and the 401 is returned to the caller.</item>
/// </list>
/// </summary>
public sealed class AuthHeaderHandler(
    ITokenStore tokens,
    SessionStore session,
    ITokenRefresher refresher,
    ILogger<AuthHeaderHandler>? logger = null) : DelegatingHandler
{
    private readonly ILogger _log = logger ?? NullLogger<AuthHeaderHandler>.Instance;

    protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken ct)
    {
        var token = await tokens.GetAccessTokenAsync().ConfigureAwait(false);
        if (string.IsNullOrEmpty(token))
            return await base.SendAsync(request, ct).ConfigureAwait(false);

        // A request can't be sent twice; buffer the body now so it can be copied for the retry.
        if (request.Content is not null)
            await request.Content.LoadIntoBufferAsync(ct).ConfigureAwait(false);

        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
        var response = await base.SendAsync(request, ct).ConfigureAwait(false);
        if (response.StatusCode != HttpStatusCode.Unauthorized)
            return response;

        var outcome = await refresher.RefreshAsync(token, ct).ConfigureAwait(false);
        switch (outcome)
        {
            case RefreshOutcome.Refreshed:
                var newToken = await tokens.GetAccessTokenAsync().ConfigureAwait(false);
                using (var retry = await CloneAsync(request, ct).ConfigureAwait(false))
                {
                    retry.Headers.Authorization = new AuthenticationHeaderValue("Bearer", newToken);
                    response.Dispose();
                    var retried = await base.SendAsync(retry, ct).ConfigureAwait(false);
                    if (retried.StatusCode == HttpStatusCode.Unauthorized)
                    {
                        // A brand-new token was refused too: the account was revoked/disabled.
                        _log.LogWarning("401 after a successful refresh; ending the session");
                        await session.ExpireAsync().ConfigureAwait(false);
                    }
                    return retried;
                }

            case RefreshOutcome.Rejected:
                await session.ExpireAsync().ConfigureAwait(false);
                return response;

            default: // Unavailable: keep the user signed in; the caller sees the 401 as a normal error.
                return response;
        }
    }

    private static async Task<HttpRequestMessage> CloneAsync(HttpRequestMessage original, CancellationToken ct)
    {
        var clone = new HttpRequestMessage(original.Method, original.RequestUri) { Version = original.Version };
        foreach (var header in original.Headers)
            clone.Headers.TryAddWithoutValidation(header.Key, header.Value);
        foreach (var option in original.Options)
            ((IDictionary<string, object?>)clone.Options)[option.Key] = option.Value;

        if (original.Content is not null)
        {
            var body = new ByteArrayContent(await original.Content.ReadAsByteArrayAsync(ct).ConfigureAwait(false));
            foreach (var header in original.Content.Headers)
                body.Headers.TryAddWithoutValidation(header.Key, header.Value);
            clone.Content = body;
        }
        return clone;
    }
}
