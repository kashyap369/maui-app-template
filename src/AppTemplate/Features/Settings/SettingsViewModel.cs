using AppTemplate.Animations;
using AppTemplate.Common;
using AppTemplate.Core.Auth;
using AppTemplate.Core.Features.Auth;
using AppTemplate.Services;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace AppTemplate.Features.Settings;

public sealed partial class SettingsViewModel(
    ThemeService theme, SessionStore session, AuthFacade auth, IDialogService dialogs, IToastService toast) : ViewModelBase
{
    public IReadOnlyList<string> ThemeOptions { get; } = ["System", "Light", "Dark"];

    public SessionStore Session { get; } = session;

    public string Version => $"Version {AppInfo.Current.VersionString} ({AppInfo.Current.BuildString})";

    public string Platform => $"{DeviceInfo.Current.Platform} {DeviceInfo.Current.VersionString}";

    [ObservableProperty]
    public partial int ThemeIndex { get; set; } = (int)theme.Mode;

    [ObservableProperty]
    public partial bool ReduceMotion { get; set; } = !Motion.IsEnabled;

    [ObservableProperty]
    public partial bool NotificationsEnabled { get; set; } = true;

    partial void OnThemeIndexChanged(int value) => theme.SetMode((ThemeMode)value);

    partial void OnReduceMotionChanged(bool value) => Motion.IsEnabled = !value;

    [RelayCommand]
    private Task EditProfileAsync() => toast.ShowAsync("Add a profile page in Features/Profile (docs/guide.md)");

    [RelayCommand]
    private async Task SignOutAsync()
    {
        var confirmed = await dialogs.ConfirmAsync("Sign out", "Are you sure you want to sign out?", "Sign out", "Cancel");
        if (confirmed) await auth.SignOutAsync(); // SessionStore.Ended -> App navigates to login
    }
}
