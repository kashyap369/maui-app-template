using AppTemplate.Common;
using AppTemplate.Services;
using CommunityToolkit.Mvvm.Input;

namespace AppTemplate.Features.Public;

/// <summary>The public landing page. Request-a-quote just navigates: the route guard asks guests to sign in first.</summary>
public sealed partial class LandingViewModel(INavigationService navigation) : ViewModelBase
{
    [RelayCommand]
    private Task SignInAsync() => navigation.GoToRootAsync(Routes.Login);

    [RelayCommand]
    private Task RegisterAsync() => navigation.GoToRootAsync(Routes.Register);

    // No "is signed in?" check here: AppAreas marks request-quote as Access.SignedIn, and the guard does the rest.
    [RelayCommand]
    private Task RequestQuoteAsync() => navigation.GoToAsync(Routes.RequestQuote);
}
