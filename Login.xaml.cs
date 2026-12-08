using HabitTracker.Models;

namespace HabitTracker;

public partial class Login : ContentPage
{
    private UserCollection users = new UserCollection();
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
        if (LoginValidation(UserInput.Text, PasswordInput.Text))
        {
            await Shell.Current.GoToAsync(nameof(HomePage));
        }
        
    }
    private async void OnSignUpClicked(object? sender, EventArgs e)
    {
        await Shell.Current.GoToAsync(nameof(SignUpPage));
    }

    public bool LoginValidation(string username, string password)
    {
        //loops through created and saved logins to match user and pass to the attempted login
        //returns true if found
        foreach (User savedUser in users.UserList)
        {
            if (savedUser.Username == username &&
                savedUser.Password == password)
            {
                return true;
            }
        }
        return false;

    }
}