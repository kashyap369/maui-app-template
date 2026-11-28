using AppTemplate.Core.Diagnostics;
using Microsoft.Extensions.Logging;

namespace AppTemplate.Services;

/// <summary>
/// Default <see cref="IAnalytics"/>: logs screens and events (visible in the debugger output), sends nothing.
/// The consent flag is persisted, so a real provider swapped in later inherits the user's choice.
/// </summary>
public sealed class DebugAnalytics(IPreferences preferences, ILogger<DebugAnalytics> log) : IAnalytics
{
    private const string ConsentKey = "app.analytics.enabled";

    public bool IsEnabled
    {
        get => preferences.Get(ConsentKey, true);
        set => preferences.Set(ConsentKey, value);
    }

    public void Screen(string name)
    {
        if (IsEnabled) log.LogInformation("[analytics] screen {Screen}", name);
    }

    public void Track(string eventName, IReadOnlyDictionary<string, string>? properties = null)
    {
        if (!IsEnabled) return;
        log.LogInformation("[analytics] {Event} {Properties}", eventName,
            properties is null ? "" : string.Join(", ", properties.Select(p => $"{p.Key}={p.Value}")));
    }
}
