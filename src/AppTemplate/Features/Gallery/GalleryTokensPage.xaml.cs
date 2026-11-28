using AppTemplate.Animations;
using AppTemplate.Common;

namespace AppTemplate.Features.Gallery;

public partial class GalleryTokensPage : BasePage
{
    public GalleryTokensPage(GalleryViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }

    // Animation demos are pure view concerns, so they live in code-behind (allowed).
    private async void OnShake(object? sender, EventArgs e) => await AnimationTarget.ShakeAsync();
    private async void OnPulse(object? sender, EventArgs e) => await AnimationTarget.PulseAsync();
    private async void OnPop(object? sender, EventArgs e) => await AnimationTarget.PopInAsync();
    private async void OnFade(object? sender, EventArgs e) => await AnimationTarget.FadeInUpAsync();
}
