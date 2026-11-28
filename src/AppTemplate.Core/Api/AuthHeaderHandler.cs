using System.Net;
using System.Net.Http.Headers;
using AppTemplate.Core.Auth;

namespace AppTemplate.Core.Api;

/// <summary>
/// HTTP middleware (the MAUI equivalent of an Angular interceptor): attaches the bearer token
/// and ends the session when the API answers 401 to an authenticated request.
/// Extend here for refresh-token rotation.
/// </summary>
public sealed class AuthHeaderHandler(ITokenStore tokens, SessionStore session) : DelegatingHandler
{
    protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken ct)
    {
        var token = await tokens.GetAccessTokenAsync().ConfigureAwait(false);
        if (!string.IsNullOrEmpty(token))
            request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);

        var response = await base.SendAsync(request, ct).ConfigureAwait(false);

        if (response.StatusCode == HttpStatusCode.Unauthorized && !string.IsNullOrEmpty(token))
            await session.ExpireAsync().ConfigureAwait(false);

        return response;
    }
}
