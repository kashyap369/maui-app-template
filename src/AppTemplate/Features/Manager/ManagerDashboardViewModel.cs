using AppTemplate.Common;
using AppTemplate.Services;
using CommunityToolkit.Mvvm.Input;

namespace AppTemplate.Features.Manager;

/// <summary>Manager home. The one command demonstrates the route guard: a manager may not open an admin page.</summary>
public sealed partial class ManagerDashboardViewModel(INavigationService navigation) : ViewModelBase
{
    [RelayCommand]
    private Task TryAdminPageAsync() => navigation.GoToAsync(Routes.AdminAuditLog); // guard → Forbidden page
}
