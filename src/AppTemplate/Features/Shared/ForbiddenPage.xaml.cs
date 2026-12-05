using AppTemplate.Common;

namespace AppTemplate.Features.Shared;

public partial class ForbiddenPage : BasePage
{
    public ForbiddenPage(ForbiddenViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }
}
