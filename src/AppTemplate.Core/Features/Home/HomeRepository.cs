using AppTemplate.Core.Api;

namespace AppTemplate.Core.Features.Home;

public interface IHomeRepository
{
    Task<ApiResult<DashboardSummary>> GetSummaryAsync(CancellationToken ct = default);
}

public sealed class HomeRepository(IApiClient api) : IHomeRepository
{
    public Task<ApiResult<DashboardSummary>> GetSummaryAsync(CancellationToken ct = default) =>
        api.GetAsync<DashboardSummary>(ApiEndpoints.Dashboard.Summary, ct);
}

public sealed class FakeHomeRepository : IHomeRepository
{
    public async Task<ApiResult<DashboardSummary>> GetSummaryAsync(CancellationToken ct = default)
    {
        await Task.Delay(900, ct).ConfigureAwait(false);
        var now = DateTimeOffset.Now;
        return ApiResult<DashboardSummary>.Ok(new DashboardSummary(
            Stats:
            [
                new("balance", "Balance", "$12,480", "+4.2%", TrendDirection.Up),
                new("orders", "Orders", "128", "+12", TrendDirection.Up),
                new("customers", "Customers", "1,024", "-1.1%", TrendDirection.Down),
                new("engagement", "Engagement", "87%"),
            ],
            RecentActivity:
            [
                new("a1", "order", "New order #1042", "Jamie Fox · 2 items", now.AddMinutes(-4)),
                new("a2", "payment", "Payment received", "$249.00 from Acme Inc.", now.AddMinutes(-38)),
                new("a3", "customer", "New customer", "Priya Shah signed up", now.AddHours(-3)),
                new("a4", "review", "Review posted", "5 stars on Starter plan", now.AddHours(-9)),
                new("a5", "report", "Report ready", "October summary", now.AddDays(-1)),
            ]));
    }
}
