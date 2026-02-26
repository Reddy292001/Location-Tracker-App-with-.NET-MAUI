using Foundation;

namespace MauiApp2
{
    /// <summary>
    /// AppDelegate is the entry point for the iOS application.
    /// Handles application lifecycle events and initializes the MAUI app.
    /// </summary>
    [Register("AppDelegate")]
    public class AppDelegate : MauiUIApplicationDelegate
    {
        /// <summary>
        /// Creates and returns the configured MauiApp instance.
        /// </summary>
        /// <returns>The initialized MauiApp</returns>
        protected override MauiApp CreateMauiApp() => MauiProgram.CreateMauiApp();

        // If you intend to use Google Maps on iOS (Google Maps SDK for iOS),
        // call GMSServices.ProvideAPIKey("YOUR_KEY") here before any map usage.
        // Do NOT embed secrets in source control. Consider reading from an
        // environment variable or other secure store and injecting at build/runtime.
        // Example (requires the Google Maps iOS SDK binding and will not compile
        // unless the SDK is added):
        // public override bool FinishedLaunching(UIApplication app, NSDictionary options)
        // {
        //     Google.Maps.GMSServices.ProvideAPIKey(Environment.GetEnvironmentVariable("GOOGLE_MAPS_IOS_KEY"));
        //     return base.FinishedLaunching(app, options);
        // }
    }
}
