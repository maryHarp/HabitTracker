using Microsoft.Extensions.DependencyInjection;

namespace HabitTracker
{
    public partial class App : Application
    {
        public App()
        {
            InitializeComponent();
            //Routing.RegisterRoute(nameof(MainPage), typeof(MainPage));
            //Routing.RegisterRoute(nameof(EditPage), typeof(EditPage));
        }

        protected override Window CreateWindow(IActivationState? activationState)
        {
            return new Window(new AppShell());
        }
    }
}