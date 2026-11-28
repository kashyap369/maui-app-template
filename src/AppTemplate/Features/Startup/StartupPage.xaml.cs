using AppTemplate.Common;

namespace AppTemplate.Features.Startup;

public partial class StartupPage : BasePage
{
    public StartupPage(StartupViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }
}
