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
        await Shell.Current.GoToAsync(nameof(HomePage));
        // TODO
        //if (LoginValidation(UserInput.Text, PasswordInput.Text))
        //{
        //    await Shell.Current.GoToAsync(nameof(HomePage));
        //}
        
    }
    private async void OnSignUpClicked(object? sender, EventArgs e)
    {
        await Shell.Current.GoToAsync(nameof(SignUpPage));
    }

<<<<<<< HEAD
    //public bool LoginValidation(string username, string password)
    //{
    //    //loops through created and saved logins to match user and pass to the attempted login
    //    //returns true if found
    //    foreach (User savedUser in UserCollection.UserList)
    //    {
    //        if (savedUser.Username == username &&
    //            savedUser.Password == password)
    //        {
    //            return true;
    //        }
    //    }
    //    return false;

    //}
=======
    public bool LoginValidation(string username, string password)
    {
        string inputUsername = username.Trim();

        foreach (User user in _users)
        {
            bool usernameMatches = string.Equals(user.Username, inputUsername, StringComparison.OrdinalIgnoreCase);
            bool passwordMatches = user.Password == password;

            if (usernameMatches && passwordMatches)
            {
                return true;
            }
        }

        return false;
    }

<<<<<<< Updated upstream
=======
>>>>>>> 89db0b5c65b842566761cba7b46a7b6adb5f5d0f
>>>>>>> Stashed changes
}