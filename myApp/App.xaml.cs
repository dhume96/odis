using Microsoft.Extensions.DependencyInjection;

namespace myApp
{
    public partial class App : Application
    {
        public App()
        {
            InitializeComponent();

            // Set the default theme for the entire application to Dark
            //Application.Current.UserAppTheme = AppTheme.Dark;
        }

        protected override Window CreateWindow(IActivationState? activationState)
        {
            return new Window(new AppShell());
        }
    }
}