using System.ComponentModel;
using AppTemplate.Common;
using AppTemplate.Components.Atoms.Iconography;
using AppTemplate.Components.Molecules.Cards;
using AppTemplate.Core.Auth;
using AppTemplate.Core.Features.Home;
using AppTemplate.Core.Network;
using AppTemplate.Core.Resources;
using AppTemplate.Services;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace AppTemplate.Features.Home;

/// <summary>Display model for one stat tile (DTO -> UI mapping happens in the ViewModel).</summary>
public sealed record StatTile(string Title, string Value, string Icon, string? Trend, StatTrend Direction);

/// <summary>Display model for one activity row.</summary>
public sealed record ActivityRow(string Id, string Title, string Subtitle, string Icon, string When);

/// <summary>
/// Home dashboard. The DATA lives in <see cref="HomeFacade"/> (singleton, cached); this ViewModel maps it
/// to display models and handles refresh/retry. Notice there is no HTTP and no styling here.
/// </summary>
public sealed partial class HomeViewModel(HomeFacade home, SessionStore session, IToastService toast, IConnectivityService connectivity) : ViewModelBase
{
    /// <summary>Bound directly from XAML: Home.State, Home.ErrorMessage.</summary>
    public HomeFacade Home { get; } = home;

    public string Greeting => session.CurrentUser is { } user ? string.Format(Strings.Home_Greeting, user.FirstName) : Strings.Home_Welcome;

    [ObservableProperty]
    public partial IReadOnlyList<StatTile> Stats { get; private set; } = [];

    [ObservableProperty]
    public partial IReadOnlyList<ActivityRow> Activity { get; private set; } = [];

    [ObservableProperty]
    public partial bool IsRefreshing { get; set; }

    /// <summary>Drives the OfflineBanner. Cached data stays visible while offline (HomeFacade).</summary>
    [ObservableProperty]
    public partial bool IsOffline { get; private set; }

    public override async Task OnAppearingAsync()
    {
        // Subscribe while visible, unsubscribe when hidden: a singleton facade must never
        // keep a page's ViewModel alive (classic MAUI memory leak).
        Home.PropertyChanged += OnHomeChanged;
        connectivity.Changed += OnConnectivityChanged;
        IsOffline = !connectivity.IsOnline;
        OnPropertyChanged(nameof(Greeting));
        Map();
        await Home.LoadAsync(); // no-op when the cache is fresh
    }

    public override void OnDisappearing()
    {
        Home.PropertyChanged -= OnHomeChanged;
        connectivity.Changed -= OnConnectivityChanged;
    }

    private void OnConnectivityChanged(object? sender, bool isOnline) => IsOffline = !isOnline;

    [RelayCommand]
    private async Task RefreshAsync()
    {
        try { await Home.LoadAsync(force: true); }
        finally { IsRefreshing = false; }
    }

    [RelayCommand]
    private Task RetryAsync() => Home.LoadAsync(force: true);

    [RelayCommand]
    private Task OpenActivityAsync(ActivityRow row) => toast.ShowAsync($"Open \"{row.Title}\" - add a details page (docs/guide.md)");

    [RelayCommand]
    private Task ShowNotificationsAsync() => toast.ShowAsync(Strings.Home_NoNotifications);

    private void OnHomeChanged(object? sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName == nameof(HomeFacade.Summary)) Map();
    }

    private void Map()
    {
        var summary = Home.Summary;
        if (summary is null) return;

        Stats = summary.Stats.Select(s => new StatTile(
            s.Title, s.Value, StatIcon(s.Key), s.Trend,
            s.Direction switch { TrendDirection.Up => StatTrend.Up, TrendDirection.Down => StatTrend.Down, _ => StatTrend.Neutral }))
            .ToList();

        Activity = summary.RecentActivity.Select(a => new ActivityRow(a.Id, a.Title, a.Subtitle, ActivityIcon(a.Kind), a.When)).ToList();
    }

    private static string StatIcon(string key) => key switch
    {
        "balance" => Icons.Wallet,
        "orders" => Icons.ShoppingBag,
        "customers" => Icons.Users,
        _ => Icons.Activity,
    };

    private static string ActivityIcon(string kind) => kind switch
    {
        "order" => Icons.ShoppingBag,
        "payment" => Icons.Wallet,
        "customer" => Icons.UserPlus,
        "review" => Icons.Star,
        "report" => Icons.FileText,
        _ => Icons.Bell,
    };
}
