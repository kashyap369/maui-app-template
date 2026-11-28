using System.Diagnostics;

namespace AppTemplate.Services;

/// <summary>
/// Last-resort error capture: writes unhandled exceptions to {AppDataDirectory}/logs/crash.log
/// and the debug output. Replace or extend with Sentry / App Center / Application Insights for production.
/// </summary>
public static class CrashLogger
{
    public static string LogPath => Path.Combine(FileSystem.Current.AppDataDirectory, "logs", "crash.log");

    public static void Register()
    {
        AppDomain.CurrentDomain.UnhandledException += (_, e) => Write("Unhandled", e.ExceptionObject as Exception);
        TaskScheduler.UnobservedTaskException += (_, e) =>
        {
            Write("UnobservedTask", e.Exception);
            e.SetObserved();
        };
    }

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
