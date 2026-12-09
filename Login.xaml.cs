using HabitTracker.Models;
using System.Collections.ObjectModel;

namespace HabitTracker;

public partial class Login : ContentPage
{
	public Login()
	{
		InitializeComponent();
	}

    private readonly List<User> _users = new()
    {
        new User("ImSoCoolNTuff@gmail.com", "JohnHabit", "SecurePassword123"),
        new User("newUser123@example", "AlexTracker", "HabitMaster")
    };


    //admin user


    //new user

    private async void OnLoginClicked(object? sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(UserInput.Text) || string.IsNullOrWhiteSpace(PasswordInput.Text))
        {
            await DisplayAlert("Error", "Please enter both username and password.", "OK");
            return;
        }

        User? matchedUser = GetValidatedUser(UserInput.Text, PasswordInput.Text);

        if (matchedUser != null)
        {
            Services.CurrentUser = matchedUser.Username;
            string route = $"{nameof(HomePage)}?username={Uri.EscapeDataString(matchedUser.Username)}";
            await Shell.Current.GoToAsync(nameof(HomePage));
        } else
        {
            await DisplayAlert("Login Failed", "Invalid user or password.", "OK");

        }
        
    }
    private async void OnSignUpClicked(object? sender, EventArgs e)
    {
        await Shell.Current.GoToAsync(nameof(SignUpPage));
    }

    public bool LoginValidation(string username, string password)
    {
        return GetValidatedUser(username, password) != null;
    }

    public User? GetValidatedUser(String username, String password)
    {
        string inputUsername = username.Trim();

        foreach (User user in _users)
        {
            bool usernameMatches = string.Equals(user.Username, inputUsername, StringComparison.OrdinalIgnoreCase);
            bool passwordMatches = user.Password == password;

            if (usernameMatches && passwordMatches)
            {
                return user;
            }
        }

        return null;
    }

}