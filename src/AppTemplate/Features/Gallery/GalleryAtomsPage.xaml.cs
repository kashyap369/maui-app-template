using AppTemplate.Common;

namespace AppTemplate.Features.Gallery;

public partial class GalleryAtomsPage : BasePage
{
    public GalleryAtomsPage(GalleryViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }
}
