using Android.App;
using Android.Content;
using Android.Content.PM;
using Android.OS;

namespace AppTemplate;

// SingleTop: a link opened while the app runs re-enters this activity (OnNewIntent) instead of stacking a second copy.
// Links are forwarded to DeepLinkService by the lifecycle events in MauiProgram.ForwardDeepLinks.
[Activity(Theme = "@style/Maui.SplashTheme", MainLauncher = true, LaunchMode = LaunchMode.SingleTop, ConfigurationChanges = ConfigChanges.ScreenSize | ConfigChanges.Orientation | ConfigChanges.UiMode | ConfigChanges.ScreenLayout | ConfigChanges.SmallestScreenSize | ConfigChanges.Density)]
// Custom scheme: apptemplate://settings (must match AppSettings.DeepLinkScheme).
[IntentFilter([Intent.ActionView],
    Categories = [Intent.CategoryDefault, Intent.CategoryBrowsable],
    DataScheme = "apptemplate")]
// App Links (https://example.com/app/...): enable once https://example.com/.well-known/assetlinks.json lists this
// app's package + signing-certificate SHA-256 (docs/architecture.md §6d). Without it Android shows a chooser.
// [IntentFilter([Intent.ActionView], AutoVerify = true,
//     Categories = [Intent.CategoryDefault, Intent.CategoryBrowsable],
//     DataScheme = "https", DataHost = "example.com", DataPathPrefix = "/app/")]
public class MainActivity : MauiAppCompatActivity
{
}
