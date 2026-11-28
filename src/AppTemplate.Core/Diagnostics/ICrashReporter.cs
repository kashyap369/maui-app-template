namespace AppTemplate.Core.Diagnostics;

/// <summary>
/// Where crashes and handled-but-unexpected exceptions go. The template ships a local implementation
/// (<c>LocalCrashReporter</c>: crash.log + ILogger). To use Sentry / Application Insights / Firebase Crashlytics,
/// implement this interface over that SDK and change ONE registration in <c>MauiProgram.AddPlatform</c>.
/// <para>Never put tokens, passwords or other personal data into <c>context</c>.</para>
/// </summary>
public interface ICrashReporter
{
    /// <param name="source">Where it was caught, e.g. "Unhandled", "UnobservedTask", "HomeFacade.Load".</param>
    /// <param name="isFatal">True when the app is about to die (unhandled exception).</param>
    void Report(Exception exception, string source, bool isFatal = false, IReadOnlyDictionary<string, string>? context = null);

    /// <summary>Tags later reports with the signed-in user's id (null on sign-out). Ids only, never emails.</summary>
    void SetUser(string? userId);
}

/// <summary>Collects reports in memory. For tests.</summary>
public sealed class RecordingCrashReporter : ICrashReporter
{
    private readonly List<(Exception Exception, string Source, bool IsFatal)> _reports = [];

    public IReadOnlyList<(Exception Exception, string Source, bool IsFatal)> Reports => _reports;
    public string? UserId { get; private set; }

    public void Report(Exception exception, string source, bool isFatal = false, IReadOnlyDictionary<string, string>? context = null) =>
        _reports.Add((exception, source, isFatal));

    public void SetUser(string? userId) => UserId = userId;
}
