using AppTemplate.Components.Atoms.Iconography;
using AppTemplate.Components.Molecules.Cards;
using AppTemplate.Core.Api;
using AppTemplate.Core.Auth;
using AppTemplate.Core.Common;
using AppTemplate.Core.Config;
using AppTemplate.Core.Diagnostics;
using AppTemplate.Core.Features.Auth;
using AppTemplate.Core.Features.Home;
using AppTemplate.Core.Resources;
using AppTemplate.Features.Auth;
using AppTemplate.Features.Home;
using AppTemplate.Services;
using Microsoft.Extensions.Logging.Abstractions;

namespace AppTemplate.Tests;

// ViewModels with fakes for every service: no device, no Shell, no network. The real Core facades are used,
// so these tests also prove the ViewModel <-> facade contract.
public class LoginViewModelTests
{
    private readonly FakeNavigation _navigation = new();
    private readonly FakeAreas _areas = new();
    private readonly RecordingAnalytics _analytics = new();
    private readonly SessionStore _session = new(new InMemoryTokenStore());
    private readonly LoginViewModel _vm;

    public LoginViewModelTests()
    {
        var settings = new AppSettings { ApiBaseUrl = "https://api.example.com" };
        _vm = new LoginViewModel(new AuthFacade(new FakeAuthRepository(), _session), _navigation, _areas, new FakeDialogs(),
            _analytics, new DeepLinkService(settings, _session, NullLogger<DeepLinkService>.Instance));
    }

    [Fact]
    public async Task Empty_form_shows_field_errors_and_signs_nobody_in()
    {
        await _vm.LoginCommand.ExecuteAsync(null);

        Assert.NotNull(_vm.EmailError);
        Assert.NotNull(_vm.PasswordError);
        Assert.Empty(_navigation.Visited);
        Assert.False(_session.IsAuthenticated);
    }

    [Fact]
    public async Task Editing_a_field_clears_its_error()
    {
        _vm.Email = "not-an-email";
        await _vm.LoginCommand.ExecuteAsync(null);
        Assert.NotNull(_vm.EmailError);

        _vm.Email = "alex@example.com";

        Assert.Null(_vm.EmailError);
    }

    [Fact]
    public async Task Wrong_password_shows_a_form_error_and_tracks_only_the_error_kind()
    {
        _vm.Email = "alex@example.com";
        _vm.Password = "wrong";            // FakeAuthRepository rejects this one

        await _vm.LoginCommand.ExecuteAsync(null);

        Assert.NotNull(_vm.FormError);
        Assert.Empty(_navigation.Visited);
        Assert.False(_vm.IsBusy);
        var failed = Assert.Single(_analytics.Events, e => e.Name == AnalyticsEvents.LoginFailed);
        Assert.DoesNotContain("alex@example.com", failed.Properties!.Values); // no personal data in analytics
    }

    [Fact]
    public async Task Valid_sign_in_enters_the_users_area_and_forgets_the_password()
    {
        _vm.Email = "alex@example.com";
        _vm.Password = "secret";

        await _vm.LoginCommand.ExecuteAsync(null);

        Assert.Equal(["enter"], _areas.Calls); // AreaRouter picks the area by role
        Assert.Empty(_navigation.Visited);
        Assert.True(_session.IsAuthenticated);
        Assert.Equal(string.Empty, _vm.Password);
        Assert.Contains(_analytics.Events, e => e.Name == AnalyticsEvents.LoginSucceeded);
    }
}

public class HomeViewModelTests
{
    private readonly FakeConnectivity _connectivity = new();
    private readonly FakeToasts _toasts = new();
    private readonly StubHomeRepository _repository = new();
    private readonly HomeViewModel _vm;

    public HomeViewModelTests()
    {
        var facade = new HomeFacade(_repository, new AppSettings { ApiBaseUrl = "https://api.example.com" },
            TimeProvider.System, _connectivity);
        _vm = new HomeViewModel(facade, new SessionStore(new InMemoryTokenStore()), _toasts, _connectivity);
    }

    [Fact]
    public async Task Appearing_loads_the_dashboard_and_maps_it_to_display_models()
    {
        await _vm.OnAppearingAsync();

        Assert.Equal(ScreenState.Content, _vm.Home.State);
        var balance = _vm.Stats[0];
        Assert.Equal(Icons.Wallet, balance.Icon);
        Assert.Equal(StatTrend.Up, balance.Direction);
        Assert.Equal(StatTrend.Neutral, _vm.Stats[1].Direction);
        Assert.Equal(Icons.ShoppingBag, Assert.Single(_vm.Activity).Icon);
    }

    [Fact]
    public async Task Pull_to_refresh_reloads_and_always_stops_the_spinner()
    {
        await _vm.OnAppearingAsync();
        _vm.IsRefreshing = true;

        await _vm.RefreshCommand.ExecuteAsync(null);

        Assert.Equal(2, _repository.Calls);
        Assert.False(_vm.IsRefreshing);
    }

    [Fact]
    public async Task Offline_banner_follows_connectivity_only_while_the_page_is_visible()
    {
        await _vm.OnAppearingAsync();
        _connectivity.Set(false);
        Assert.True(_vm.IsOffline);

        _vm.OnDisappearing();                // unsubscribed: a hidden page must not be kept alive by events
        _connectivity.Set(true);
        Assert.True(_vm.IsOffline);
    }

    [Fact]
    public async Task Signed_out_greeting_uses_the_welcome_text()
    {
        await _vm.OnAppearingAsync();

        Assert.Equal(Strings.Home_Welcome, _vm.Greeting);
    }

    private sealed class StubHomeRepository : IHomeRepository
    {
        public int Calls { get; private set; }

        public Task<ApiResult<DashboardSummary>> GetSummaryAsync(CancellationToken ct = default)
        {
            Calls++;
            return Task.FromResult(ApiResult<DashboardSummary>.Ok(new DashboardSummary(
                [new("balance", "Balance", "$12,480", "+4.2%", TrendDirection.Up), new("visits", "Visits", "87")],
                [new("a1", "order", "New order #1042", "Jamie Fox", DateTimeOffset.Now.AddMinutes(-4))])));
        }
    }
}
