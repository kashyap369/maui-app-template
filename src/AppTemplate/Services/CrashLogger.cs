using System.Diagnostics;
using AppTemplate.Core.Diagnostics;

namespace AppTemplate.Services;

/// <summary>
/// Last-resort error capture. <see cref="Register"/> runs first thing in <c>MauiProgram</c> (before DI exists) and hooks
/// the global unhandled-exception events. Once the app is built, <see cref="Attach"/> hands it the DI-registered
/// <see cref="ICrashReporter"/>, so crashes reach Sentry / App Insights / … when one is plugged in.
/// Until then (a crash during startup) entries go straight to {AppDataDirectory}/logs/crash.log.
/// </summary>
public static class CrashLogger
{
    private static ICrashReporter? _reporter;

    public static string LogPath => Path.Combine(FileSystem.Current.AppDataDirectory, "logs", "crash.log");

    public static void Register()
    {
        AppDomain.CurrentDomain.UnhandledException += (_, e) => Report("Unhandled", e.ExceptionObject as Exception, isFatal: e.IsTerminating);
        TaskScheduler.UnobservedTaskException += (_, e) =>
        {
            Report("UnobservedTask", e.Exception, isFatal: false);
            e.SetObserved();
        };
    }

    /// <summary>Route global crashes to the app's reporter from now on.</summary>
    public static void Attach(ICrashReporter reporter) => _reporter = reporter;

    /// <summary>Entry point for platform hooks (e.g. WinUI <c>UnhandledException</c>).</summary>
    public static void Report(string source, Exception? exception, bool isFatal)
    {
        if (exception is null) return;
        try
        {
            if (_reporter is not null) _reporter.Report(exception, source, isFatal);
            else Write(source, exception);
        }
        catch (Exception reporterFailure)
        {
            // A broken reporter must not hide the original crash.
            Write(source, exception);
            Write("CrashReporter", reporterFailure);
        }
    }

    /// <summary>Appends to crash.log and the debug output. Never throws.</summary>
    public static void Write(string source, Exception? exception)
    {
        if (exception is null) return;
        var entry = $"[{DateTimeOffset.Now:O}] {source}: {exception}{Environment.NewLine}";
        Debug.WriteLine(entry);
        try
        {
            Directory.CreateDirectory(Path.GetDirectoryName(LogPath)!);
            File.AppendAllText(LogPath, entry);
        }
        catch
        {
            // logging must never crash the app
        }
    }
}
