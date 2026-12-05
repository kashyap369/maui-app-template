using AppTemplate.Common;
using AppTemplate.Core.Auth;
using AppTemplate.Core.Resources;
using AppTemplate.Services;
using CommunityToolkit.Mvvm.Input;

namespace AppTemplate.Features.Public;

/// <summary>A signed-in-only action reached from a public page. Demo: a real one would call a facade.</summary>
public sealed partial class RequestQuoteViewModel(SessionStore session, INavigationService navigation, IToastService toast) : ViewModelBase
{
    public string Message => string.Format(Strings.Quote_Message, session.CurrentUser?.DisplayName);

    [RelayCommand]
    private async Task SendAsync()
    {
        await toast.ShowAsync(Strings.Quote_Sent);
        await navigation.GoBackAsync();
    }
}
