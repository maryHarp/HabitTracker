namespace HabitTracker
{
    public partial class AppShell : Shell
    {
        public AppShell()
        {
            InitializeComponent();

            Routing.RegisterRoute("EditPage", typeof(EditPage));
            Routing.RegisterRoute("Login", typeof(Login));
            Routing.RegisterRoute("SignUpPage", typeof(SignUpPage));
            Routing.RegisterRoute("HomePage", typeof(HomePage));
        }
    }
}
