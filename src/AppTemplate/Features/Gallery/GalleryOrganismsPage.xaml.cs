using AppTemplate.Common;

namespace AppTemplate.Features.Gallery;

public partial class GalleryOrganismsPage : BasePage
{
    public GalleryOrganismsPage(GalleryViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }
}
