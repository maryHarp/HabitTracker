using HabitTracker.Models;
using Microsoft.Maui.Controls.Internals;
using Microsoft.Maui.Graphics;
using System.Numerics;
using System.Security.Cryptography.X509Certificates;

namespace HabitTracker
{
    public partial class MainPage : ContentPage
    {       
        public MainPage()
        {
            InitializeComponent();
            bool empty = CheckForEmptyHabits();
            if (!empty) DisplayAllHabits();
        }

        // Data types
        int setFrequency;
        string setName;
        string setDescription;
        List<Habit> allHabits = new();
        private void AddHabit_Pressed(object sender, EventArgs e)
        {
            // Make sure datatypes aren't null or whitespace
            if (!string.IsNullOrWhiteSpace(NameEntry.Text))
            {
                setName = NameEntry.Text;
            }
            if (!string.IsNullOrWhiteSpace(DescriptionEntry.Text))
            {
                setDescription = DescriptionEntry.Text;
            }


            setFrequency = (Int32.TryParse(FrequencyEntry.Text, out setFrequency) ? setFrequency : 1);
            if (setFrequency > 7)
            {
                setFrequency = 7;
            }

            Habit newHabit = new Habit(setName, setDescription, setFrequency);

            FormattedString formattedString = new FormattedString();

            allHabits.Add(newHabit);

            // Makes the habits look nice
            formattedString.Spans.Add(new Span { Text = newHabit.Name + "\n", FontSize = 28, FontAttributes = FontAttributes.Bold });
            formattedString.Spans.Add(new Span { Text = newHabit.Description, FontSize = 16 });
            formattedString.Spans.Add(new Span { Text = "\nHow many days a week: " + newHabit.Frequency, FontSize = 11 });

            // Adds a new Label with the Habit's text
            Label habit = new Label();
            habit.Margin = new Thickness(10);
            habit.WidthRequest = 1000;
            habit.HeightRequest = 100;
            habit.BackgroundColor = Colors.Purple;
            habit.FormattedText = formattedString;
            habit.HorizontalTextAlignment = TextAlignment.Center;
            habit.LineBreakMode = LineBreakMode.WordWrap;

            // Adds a checkbox to the left of the habit (doesn't do anything yet)
            CheckBox completed = new CheckBox();
            completed.IsChecked = false;
            completed.Color = Colors.Purple;
            completed.HorizontalOptions = LayoutOptions.End;
            completed.VerticalOptions = LayoutOptions.Start;

            // Adds a button to edit the habit (doesn't do anything yet)
            Button edit = new Button();
            edit.Text = "Edit";
            edit.HorizontalOptions = LayoutOptions.End;
            edit.VerticalOptions = LayoutOptions.Center;

            TapGestureRecognizer tapGesture = new TapGestureRecognizer();
            tapGesture.Tapped += (s, e) => HabitTracker.EditPage.habitToEdit = newHabit;
            habit.GestureRecognizers.Add(tapGesture);

            edit.Clicked += (s, e) => { HabitTracker.EditPage.habitToEdit = newHabit; await Shell.Current.GoToAsync(nameof(EditPage)); };

            Habits.Children.Add(habit);
            Habits.Children.Add(completed);
            Habits.Children.Add(edit);

            // Clears all the entry fields so you don't have to manually delete the text to add a new habit
            NameEntry.Text = "";
            DescriptionEntry.Text = "";
            FrequencyEntry.Text = "";

            CheckForEmptyHabits();
        }

        private bool CheckForEmptyHabits()
        {
            if (allHabits.Count() == 0)
            {
                EmptyMessage.IsVisible = true;
                return true;
            }
            else
            {
                EmptyMessage.IsVisible = false;
                return false;
            }
        }

        public void DisplayAllHabits()
        {
            Habits.Children.Clear();

            foreach (Habit habit in allHabits)
            {
                FormattedString formattedString = new FormattedString();

                formattedString.Spans.Add(new Span { Text = habit.Name + "\n", FontSize = 28, FontAttributes = FontAttributes.Bold });
                formattedString.Spans.Add(new Span { Text = habit.Description, FontSize = 16 });
                formattedString.Spans.Add(new Span { Text = "\nHow many days a week: " + habit.Frequency, FontSize = 11 });

                // Adds a new Label with the Habit's text
                Label habitLabel = new Label();
                habitLabel.Margin = new Thickness(10);
                habitLabel.WidthRequest = 1000;
                habitLabel.HeightRequest = 100;
                habitLabel.BackgroundColor = Colors.Purple;
                habitLabel.FormattedText = formattedString;
                habitLabel.HorizontalTextAlignment = TextAlignment.Center;
                habitLabel.LineBreakMode = LineBreakMode.WordWrap;

                Habits.Children.Add(habitLabel);
            }
        }
    }
}
