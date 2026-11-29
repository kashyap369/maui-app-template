using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization.Metadata;

namespace AppTemplate.Core.Api;

/// <summary>
/// The only class that talks HTTP. Repositories call it; pages and ViewModels never do.
/// Equivalent of the Angular <c>ApiService</c> + error interceptor in one place.
/// </summary>
public interface IApiClient
{
    Task<ApiResult<T>> GetAsync<T>(string path, CancellationToken ct = default);
    Task<ApiResult<TResponse>> PostAsync<TRequest, TResponse>(string path, TRequest body, CancellationToken ct = default);
    Task<ApiResult<TResponse>> PutAsync<TRequest, TResponse>(string path, TRequest body, CancellationToken ct = default);
    Task<ApiResult<Unit>> DeleteAsync(string path, CancellationToken ct = default);
}

public sealed class ApiClient(HttpClient http) : IApiClient
{
    /// <summary>
    /// Web defaults (camelCase) + the source-generated <see cref="AppJsonContext"/> only — no reflection fallback,
    /// so serialization is fast and trim-safe (0 trim warnings in Release). A DTO that is not registered there throws
    /// <see cref="NotSupportedException"/> in Debug too, so you find it before a trimmed Release build does.
    /// </summary>
    public static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web)
    {
        TypeInfoResolver = AppJsonContext.Default,
    };

    /// <summary>Source-generated metadata for <typeparamref name="T"/> (trim-safe overloads take this, not options).</summary>
    public static JsonTypeInfo<T> TypeInfo<T>() => (JsonTypeInfo<T>)JsonOptions.GetTypeInfo(typeof(T));

    public Task<ApiResult<T>> GetAsync<T>(string path, CancellationToken ct = default) =>
        SendAsync<T>(() => new HttpRequestMessage(HttpMethod.Get, path), ct);

    public Task<ApiResult<TResponse>> PostAsync<TRequest, TResponse>(string path, TRequest body, CancellationToken ct = default) =>
        SendAsync<TResponse>(() => new HttpRequestMessage(HttpMethod.Post, path) { Content = JsonContent.Create(body, TypeInfo<TRequest>()) }, ct);

    public Task<ApiResult<TResponse>> PutAsync<TRequest, TResponse>(string path, TRequest body, CancellationToken ct = default) =>
        SendAsync<TResponse>(() => new HttpRequestMessage(HttpMethod.Put, path) { Content = JsonContent.Create(body, TypeInfo<TRequest>()) }, ct);

    public Task<ApiResult<Unit>> DeleteAsync(string path, CancellationToken ct = default) =>
        SendAsync<Unit>(() => new HttpRequestMessage(HttpMethod.Delete, path), ct);

    private async Task<ApiResult<T>> SendAsync<T>(Func<HttpRequestMessage> build, CancellationToken ct)
    {
        try
        {
            using var request = build();
            using var response = await http.SendAsync(request, HttpCompletionOption.ResponseHeadersRead, ct).ConfigureAwait(false);

            if (!response.IsSuccessStatusCode)
                return ApiResult<T>.Fail(await ReadErrorAsync(response, ct).ConfigureAwait(false));

            if (typeof(T) == typeof(Unit) || response.StatusCode == HttpStatusCode.NoContent || response.Content.Headers.ContentLength == 0)
                return ApiResult<T>.Ok(default!);

            var data = await response.Content.ReadFromJsonAsync(TypeInfo<T>(), ct).ConfigureAwait(false);
            return ApiResult<T>.Ok(data!);
        }
        catch (OperationCanceledException) when (ct.IsCancellationRequested)
        {
            return ApiResult<T>.Fail(ApiErrorKind.Cancelled, "The request was cancelled.");
        }
        catch (OperationCanceledException)
        {
            return ApiResult<T>.Fail(ApiErrorKind.Timeout, "The server took too long to respond. Please try again.");
        }
        catch (HttpRequestException)
        {
            return ApiResult<T>.Fail(ApiErrorKind.Network, "No connection. Check your internet and try again.");
        }
        catch (JsonException)
        {
            return ApiResult<T>.Fail(ApiErrorKind.Unknown, "The server sent a response the app could not read.");
        }
    }

    /// <summary>Maps a failed response (ideally RFC 7807 ProblemDetails) to an <see cref="ApiError"/>.</summary>
    internal static async Task<ApiError> ReadErrorAsync(HttpResponseMessage response, CancellationToken ct)
    {
        var status = (int)response.StatusCode;
        ProblemDetailsDto? problem = null;
        try
        {
            if (response.Content.Headers.ContentLength is not 0)
                problem = await response.Content.ReadFromJsonAsync(AppJsonContext.Default.ProblemDetailsDto, ct).ConfigureAwait(false);
        }
        catch (JsonException) { /* not ProblemDetails - fall back to status text */ }
        catch (NotSupportedException) { /* non-JSON content type */ }

        var kind = status switch
        {
            401 => ApiErrorKind.Unauthorized,
            403 => ApiErrorKind.Forbidden,
            404 => ApiErrorKind.NotFound,
            409 => ApiErrorKind.Conflict,
            400 or 422 => ApiErrorKind.Validation,
            >= 500 => ApiErrorKind.Server,
            _ => ApiErrorKind.Unknown,
        };

        var message = problem?.Detail ?? problem?.Title ?? kind switch
        {
            ApiErrorKind.Unauthorized => "Your session has expired. Please sign in again.",
            ApiErrorKind.Forbidden => "You don't have permission to do that.",
            ApiErrorKind.NotFound => "We couldn't find what you were looking for.",
            ApiErrorKind.Server => "Something went wrong on our side. Please try again.",
            _ => "Something went wrong. Please try again.",
        };

        return new ApiError(kind, message, status, problem?.Errors);
    }
}

/// <summary>Shape of ASP.NET Core <c>ValidationProblemDetails</c>.</summary>
public sealed record ProblemDetailsDto(
    string? Type,
    string? Title,
    int? Status,
    string? Detail,
    Dictionary<string, string[]>? Errors);
