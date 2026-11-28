namespace AppTemplate.Core.Api;

/// <summary>What went wrong, in terms the UI can react to (not HTTP trivia).</summary>
public enum ApiErrorKind
{
    Network,      // no connection / DNS / TLS
    Timeout,      // request exceeded HttpClient.Timeout
    Cancelled,    // caller cancelled (page closed, new search typed)
    Unauthorized, // 401 - session is gone
    Forbidden,    // 403 - signed in but not allowed
    NotFound,     // 404
    Validation,   // 400 / 422 with field errors
    Conflict,     // 409
    Server,       // 5xx
    Unknown,
}

/// <summary>
/// A normalized API error. Built from ASP.NET Core ProblemDetails when the backend sends one,
/// so <see cref="FieldErrors"/> maps straight onto form fields.
/// </summary>
public sealed record ApiError(
    ApiErrorKind Kind,
    string Message,
    int? StatusCode = null,
    IReadOnlyDictionary<string, string[]>? FieldErrors = null)
{
    /// <summary>First error for a field (case-insensitive), or null. Use to fill a FormField's Error.</summary>
    public string? For(string field)
    {
        if (FieldErrors is null) return null;
        foreach (var (key, messages) in FieldErrors)
        {
            if (string.Equals(key, field, StringComparison.OrdinalIgnoreCase) && messages.Length > 0)
                return messages[0];
        }
        return null;
    }
}

/// <summary>
/// Every API call returns a result instead of throwing. Callers branch on <see cref="IsSuccess"/>;
/// exceptions are reserved for programmer errors.
/// </summary>
public sealed record ApiResult<T>
{
    public bool IsSuccess { get; private init; }
    public T? Data { get; private init; }
    public ApiError? Error { get; private init; }

    public static ApiResult<T> Ok(T data) => new() { IsSuccess = true, Data = data };
    public static ApiResult<T> Fail(ApiError error) => new() { IsSuccess = false, Error = error };
    public static ApiResult<T> Fail(ApiErrorKind kind, string message) => Fail(new ApiError(kind, message));
}

/// <summary>Use for endpoints with no response body (204 No Content).</summary>
public readonly record struct Unit
{
    public static readonly Unit Value = default;
}
