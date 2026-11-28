using AppTemplate.Common;

namespace AppTemplate.Features.Home;

public partial class HomePage : BasePage
{
    public HomePage(HomeViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }
}
