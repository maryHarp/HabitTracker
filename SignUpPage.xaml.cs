using HabitTracker.Models;
using System.Collections.ObjectModel;

namespace HabitTracker;

public partial class SignUpPage : ContentPage
{
	public SignUpPage()
	{
		InitializeComponent();
	}

    private async void OnSignUpClicked(object? sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(UserInput.Text) || string.IsNullOrWhiteSpace(PasswordInput.Text) || string.IsNullOrWhiteSpace(ConfirmPasswordInput.Text) || string.IsNullOrWhiteSpace(EmailInput.Text))
        {
            await DisplayAlert("Error", "Please enter all required fields.", "OK");
            return;
        }

        if (PasswordInput.Text != ConfirmPasswordInput.Text)
        {
            await DisplayAlert("Error", "Passwords do not match.", "OK");
            return;
        }

        //Login._users.Add(new User(EmailInput.Text, UserInput.Text, PasswordInput.Text));

        await Shell.Current.GoToAsync(nameof(HomePage));
    }
}