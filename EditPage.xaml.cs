using HabitTracker.Models;
using Microsoft.Maui.Controls.Internals;
using Microsoft.Maui.Graphics;
using System.Numerics;
using System.Security.Cryptography.X509Certificates;

namespace HabitTracker;

public partial class EditPage : ContentPage
{
	public EditPage()
	{
		InitializeComponent();
	}

    public HabitTracker.Habit habitToEdit;

	private void EditHabit_Pressed(ojbect sender, EventArgs e)
	{
        // Make sure datatypes aren't null or whitespace
        if (!string.IsNullOrWhiteSpace(NameEntry.Text))
        {
            habitToEdit.setName = NameEntry.Text;
        }
        if (!string.IsNullOrWhiteSpace(DescriptionEntry.Text))
        {
            habitToEdit.setDescription = DescriptionEntry.Text;
        }


        setFrequency = (Int32.TryParse(FrequencyEntry.Text, out setFrequency) ? setFrequency : 1);
        if (setFrequency > 7)
        {
            habitToEdit.setFrequency = 7;
        }

        HabitTracker.MainPage.DisplayAllHabits();
        await Shell.Current.GoToAsync(nameof(MainPage));
    }
}