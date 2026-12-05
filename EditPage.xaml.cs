using HabitTracker.Models;
using Microsoft.Maui.Controls.Internals;
using Microsoft.Maui.Graphics;
using System.Numerics;
using System.Security.Cryptography.X509Certificates;

namespace HabitTracker
{
    [QueryProperty(nameof(_habitToEdit), "HabitToEdit")]
    public partial class EditPage : ContentPage
    {

        private Habit habitToEdit;
        public Habit _habitToEdit
        {
            get => habitToEdit;
            set
            {
                habitToEdit = value;
                OnPropertyChanged();
            }
        }
        public EditPage()
	    {
		    InitializeComponent();
	    }

        private async void Button_Pressed(object sender, EventArgs e)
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
            if ( Frequency <= 7 && Frequency >= 1)
            {
                habitToEdit.Frequency = Frequency;
            }

            await Shell.Current.GoToAsync("..");
        }
        
    }
}

