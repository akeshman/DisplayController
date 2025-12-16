using Android.App;
using Android.Content.PM;
using Android.OS;
using Android.Views;
using Avalonia;
using Avalonia.Android;
//using Avalonia.ReactiveUI;

namespace DisplayController.Android;

[Activity(
    Label = "Display Controller",
    Theme = "@style/MyTheme.NoActionBar",
    Icon = "@drawable/icon",
    MainLauncher = true,
    ConfigurationChanges = ConfigChanges.Orientation | ConfigChanges.ScreenSize | ConfigChanges.UiMode,
    ScreenOrientation = ScreenOrientation.Landscape,
    LaunchMode = LaunchMode.SingleTask)]
public class MainActivity : AvaloniaMainActivity<App>
{
    protected override AppBuilder CustomizeAppBuilder(AppBuilder builder)
    {
        return base.CustomizeAppBuilder(builder)
            .WithInterFont();
    }

    protected override void OnCreate(Bundle? savedInstanceState)
    {
        base.OnCreate(savedInstanceState);

        // Keep screen on
        Window?.AddFlags(WindowManagerFlags.KeepScreenOn);

        // Enable immersive mode (fullscreen)
        EnableImmersiveMode();

        // Request notification permission for Android 13+
        if (Build.VERSION.SdkInt >= BuildVersionCodes.Tiramisu)
        {
            RequestPermissions(new[] { global::Android.Manifest.Permission.PostNotifications }, 0);
        }
    }

    protected override void OnResume()
    {
        base.OnResume();
        EnableImmersiveMode();
    }

    private void EnableImmersiveMode()
    {
        if (Build.VERSION.SdkInt >= BuildVersionCodes.R)
        {
            Window?.SetDecorFitsSystemWindows(false);
            var controller = Window?.InsetsController;
            if (controller != null)
            {
                controller.Hide(WindowInsets.Type.StatusBars() | WindowInsets.Type.NavigationBars());
                controller.SystemBarsBehavior = (int)WindowInsetsControllerBehavior.ShowTransientBarsBySwipe;
            }
        }
        else
        {
//#pragma warning disable CA1422
//            Window?.DecorView.SystemUiVisibility = (StatusBarVisibility)(
//                SystemUiFlags.Fullscreen |
//                SystemUiFlags.HideNavigation |
//                SystemUiFlags.ImmersiveSticky |
//                SystemUiFlags.LayoutStable |
//                SystemUiFlags.LayoutFullscreen |
//                SystemUiFlags.LayoutHideNavigation
//            );
//#pragma warning restore CA1422
        }
    }
}
