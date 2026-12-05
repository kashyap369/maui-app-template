using AppTemplate.Common;

namespace AppTemplate.Features.Auth;

public partial class RegisterPage : BasePage
{
    public RegisterPage(RegisterViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }
}
