using AppTemplate.Areas;
using AppTemplate.Common;
using CommunityToolkit.Mvvm.Input;

namespace AppTemplate.Features.Shared;

/// <summary>"No access": back to the home page of the area the user is in.</summary>
public sealed partial class ForbiddenViewModel(IAreaNavigator areas) : ViewModelBase
{
    [RelayCommand]
    private Task GoHomeAsync() => areas.GoHomeAsync();
}
