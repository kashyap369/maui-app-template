using AppTemplate.Common;

namespace AppTemplate.Features.Gallery;

public partial class GalleryMoleculesPage : BasePage
{
    public GalleryMoleculesPage(GalleryViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }
}
