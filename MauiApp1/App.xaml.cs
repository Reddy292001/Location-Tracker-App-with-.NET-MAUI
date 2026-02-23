namespace LocationTrackingApp
{
    /// <summary>
    /// Application class
    /// </summary>
    public partial class App : Application
    {
        public App()
        {
            InitializeComponent();

            MainPage = new AppShell();
        }
    }
}