using HabitTracker.Models;

namespace HabitTracker;

public partial class Login : ContentPage
{
	public Login()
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
        // TODO

        await Shell.Current.GoToAsync(nameof(HomePage));
    }
    private async void OnSignUpClicked(object? sender, EventArgs e)
    {
        await Shell.Current.GoToAsync(nameof(SignUpPage));
    }

    public bool LoginValidation(User attemptedLogin)
    {
        //loops through created and saved logins to match user and pass to the attempted login
        //returns true if found
        foreach (User savedUser in attemptedLogin.)
        {
            if (savedUser.Username == attemptedLogin.Username &&
                savedUser.Password == attemptedLogin.Password)
            {
                return true;
            }
        }
        return false;

    }
}