using System.Net;
using System.Text;
using AppTemplate.Core.Api;
using AppTemplate.Core.Features.Auth;

namespace AppTemplate.Core.Tests;

public class ApiClientTests
{
    private static ApiClient Create(HttpStatusCode status, string? json = null) =>
        new(new HttpClient(new StubHandler(_ => new HttpResponseMessage(status)
        {
            Content = json is null ? new StringContent(string.Empty) : new StringContent(json, Encoding.UTF8, "application/json"),
        }))
        { BaseAddress = new Uri("https://api.test/") });

    [Fact]
    public async Task Success_deserializes_camelCase_body()
    {
        var api = Create(HttpStatusCode.OK, """{"id":"1","email":"a@b.co","displayName":"Alex Morgan"}""");

        var result = await api.GetAsync<UserProfile>("me");

        Assert.True(result.IsSuccess);
        Assert.Equal("Alex Morgan", result.Data!.DisplayName);
        Assert.Equal("Alex", result.Data.FirstName);
    }

    [Fact]
    public async Task ProblemDetails_maps_to_validation_error_with_field_messages()
    {
        var api = Create(HttpStatusCode.BadRequest,
            """{"title":"One or more validation errors occurred.","status":400,"errors":{"Email":["Email is already taken."]}}""");

        var result = await api.PostAsync<LoginRequest, AuthResponse>("auth/login", new("a@b.co", "x"));

        Assert.False(result.IsSuccess);
        Assert.Equal(ApiErrorKind.Validation, result.Error!.Kind);
        Assert.Equal("Email is already taken.", result.Error.For("email")); // case-insensitive
    }

    [Theory]
    [InlineData(HttpStatusCode.Unauthorized, ApiErrorKind.Unauthorized)]
    [InlineData(HttpStatusCode.Forbidden, ApiErrorKind.Forbidden)]
    [InlineData(HttpStatusCode.NotFound, ApiErrorKind.NotFound)]
    [InlineData(HttpStatusCode.Conflict, ApiErrorKind.Conflict)]
    [InlineData(HttpStatusCode.InternalServerError, ApiErrorKind.Server)]
    public async Task Status_codes_map_to_error_kinds(HttpStatusCode status, ApiErrorKind expected)
    {
        var result = await Create(status).GetAsync<UserProfile>("x");

        Assert.Equal(expected, result.Error!.Kind);
        Assert.False(string.IsNullOrWhiteSpace(result.Error.Message));
    }

    [Fact]
    public async Task Network_failure_becomes_network_error()
    {
        var api = new ApiClient(new HttpClient(new StubHandler(_ => throw new HttpRequestException("offline")))
        { BaseAddress = new Uri("https://api.test/") });

        var result = await api.GetAsync<UserProfile>("x");

        Assert.Equal(ApiErrorKind.Network, result.Error!.Kind);
    }

    [Fact]
    public async Task Caller_cancellation_becomes_cancelled_error()
    {
        using var cts = new CancellationTokenSource();
        cts.Cancel();

        var result = await Create(HttpStatusCode.OK, "{}").GetAsync<UserProfile>("x", cts.Token);

        Assert.Equal(ApiErrorKind.Cancelled, result.Error!.Kind);
    }

    // Trim safety: no reflection fallback, so a DTO missing from AppJsonContext fails in every build, not only in a trimmed Release.
    [Fact]
    public async Task Unregistered_dto_throws_instead_of_falling_back_to_reflection()
    {
        await Assert.ThrowsAsync<NotSupportedException>(() =>
            Create(HttpStatusCode.OK, """{"name":"x"}""").GetAsync<NotRegisteredDto>("x"));
    }

    private sealed record NotRegisteredDto(string Name);

    private sealed class StubHandler(Func<HttpRequestMessage, HttpResponseMessage> respond) : HttpMessageHandler
    {
        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken ct)
        {
            ct.ThrowIfCancellationRequested();
            return Task.FromResult(respond(request));
        }
    }
}
