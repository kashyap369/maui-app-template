using AppTemplate.Common;

namespace AppTemplate.Features.Gallery;

public partial class GalleryPage : BasePage
{
    public GalleryPage(GalleryViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }
}
