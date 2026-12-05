using AppTemplate.Common;

namespace AppTemplate.Features.Public;

public partial class LandingPage : BasePage
{
    public LandingPage(LandingViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }
}
