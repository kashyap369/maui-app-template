namespace AppTemplate.Core.Features.Home;

public enum TrendDirection { Neutral, Up, Down }

public sealed record DashboardSummary(IReadOnlyList<StatItem> Stats, IReadOnlyList<ActivityItem> RecentActivity);

/// <param name="Key">Stable identifier from the API ("balance", "orders"...). The UI picks the icon from it:
/// icons are a presentation decision, never part of the API contract.</param>
public sealed record StatItem(string Key, string Title, string Value, string? Trend = null, TrendDirection Direction = TrendDirection.Neutral);

/// <param name="Kind">"order", "payment", "customer", "review", "report"... mapped to an icon by the UI.</param>
public sealed record ActivityItem(string Id, string Kind, string Title, string Subtitle, DateTimeOffset At)
{
    public string When
    {
        get
        {
            var span = DateTimeOffset.Now - At;
            if (span.TotalMinutes < 1) return "now";
            if (span.TotalHours < 1) return $"{(int)span.TotalMinutes}m";
            if (span.TotalDays < 1) return $"{(int)span.TotalHours}h";
            return $"{(int)span.TotalDays}d";
        }
    }
}
