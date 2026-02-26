using Microsoft.Extensions.Logging;
using Microsoft.Maui.Controls.Maps;

namespace MauiApp2
{
    /// <summary>
    /// MauiProgram configures and creates the MAUI application builder.
    /// Handles dependency injection setup, font registration, and service initialization.
    /// </summary>
    public static class MauiProgram
    {
        /// <summary>
        /// Creates and configures the MauiApp with all necessary services and configurations.
        /// Registers singleton and transient services for dependency injection.
        /// </summary>
        /// <returns>The configured MauiApp instance ready for execution</returns>
        public static MauiApp CreateMauiApp()
        {
            var builder = MauiApp.CreateBuilder();
            builder
                .UseMauiApp<App>()
                .UseMauiMaps()
                .ConfigureFonts(fonts =>
                {
                    fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                });

            builder.Services.AddMauiBlazorWebView();

            // Register core services as singletons (shared instance) and transients (new instance each time)
            builder.Services.AddSingleton<Services.LocationTrackerService>();
            builder.Services.AddSingleton<Data.LocationDatabase>();
            builder.Services.AddTransient<Pages.MapPage>();

#if DEBUG
            // Development-only services for debugging and diagnostics
            builder.Services.AddBlazorWebViewDeveloperTools();
            builder.Logging.AddDebug();
#endif

            return builder.Build();
        }
    }
}
