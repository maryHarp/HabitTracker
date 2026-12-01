using HabitTracker.Models;
using Microsoft.Maui.Controls.Internals;
using Microsoft.Maui.Graphics;
using System.Numerics;
using System.Security.Cryptography.X509Certificates;

namespace HabitTracker
{
    public partial class EditPage : ContentPage
    {
	    public EditPage()
	    {
		    InitializeComponent();
	    }

        public HabitTracker.Models.Habit habitToEdit;
        public HabitTracker.MainPage mainPage = new MainPage();

        private void Button_Pressed(object sender, EventArgs e)
        {
// Make sure datatypes aren't null or whitespace
            if (!string.IsNullOrWhiteSpace(NameEntry.Text))
            {
                habitToEdit.Name = NameEntry.Text;
            }
            if (!string.IsNullOrWhiteSpace(DescriptionEntry.Text))
            {
                habitToEdit.Description = DescriptionEntry.Text;
            }
            int Frequency;
            Int32.TryParse(FrequencyEntry.Text, out Frequency);
            if ( Frequency > 7)
            {
                habitToEdit.Frequency = 7;
            }

            mainPage.DisplayAllHabits();

            //await Shell.Current.GoToAsync(nameof(MainPage));
        }
    }
}

