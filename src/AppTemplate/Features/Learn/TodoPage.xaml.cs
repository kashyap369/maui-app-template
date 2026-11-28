using AppTemplate.Common;

namespace AppTemplate.Features.Learn;

public partial class TodoPage : BasePage
{
    public TodoPage(TodoViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }
}
