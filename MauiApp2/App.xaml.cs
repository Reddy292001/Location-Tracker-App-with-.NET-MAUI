using System;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Maui;
using Microsoft.Maui.Controls;

namespace MauiApp2
{
    /// <summary>
    /// App is the main application class that manages the application lifecycle and initialization.
    /// It uses dependency injection to resolve core services and pages.
    /// </summary>
    public partial class App : Application
    {
        /// <summary>Service provider instance resolved from the DI container</summary>
        private readonly IServiceProvider? _services;

        /// <summary>Parameterless constructor for XAML initialization</summary>
        public App()
        {
            InitializeComponent();
        }

        /// <summary>
        /// Constructor that receives IServiceProvider from the DI container.
        /// Enables resolution of MapPage and its dependencies.
        /// </summary>
        /// <param name="services">The dependency injection service provider</param>
        public App(IServiceProvider services)
        {
            InitializeComponent();
            _services = services;
        }

        /// <summary>
        /// Creates the main application window with MapPage as the startup page.
        /// Uses dependency injection to resolve MapPage and its required services.
        /// </summary>
        /// <param name="activationState">The activation state during app launch</param>
        /// <returns>The application window with navigation stack</returns>
        protected override Window CreateWindow(IActivationState? activationState)
        {
            Page mapPage;

            if (_services != null)
            {
                // Resolve MapPage from DI container with its dependencies
                mapPage = _services.GetService<Pages.MapPage>()
                    ?? new Pages.MapPage(
                        _services.GetRequiredService<Data.LocationDatabase>(),
                        _services.GetRequiredService<Services.LocationTrackerService>());
            }
            else
            {
                // Fallback to a simple page if no DI services are available.
                mapPage = new ContentPage { Title = "MauiApp2" };
            }

            return new Window(new NavigationPage(mapPage) { Title = "MauiApp2" });
        }
    }
}
