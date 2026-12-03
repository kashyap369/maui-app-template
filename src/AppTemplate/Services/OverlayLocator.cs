using AppTemplate.Layouts;

namespace AppTemplate.Services;

/// <summary>Finds the <see cref="IOverlayHost"/> (ScreenLayout / AuthLayout) of the page on screen, if any.</summary>
internal static class OverlayLocator
{
    public static IOverlayHost? Current()
    {
        var page = Shell.Current?.CurrentPage ?? Application.Current?.Windows.FirstOrDefault()?.Page;
        return page switch
        {
            null => null,
            ContentPage { Content: IOverlayHost direct } => direct,
            _ => page.GetVisualTreeDescendants().OfType<IOverlayHost>().FirstOrDefault(),
        };
    }
}
