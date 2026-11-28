namespace AppTemplate.Core.DeviceServices;

// Device features behind small interfaces with plain types, so ViewModels and facades never touch MAUI statics
// (Permissions, MediaPicker, Share, Launcher) and stay testable with the fakes below.
// Implementations: src/AppTemplate/Services/Device*.cs. Namespace is "DeviceServices", not "Device"/"Platform":
// MAUI already has classes with those names (memory.md G1/G2).

// ---------------------------------------------------------------- permissions

public enum AppPermission { Camera, Photos, Location, Microphone, Notifications }

public enum PermissionResult
{
    Granted,

    /// <summary>The user said no (may be asked again on most platforms).</summary>
    Denied,

    /// <summary>Blocked by the OS or the user chose "don't ask again": only the Settings app can change it.</summary>
    Blocked,
}

/// <summary>Runtime permissions. Always <see cref="RequestAsync"/> right before the feature that needs it, never at startup.</summary>
public interface IPermissionService
{
    Task<PermissionResult> CheckAsync(AppPermission permission);

    /// <summary>Shows the OS prompt when it can; returns the current status otherwise.</summary>
    Task<PermissionResult> RequestAsync(AppPermission permission);

    /// <summary>Opens this app's page in the OS Settings (the only way out of <see cref="PermissionResult.Blocked"/>).</summary>
    void OpenAppSettings();
}

// ---------------------------------------------------------------- photos

/// <param name="FullPath">A readable copy in the app's cache directory (safe to upload or display).</param>
public sealed record PickedMedia(string FileName, string ContentType, string FullPath);

public enum MediaOutcome { Picked, Cancelled, PermissionDenied, NotSupported }

public sealed record MediaResult(MediaOutcome Outcome, PickedMedia? Media = null)
{
    public static readonly MediaResult Cancelled = new(MediaOutcome.Cancelled);
}

/// <summary>Camera and photo library. Asks for the permission itself.</summary>
public interface IMediaService
{
    bool IsCaptureSupported { get; }
    Task<MediaResult> CapturePhotoAsync();
    Task<MediaResult> PickPhotoAsync();
}

// ---------------------------------------------------------------- share / launch

/// <summary>The OS share sheet.</summary>
public interface IShareService
{
    Task ShareTextAsync(string text, string? title = null, Uri? link = null);
    Task ShareFileAsync(string fullPath, string contentType, string? title = null);
}

/// <summary>Leave the app: web pages, email, phone. Each returns false when the device can't do it.</summary>
public interface ILauncherService
{
    /// <param name="inApp">True: in-app browser (Custom Tabs / SFSafariViewController) - users stay in your app.</param>
    Task<bool> OpenUrlAsync(Uri url, bool inApp = true);
    Task<bool> ComposeEmailAsync(string to, string? subject = null, string? body = null);
    Task<bool> DialAsync(string phoneNumber);
}

// ---------------------------------------------------------------- fakes (tests, previews)

public sealed class FakePermissionService(PermissionResult result = PermissionResult.Granted) : IPermissionService
{
    public PermissionResult Result { get; set; } = result;
    public List<AppPermission> Requested { get; } = [];
    public int SettingsOpened { get; private set; }

    public Task<PermissionResult> CheckAsync(AppPermission permission) => Task.FromResult(Result);

    public Task<PermissionResult> RequestAsync(AppPermission permission)
    {
        Requested.Add(permission);
        return Task.FromResult(Result);
    }

    public void OpenAppSettings() => SettingsOpened++;
}

public sealed class FakeMediaService(MediaResult? result = null) : IMediaService
{
    public MediaResult Result { get; set; } = result ?? MediaResult.Cancelled;
    public bool IsCaptureSupported { get; set; } = true;
    public Task<MediaResult> CapturePhotoAsync() => Task.FromResult(Result);
    public Task<MediaResult> PickPhotoAsync() => Task.FromResult(Result);
}

public sealed class RecordingShareService : IShareService
{
    public List<string> Shared { get; } = [];

    public Task ShareTextAsync(string text, string? title = null, Uri? link = null)
    {
        Shared.Add(text);
        return Task.CompletedTask;
    }

    public Task ShareFileAsync(string fullPath, string contentType, string? title = null)
    {
        Shared.Add(fullPath);
        return Task.CompletedTask;
    }
}

public sealed class RecordingLauncherService(bool succeeds = true) : ILauncherService
{
    public List<string> Opened { get; } = [];

    public Task<bool> OpenUrlAsync(Uri url, bool inApp = true) => Record(url.ToString());
    public Task<bool> ComposeEmailAsync(string to, string? subject = null, string? body = null) => Record($"mailto:{to}");
    public Task<bool> DialAsync(string phoneNumber) => Record($"tel:{phoneNumber}");

    private Task<bool> Record(string what)
    {
        Opened.Add(what);
        return Task.FromResult(succeeds);
    }
}
