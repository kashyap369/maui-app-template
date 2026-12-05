using AppTemplate.Common;
using AppTemplate.Services;
using CommunityToolkit.Mvvm.Input;

namespace AppTemplate.Features.Admin;

/// <summary>Admin home: opens the admin-only audit log (a pushed page).</summary>
public sealed partial class AdminDashboardViewModel(INavigationService navigation) : ViewModelBase
{
    [RelayCommand]
    private Task OpenAuditLogAsync() => navigation.GoToAsync(Routes.AdminAuditLog);
}
