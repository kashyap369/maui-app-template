using AppTemplate.Common;

namespace AppTemplate.Features.Manager;

public partial class ManagerDashboardPage : BasePage
{
    public ManagerDashboardPage(ManagerDashboardViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }
}
