using System.Text.Json;
using System.Text.Json.Serialization;
using AppTemplate.Core.Features.Auth;
using AppTemplate.Core.Features.Home;

namespace AppTemplate.Core.Api;

/// <summary>
/// Source-generated JSON metadata. Add one [JsonSerializable] line per request/response DTO.
/// Faster startup, less allocation and no trimming surprises on iOS/Android release builds.
/// </summary>
[JsonSourceGenerationOptions(JsonSerializerDefaults.Web)]
[JsonSerializable(typeof(ProblemDetailsDto))]
[JsonSerializable(typeof(LoginRequest))]
[JsonSerializable(typeof(RegisterRequest))]
[JsonSerializable(typeof(AuthResponse))]
[JsonSerializable(typeof(RefreshRequest))]
[JsonSerializable(typeof(AuthTokens))]
[JsonSerializable(typeof(UserProfile))]
[JsonSerializable(typeof(DashboardSummary))]
[JsonSerializable(typeof(List<AppTemplate.Core.Features.Learn.TodoItem>))]
// [scaffold] new-feature.ps1 adds [JsonSerializable] lines above this line.
public partial class AppJsonContext : JsonSerializerContext;
