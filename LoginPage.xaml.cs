namespace HabitTracker
{
    public partial class MainPage : ContentPage
    {

        public MainPage()
        {
            InitializeComponent();
        }

        private async void OnLoginClicked(object? sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(UserInput.Text) || string.IsNullOrWhiteSpace(PasswordInput.Text))
            {
                await DisplayAlert("Error", "Please enter both username and password.", "OK");
                return;
            }

            await Navigation.PushAsync(new HomePage());
        }
        private async void OnSignUpClicked(object? sender, EventArgs e)
        {
            await Navigation.PushAsync(new SignUpPage());
        }
    }
}