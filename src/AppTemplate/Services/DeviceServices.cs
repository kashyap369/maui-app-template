using AppTemplate.Core.DeviceServices;
using Microsoft.Extensions.Logging;

namespace AppTemplate.Services;

// MAUI implementations of the Core device-service interfaces (AppTemplate.Core/DeviceServices).
// Platform setup they rely on: Android manifest (CAMERA + <queries>), iOS/Mac Info.plist usage descriptions.

/// <summary><see cref="IPermissionService"/> over MAUI <c>Permissions</c>. Calls run on the UI thread (required on Android/iOS).</summary>
public sealed class PermissionService : IPermissionService
{
    public Task<PermissionResult> CheckAsync(AppPermission permission) =>
        MainThread.InvokeOnMainThreadAsync(async () => Map(await Create(permission).CheckStatusAsync()));

    public Task<PermissionResult> RequestAsync(AppPermission permission) =>
        MainThread.InvokeOnMainThreadAsync(async () =>
        {
            var p = Create(permission);
            var status = await p.CheckStatusAsync();
            if (status is PermissionStatus.Granted or PermissionStatus.Limited) return PermissionResult.Granted;
            // Android: once the user ticked "don't ask again" the prompt no longer shows - treat as blocked.
            if (status == PermissionStatus.Denied && DeviceInfo.Platform == DevicePlatform.iOS) return PermissionResult.Blocked;
            return Map(await p.RequestAsync());
        });

    public void OpenAppSettings() => AppInfo.Current.ShowSettingsUI();

    private static Permissions.BasePermission Create(AppPermission permission) => permission switch
    {
        AppPermission.Camera => new Permissions.Camera(),
        AppPermission.Photos => new Permissions.Photos(),
        AppPermission.Location => new Permissions.LocationWhenInUse(),
        AppPermission.Microphone => new Permissions.Microphone(),
        AppPermission.Notifications => new Permissions.PostNotifications(),
        _ => throw new ArgumentOutOfRangeException(nameof(permission)),
    };

    private static PermissionResult Map(PermissionStatus status) => status switch
    {
        PermissionStatus.Granted or PermissionStatus.Limited => PermissionResult.Granted,
        PermissionStatus.Disabled or PermissionStatus.Restricted => PermissionResult.Blocked,
        _ => PermissionResult.Denied,
    };
}

/// <summary>
/// <see cref="IMediaService"/> over MAUI <c>MediaPicker</c>. Copies the result into the cache directory, so callers get
/// a plain readable path on every platform (Android returns content URIs). Picking from the library uses the system
/// photo picker, which needs no permission on Android 13+ / iOS 14+.
/// </summary>
public sealed class MediaService(IPermissionService permissions, ILogger<MediaService> log) : IMediaService
{
    public bool IsCaptureSupported => MediaPicker.Default.IsCaptureSupported;

    public async Task<MediaResult> CapturePhotoAsync()
    {
        if (!IsCaptureSupported) return new(MediaOutcome.NotSupported);
        if (await permissions.RequestAsync(AppPermission.Camera) != PermissionResult.Granted)
            return new(MediaOutcome.PermissionDenied);
        return await RunAsync(() => MediaPicker.Default.CapturePhotoAsync());
    }

    public Task<MediaResult> PickPhotoAsync() =>
        RunAsync(async () => (await MediaPicker.Default.PickPhotosAsync(new MediaPickerOptions { SelectionLimit = 1 })).FirstOrDefault());

    private async Task<MediaResult> RunAsync(Func<Task<FileResult?>> pick)
    {
        try
        {
            var file = await MainThread.InvokeOnMainThreadAsync(pick);
            if (file is null) return MediaResult.Cancelled;

            var target = Path.Combine(FileSystem.CacheDirectory, $"{Guid.NewGuid():N}{Path.GetExtension(file.FileName)}");
            await using (var source = await file.OpenReadAsync())
            await using (var copy = File.Create(target))
                await source.CopyToAsync(copy);

            return new(MediaOutcome.Picked, new PickedMedia(file.FileName, file.ContentType, target));
        }
        catch (FeatureNotSupportedException) { return new(MediaOutcome.NotSupported); }
        catch (PermissionException) { return new(MediaOutcome.PermissionDenied); }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            log.LogWarning(ex, "Could not read the picked photo");
            return MediaResult.Cancelled;
        }
    }
}

/// <summary><see cref="IShareService"/> over MAUI <c>Share</c>.</summary>
public sealed class ShareService : IShareService
{
    public Task ShareTextAsync(string text, string? title = null, Uri? link = null) =>
        MainThread.InvokeOnMainThreadAsync(() => Share.Default.RequestAsync(
            new ShareTextRequest { Text = text, Title = title, Uri = link?.ToString() }));

    public Task ShareFileAsync(string fullPath, string contentType, string? title = null) =>
        MainThread.InvokeOnMainThreadAsync(() => Share.Default.RequestAsync(
            new ShareFileRequest { Title = title, File = new ShareFile(fullPath, contentType) }));
}

/// <summary><see cref="ILauncherService"/> over MAUI <c>Browser</c>, <c>Launcher</c>, <c>Email</c>, <c>PhoneDialer</c>.</summary>
public sealed class LauncherService(ILogger<LauncherService> log) : ILauncherService
{
    public Task<bool> OpenUrlAsync(Uri url, bool inApp = true) => Try(() => inApp
        ? Browser.Default.OpenAsync(url, BrowserLaunchMode.SystemPreferred)
        : Launcher.Default.OpenAsync(url));

    public Task<bool> ComposeEmailAsync(string to, string? subject = null, string? body = null) => Try(async () =>
    {
        if (!Email.Default.IsComposeSupported) return false;
        await Email.Default.ComposeAsync(new EmailMessage { To = [to], Subject = subject, Body = body });
        return true;
    });

    public Task<bool> DialAsync(string phoneNumber) => Try(() =>
    {
        if (!PhoneDialer.Default.IsSupported) return Task.FromResult(false);
        PhoneDialer.Default.Open(phoneNumber);
        return Task.FromResult(true);
    });

    private async Task<bool> Try(Func<Task<bool>> action)
    {
        try
        {
            return await MainThread.InvokeOnMainThreadAsync(action);
        }
        catch (Exception ex) when (ex is FeatureNotSupportedException or InvalidOperationException)
        {
            log.LogWarning(ex, "Launch failed");
            return false;
        }
    }
}
