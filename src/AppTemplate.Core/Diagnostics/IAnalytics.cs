namespace AppTemplate.Core.Diagnostics;

/// <summary>
/// Product analytics behind one interface. The template ships <c>DebugAnalytics</c> (writes to the log, sends nothing).
/// For Firebase / App Center successor / Mixpanel / PostHog: implement this over the SDK and change ONE registration in
/// <c>MauiProgram.AddPlatform</c>.
/// <para>
/// Privacy: event names and property values must never contain personal data (emails, names, free text the user typed).
/// Honor the user's consent: implementations should drop events while <see cref="IsEnabled"/> is false.
/// </para>
/// </summary>
public interface IAnalytics
{
    /// <summary>Consent switch. False = record nothing.</summary>
    bool IsEnabled { get; set; }

    /// <summary>A screen was shown. Called automatically by <c>BasePage</c>.</summary>
    void Screen(string name);

    /// <summary>Something happened. Use names from <see cref="AnalyticsEvents"/> (snake_case, past tense).</summary>
    void Track(string eventName, IReadOnlyDictionary<string, string>? properties = null);
}

/// <summary>Event names in one place, so dashboards don't break on a typo. Add yours here.</summary>
public static class AnalyticsEvents
{
    public const string LoginSucceeded = "login_succeeded";
    public const string LoginFailed = "login_failed";
    public const string SignedOut = "signed_out";
    public const string ThemeChanged = "theme_changed";
    public const string LanguageChanged = "language_changed";
}

/// <summary>Keeps every call in memory. For tests.</summary>
public sealed class RecordingAnalytics : IAnalytics
{
    private readonly List<string> _screens = [];
    private readonly List<(string Name, IReadOnlyDictionary<string, string>? Properties)> _events = [];

    public bool IsEnabled { get; set; } = true;
    public IReadOnlyList<string> Screens => _screens;
    public IReadOnlyList<(string Name, IReadOnlyDictionary<string, string>? Properties)> Events => _events;

    public void Screen(string name)
    {
        if (IsEnabled) _screens.Add(name);
    }

    public void Track(string eventName, IReadOnlyDictionary<string, string>? properties = null)
    {
        if (IsEnabled) _events.Add((eventName, properties));
    }
}
