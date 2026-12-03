using HabitTracker.Models;
using Windows.Graphics.Display;

namespace HabitTracker
{
    public partial class MainPage : ContentPage
    {
        public Dictionary<string, object> navHabit = new Dictionary<string, object>();
        public Habit? selectedHabit;

        public MainPage()
        {
            InitializeComponent();
            CheckForEmptyHabits();
        }

        // Data types
        int setFrequency;
        string setName;
        string setDescription;
        List<Habit> allHabits = new();
        private async void AddHabit_Pressed(object? sender, EventArgs e)
        {
            // Make sure datatypes aren't null or whitespace
            if (!string.IsNullOrWhiteSpace(NameEntry.Text))
            {
                setName = NameEntry.Text;
            }
            else
            {
                await DisplayAlert("Error", "Please enter a name for your habit.", "OK");
                return;
            }

            for (int i = 0; i < allHabits.Count; i++)
            {
                if (allHabits[i].Name == setName)
                {
                    await DisplayAlert("Error", "Please enter a unique name for your habit.", "OK");
                    return;
                }
            }

            if (!string.IsNullOrWhiteSpace(DescriptionEntry.Text))
            {
                setDescription = DescriptionEntry.Text;
            }
            else
            {
                await DisplayAlert("Error", "Please enter a description for your habit.", "OK");
                return;
            }


            setFrequency = (Int32.TryParse(FrequencyEntry.Text, out setFrequency) ? setFrequency : 1);
            if (!(setFrequency > 0 && setFrequency < 8))
            {
                await DisplayAlert("Error", "Please enter a number between 1 and 7 for your habit's frequency.", "OK");
                return;
            }

            Habit newHabit = new Habit(setName, setDescription, setFrequency);

            FormattedString formattedString = new FormattedString();

            allHabits.Add(newHabit);

            // Makes the habits look nice
            formattedString.Spans.Add(new Span { Text = newHabit.Name + "\n", FontSize = 28, FontAttributes = FontAttributes.Bold });
            formattedString.Spans.Add(new Span { Text = newHabit.Description, FontSize = 16 });
            formattedString.Spans.Add(new Span { Text = "\nHow many days a week: " + newHabit.Frequency, FontSize = 11 });
            formattedString.Spans.Add(new Span { Text = $"\nStreak: {newHabit.Streak} Days", FontSize = 11 });

            // Adds a new Label with the Habit's text
            Label habit = new Label();
            habit.Margin = new Thickness(10);
            habit.WidthRequest = 1000;
            habit.HeightRequest = 100;
            habit.BackgroundColor = Colors.Purple;
            habit.FormattedText = formattedString;
            habit.HorizontalTextAlignment = TextAlignment.Center;
            habit.LineBreakMode = LineBreakMode.WordWrap;
            habit.BindingContext = newHabit;

            var tapGesture = new TapGestureRecognizer();
            tapGesture.Tapped += Selecter_Tapped;
            habit.GestureRecognizers.Add(tapGesture);

            // Adds a checkbox to the left of the habit (doesn't do anything yet)
            CheckBox completed = new CheckBox();
            completed.IsChecked = false;
            completed.Color = Colors.Purple;
            completed.HorizontalOptions = LayoutOptions.End;
            completed.VerticalOptions = LayoutOptions.Start;
            completed.CheckedChanged += (s, e) =>
            {
                bool isChecked = e.Value;

                if (isChecked)
                {
                    newHabit.Streak = newHabit.Streak + 1;
                    habit.BackgroundColor = Colors.Green;
                    formattedString.Spans.RemoveAt(formattedString.Spans.Count - 1);
                    formattedString.Spans.Add(new Span { Text = $"\nStreak: {newHabit.Streak} Days", FontSize = 11 });
                }
                else
                {
                    newHabit.Streak = newHabit.Streak - 1;
                    habit.BackgroundColor = Colors.Purple;
                    formattedString.Spans.RemoveAt(formattedString.Spans.Count - 1);
                    formattedString.Spans.Add(new Span { Text = $"\nStreak: {newHabit.Streak} Days", FontSize = 11 });
                }
            };

            // Adds a button to edit the habit (doesn't do anything yet)
            Button edit = new Button();
            edit.Text = "Edit";
            edit.HorizontalOptions = LayoutOptions.End;
            edit.VerticalOptions = LayoutOptions.Center;

            edit.Clicked += (s, e) => { /*Button logic here*/ };

            Habits.Children.Add(habit);
            Habits.Children.Add(completed);
            Habits.Children.Add(edit);

            // Clears all the entry fields so you don't have to manually delete the text to add a new habit
            NameEntry.Text = "";
            DescriptionEntry.Text = "";
            FrequencyEntry.Text = "";

            CheckForEmptyHabits();
        }

        private void CheckForEmptyHabits()
        {
            if (allHabits.Count() == 0)
            {
                EmptyMessage.IsVisible = true;
            }
            EmptyMessage.IsVisible = false;
            return false;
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

                habitLabel.BindingContext = habit;
                var tapGesture = new TapGestureRecognizer();
                tapGesture.Tapped += Selecter_Tapped;
                habitLabel.GestureRecognizers.Add(tapGesture);

                // Adds a checkbox to the left of the habit (doesn't do anything yet)
                CheckBox completed = new CheckBox();
                completed.IsChecked = false;
                completed.Color = Colors.Purple;
                completed.HorizontalOptions = LayoutOptions.End;
                completed.VerticalOptions = LayoutOptions.Start;
                completed.CheckedChanged += (s, e) =>
                {
                    bool isChecked = e.Value;

                    if (isChecked)
                    {
                        habit.Streak = habit.Streak + 1;
                        habitLabel.BackgroundColor = Colors.Green;
                        formattedString.Spans.RemoveAt(formattedString.Spans.Count - 1);
                        formattedString.Spans.Add(new Span { Text = $"\nStreak: {habit.Streak} Days", FontSize = 11 });
                    }
                    else
                    {
                        habit.Streak = habit.Streak - 1;
                        habitLabel.BackgroundColor = Colors.Purple;
                        formattedString.Spans.RemoveAt(formattedString.Spans.Count - 1);
                        formattedString.Spans.Add(new Span { Text = $"\nStreak: {habit.Streak} Days", FontSize = 11 });
                    }
                };

                Habits.Children.Add(habitLabel);
                Habits.Children.Add(completed);

            }

        }

        private void Selecter_Tapped(object? sender, TappedEventArgs e)
        { 
            if (sender is Label tappedLabel && tappedLabel.BindingContext is Habit habit)
            {
                selectedHabit = habit;

                foreach (var child in Habits.Children)
                {
                    if (child is Label lbl)
                        lbl.BackgroundColor = Colors.Purple;
                }

                tappedLabel.BackgroundColor = Colors.BlueViolet;
            }
        }

        private async void EditButton_Pressed(object sender, EventArgs e)
        {
            if (selectedHabit == null) return;

            navHabit["HabitToEdit"] = selectedHabit;
            await Shell.Current.GoToAsync(nameof(EditPage), navHabit);
        }

        protected override void OnAppearing()
        {
            if(allHabits.Count > 0) DisplayAllHabits();
        }
    }
}
