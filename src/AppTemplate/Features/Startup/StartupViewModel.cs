using AppTemplate.Common;
using AppTemplate.Core.Features.Auth;
using AppTemplate.Services;

namespace AppTemplate.Features.Startup;

/// <summary>Decides where the app starts: main tabs when a session can be restored, login otherwise.</summary>
public sealed partial class StartupViewModel(AuthFacade auth, INavigationService navigation, DeepLinkService deepLinks) : ViewModelBase
{
    private bool _started;

    public override async Task OnAppearingAsync()
    {
        if (_started) return;
        _started = true;

        var restored = await auth.TryRestoreSessionAsync();
        await navigation.GoToRootAsync(restored ? Routes.Main : Routes.Login);
        await deepLinks.MarkReadyAsync(); // a link that launched the app opens now (or after sign-in)
    }
}
