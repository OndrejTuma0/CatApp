using Android.App;
using Android.Content.PM;
using Android.OS;

namespace CatApp
{
    [Activity(Theme = "@style/Maui.SplashTheme", MainLauncher = true, LaunchMode = LaunchMode.SingleTop, ConfigurationChanges = ConfigChanges.ScreenSize | ConfigChanges.Orientation | ConfigChanges.UiMode | ConfigChanges.ScreenLayout | ConfigChanges.SmallestScreenSize | ConfigChanges.Density)]
    public class MainActivity : MauiAppCompatActivity
    {
        protected override void OnCreate(Bundle? savedInstanceState)
        {
            base.OnCreate(savedInstanceState);
            if (OperatingSystem.IsAndroidVersionAtLeast(35))
            {
                Window!.InsetsController?.SetSystemBarsAppearance(0, 0);
                Window!.DecorView.SetBackgroundColor(Android.Graphics.Color.ParseColor("#1C1C1C"));
            } else
            {
                Window!.SetStatusBarColor(Android.Graphics.Color.ParseColor("#1C1C1C"));
            }
        }
    }
}
