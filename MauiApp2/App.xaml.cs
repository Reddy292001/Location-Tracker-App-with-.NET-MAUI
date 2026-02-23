using System;
using Microsoft.Extensions.DependencyInjection;

namespace MauiApp2
{
    public partial class App : Application
    {
        public App()
        {
            InitializeComponent();
        }

        // App constructed by the DI container will get the IServiceProvider injected.
        // Resolve the MapPage from DI and use it as the startup page.
        public App(IServiceProvider services)
        {
            InitializeComponent();

            // Try to resolve MapPage from DI. If not registered for some reason,
            // construct it using required services directly.
            var mapPage = services.GetService<Pages.MapPage>()
                ?? new Pages.MapPage(
                    services.GetRequiredService<Data.LocationDatabase>(),
                    services.GetRequiredService<Services.LocationTrackerService>());

            MainPage = new NavigationPage(mapPage) { Title = "MauiApp2" };
        }
    }
}
