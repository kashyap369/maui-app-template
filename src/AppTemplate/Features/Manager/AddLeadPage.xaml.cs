using AppTemplate.Common;

namespace AppTemplate.Features.Manager;

public partial class AddLeadPage : BasePage
{
    public AddLeadPage(AddLeadViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }
}
