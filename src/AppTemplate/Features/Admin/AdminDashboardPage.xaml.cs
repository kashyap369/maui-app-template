using AppTemplate.Common;

namespace AppTemplate.Features.Admin;

public partial class AdminDashboardPage : BasePage
{
    public AdminDashboardPage(AdminDashboardViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }
}
