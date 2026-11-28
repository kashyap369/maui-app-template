using AppTemplate.Core.Diagnostics;
using Microsoft.Extensions.Logging;

namespace AppTemplate.Services;

/// <summary>
/// Default <see cref="ICrashReporter"/>: crash.log on the device + an ILogger error entry. No network, no SDK.
/// <para>
/// Production swap (one line in <c>MauiProgram.AddPlatform</c>): write <c>SentryCrashReporter : ICrashReporter</c>
/// that calls <c>SentrySdk.CaptureException</c> / <c>SentrySdk.ConfigureScope(s =&gt; s.User = …)</c>, and register it
/// instead of this class. Same shape for Application Insights (<c>TelemetryClient.TrackException</c>) or Crashlytics.
/// </para>
/// </summary>
public sealed class LocalCrashReporter(ILogger<LocalCrashReporter> log) : ICrashReporter
{
    private string? _userId;

    public void Report(Exception exception, string source, bool isFatal = false, IReadOnlyDictionary<string, string>? context = null)
    {
        var tag = _userId is null ? source : $"{source} (user {_userId})";
        CrashLogger.Write(isFatal ? $"FATAL {tag}" : tag, exception);
        log.LogError(exception, "{Source} (fatal: {IsFatal}) {Context}", source, isFatal,
            context is null ? "" : string.Join(", ", context.Select(kv => $"{kv.Key}={kv.Value}")));
    }

    public void SetUser(string? userId) => _userId = userId;
}
