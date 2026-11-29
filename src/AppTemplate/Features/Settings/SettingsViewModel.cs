using AppTemplate.Animations;
using AppTemplate.Common;
using AppTemplate.Core.Auth;
using AppTemplate.Core.Config;
using AppTemplate.Core.DeviceServices;
using AppTemplate.Core.Diagnostics;
using AppTemplate.Core.Features.Auth;
using AppTemplate.Core.Localization;
using AppTemplate.Core.Resources;
using AppTemplate.Services;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace AppTemplate.Features.Settings;

public sealed partial class SettingsViewModel(
    ThemeService theme, ILocalizationService localization, IAnalytics analytics,
    SessionStore session, AuthFacade auth, IDialogService dialogs, IToastService toast,
    IMediaService media, IPermissionService permissions, IShareService share, ILauncherService launcher,
    AppSettings settings) : ViewModelBase
{
    /// <summary>The photo picked in this session (demo: a real app uploads it and stores the URL on the profile).</summary>
    [ObservableProperty]
    public partial ImageSource? AvatarSource { get; private set; }

    public IReadOnlyList<string> ThemeOptions { get; } =
        [Strings.Settings_ThemeSystem, Strings.Settings_ThemeLight, Strings.Settings_ThemeDark];

    /// <summary>"System" + each supported language in its own name (so a user can always find theirs).</summary>
    public IReadOnlyList<string> LanguageOptions { get; } =
        [Strings.Settings_LanguageSystem, .. Languages.Supported.Select(l => l.NativeName)];

    public SessionStore Session { get; } = session;

    public string Version => string.Format(Strings.Settings_Version, AppInfo.Current.VersionString, AppInfo.Current.BuildString);

    public string Platform => $"{DeviceInfo.Current.Platform} {DeviceInfo.Current.VersionString}";

    [ObservableProperty]
    public partial int ThemeIndex { get; set; } = (int)theme.Mode;

    /// <summary>0 = System, then <see cref="Languages.Supported"/> in order.</summary>
    [ObservableProperty]
    public partial int LanguageIndex { get; set; } = IndexOf(localization.SelectedCode);

    [ObservableProperty]
    public partial bool ReduceMotion { get; set; } = !Motion.IsEnabled;

    [ObservableProperty]
    public partial bool NotificationsEnabled { get; set; } = true;

    partial void OnThemeIndexChanged(int value)
    {
        theme.SetMode((ThemeMode)value);
        analytics.Track(AnalyticsEvents.ThemeChanged, new Dictionary<string, string> { ["mode"] = ((ThemeMode)value).ToString() });
    }

    // Rebuilds the whole UI (App.ReloadShell), so this ViewModel is replaced right after.
    partial void OnLanguageIndexChanged(int value)
    {
        var code = value <= 0 || value > Languages.Supported.Count ? Languages.SystemCode : Languages.Supported[value - 1].Code;
        analytics.Track(AnalyticsEvents.LanguageChanged, new Dictionary<string, string> { ["language"] = code == "" ? "system" : code });
        localization.SetLanguage(code);
    }

    partial void OnReduceMotionChanged(bool value) => Motion.IsEnabled = !value;

    [RelayCommand]
    private Task EditProfileAsync() => toast.ShowAsync(Strings.Settings_EditProfileHint);

    /// <summary>Device-services demo: camera or library → permission handling → show the picked photo.</summary>
    [RelayCommand]
    private async Task ChangePhotoAsync()
    {
        var options = media.IsCaptureSupported
            ? new[] { Strings.Settings_TakePhoto, Strings.Settings_ChoosePhoto }
            : [Strings.Settings_ChoosePhoto];
        var choice = await dialogs.ActionSheetAsync(Strings.Settings_ChangePhoto, Strings.Common_Cancel, options);
        if (choice is null) return;

        var result = choice == Strings.Settings_TakePhoto ? await media.CapturePhotoAsync() : await media.PickPhotoAsync();
        switch (result.Outcome)
        {
            case MediaOutcome.Picked:
                AvatarSource = ImageSource.FromFile(result.Media!.FullPath);
                break;
            case MediaOutcome.PermissionDenied:
                // Denied twice / "don't ask again": the OS won't prompt any more, only Settings can fix it.
                if (await dialogs.ConfirmAsync(Strings.Settings_CameraBlockedTitle, Strings.Settings_CameraBlockedMessage,
                        Strings.Common_OpenSettings, Strings.Common_Cancel))
                    permissions.OpenAppSettings();
                break;
            case MediaOutcome.NotSupported:
                await toast.ShowAsync(Strings.Settings_NotSupported);
                break;
        }
    }

    [RelayCommand]
    private Task ShareAppAsync() => share.ShareTextAsync(Strings.Settings_ShareAppText, Strings.Settings_ShareApp, settings.ShareUrl);

    [RelayCommand]
    private async Task OpenHelpAsync()
    {
        if (!await launcher.OpenUrlAsync(settings.SupportUrl)) await toast.ShowAsync(Strings.Settings_LinkFailed);
    }

    [RelayCommand]
    private async Task SignOutAsync()
    {
        var confirmed = await dialogs.ConfirmAsync(
            Strings.Settings_SignOut, Strings.Settings_SignOutConfirm, Strings.Settings_SignOut, Strings.Common_Cancel, destructive: true);
        if (!confirmed) return;
        analytics.Track(AnalyticsEvents.SignedOut);
        await auth.SignOutAsync(); // SessionStore.Ended -> App navigates to login
    }

    private static int IndexOf(string code)
    {
        for (var i = 0; i < Languages.Supported.Count; i++)
            if (string.Equals(Languages.Supported[i].Code, code, StringComparison.OrdinalIgnoreCase)) return i + 1;
        return 0;
    }
}
