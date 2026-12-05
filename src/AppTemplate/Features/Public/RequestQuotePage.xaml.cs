using AppTemplate.Common;

namespace AppTemplate.Features.Public;

public partial class RequestQuotePage : BasePage
{
    public RequestQuotePage(RequestQuoteViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }
}
