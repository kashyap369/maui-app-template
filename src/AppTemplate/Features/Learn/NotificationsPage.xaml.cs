using AppTemplate.Common;

namespace AppTemplate.Features.Learn;

public partial class NotificationsPage : BasePage
{
    public NotificationsPage(NotificationsViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }
}
