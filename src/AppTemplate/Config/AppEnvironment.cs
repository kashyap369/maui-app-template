using AppTemplate.Core.Config;

namespace AppTemplate.Config;

/// <summary>
/// Per-build configuration. Debug talks to your local API (or the mock); Release to production.
/// Android emulators reach your PC's localhost at 10.0.2.2, not localhost.
/// </summary>
public static class AppEnvironment
{
    public static AppSettings Create()
    {
#if DEBUG
        var host = DeviceInfo.Current.Platform == DevicePlatform.Android ? "10.0.2.2" : "localhost";
        return new AppSettings
        {
            ApiBaseUrl = $"http://{host}:5000/api/",
            UseMockApi = true, // flip to false once your backend is running
        };
#else
        return new AppSettings
        {
            ApiBaseUrl = "https://api.example.com/api/", // TODO: your production API
#if PERF_BASELINE
            UseMockApi = true, // -p:PerfBaseline=true: Release speed with demo data, for measuring (docs/performance.md)
#else
            UseMockApi = false,
#endif
        };
#endif
    }
}
