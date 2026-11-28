using AppTemplate.Common;

namespace AppTemplate.Features.Learn;

public partial class CounterPage : BasePage
{
    // The ViewModel comes from dependency injection (registered in MauiProgram.AddFeatures).
    public CounterPage(CounterViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }
}
