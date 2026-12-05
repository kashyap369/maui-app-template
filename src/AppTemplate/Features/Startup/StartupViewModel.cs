using AppTemplate.Areas;
using AppTemplate.Common;
using AppTemplate.Core.Features.Auth;
using AppTemplate.Services;

namespace AppTemplate.Features.Startup;

/// <summary>Decides where the app starts: the user's area when a session can be restored, the public landing page otherwise.</summary>
public sealed partial class StartupViewModel(AuthFacade auth, INavigationService navigation, IAreaNavigator areas, DeepLinkService deepLinks) : ViewModelBase
{
    private bool _started;

    public override async Task OnAppearingAsync()
    {
        if (_started) return;
        _started = true;

        var restored = await auth.TryRestoreSessionAsync();
        if (restored) await areas.EnterAsync();               // another Shell: the user's area
        else await navigation.GoToRootAsync(Routes.Landing);  // same (public) Shell
        await deepLinks.MarkReadyAsync(); // a link that launched the app opens now (or after sign-in)
    }
}
