using Android.App;
using Android.Content.PM;
using Android.OS;

namespace LocationTrackingApp
{
    [Activity(Theme = "@style/Maui.SplashTheme", MainLauncher = true,
        ConfigurationChanges = ConfigChanges.ScreenSize | ConfigChanges.Orientation |
                              ConfigChanges.UiMode | ConfigChanges.ScreenLayout |
                              ConfigChanges.SmallestScreenSize | ConfigChanges.Density)]
    public class MainActivity : MauiAppCompatActivity
    {
        protected override void OnCreate(Bundle savedInstanceState)
        {
            base.OnCreate(savedInstanceState);

            // Request location permissions
            if ((int)Android.Build.Version.SdkInt >= 23)
            {
                RequestPermissions(new string[] {
                    Android.Manifest.Permission.AccessFineLocation,
                    Android.Manifest.Permission.AccessCoarseLocation,
                    Android.Manifest.Permission.AccessBackgroundLocation
                });
            }
        }
    }
}