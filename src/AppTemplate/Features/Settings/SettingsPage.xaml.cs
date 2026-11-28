using AppTemplate.Common;

namespace AppTemplate.Features.Settings;

public partial class SettingsPage : BasePage
{
    public SettingsPage(SettingsViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }
}
