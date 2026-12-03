namespace AppTemplate.Core.Config;

/// <summary>
/// Which template release this code base started from. Apps keep this value as-is after
/// <c>scripts/new-app.ps1</c>, so they can later diff against newer template releases
/// (tags <c>vX.Y.Z</c>, see CHANGELOG.md). Bump it in the template on every release.
/// </summary>
public static class TemplateInfo
{
    public const string TemplateVersion = "1.0.0";
}
