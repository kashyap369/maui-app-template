namespace AppTemplate.Core.Api;

/// <summary>
/// Every backend route in one place, relative to <c>AppSettings.ApiBaseUrl</c>.
/// When the API changes a route, this is the only file that changes.
/// </summary>
public static class ApiEndpoints
{
    public static class Auth
    {
        public const string Login = "auth/login";
        public const string Register = "auth/register";
        public const string Refresh = "auth/refresh";
        public const string Me = "auth/me";
    }

    public static class Dashboard
    {
        public const string Summary = "dashboard/summary";
    }

    // [scaffold] new-feature.ps1 adds endpoint classes above this line.
}
