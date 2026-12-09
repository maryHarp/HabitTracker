using HabitTracker.Models;
using System.ComponentModel;
using System.Security.Cryptography.X509Certificates;
using Windows.ApplicationModel.VoiceCommands;
using Windows.Graphics.Display;

namespace HabitTracker;

public partial class HomePage : ContentPage
{
    private string _username = string.Empty;
    public string Username
    {
        get => _username; 
        set {
            _username = Uri.UnescapeDataString(value ?? string.Empty);
            LoadHabits(_username);
        }
    }


    public Dictionary<string, object> navHabit = new Dictionary<string, object>();
    public Habit? selectedHabit;
    int setFrequency;
    String setName = "";
    String setDescription = "";
    List<Habit> allHabits = new();
    List<String> quotes = new();
    bool milestone1 = true;
    bool milestone2 = true;
    bool milestone3 = true;
    bool milestone4 = true;
    bool milestone5 = true;
    bool milestone6 = true;
    bool milestone7 = true;
    bool milestone8 = true;
    bool milestone9 = true;
    bool milestone10 = true;
    bool milestone11 = true;
    bool milestone12 = true;
    bool milestone13 = true;
    bool milestone14 = true;
    bool milestone15 = true;
    bool milestone16 = true;
    public HomePage()
	{
		InitializeComponent();

        if (!string.IsNullOrWhiteSpace(Services.CurrentUser))
        {
            LoadHabits(Services.CurrentUser);
        }

        CheckforemptyHabits();
	}

    private async void LoadHabits(string username)
    {
        if (string.IsNullOrWhiteSpace(username)) return;

        Services.Loadhabits(username);
        allHabits = Services.Habits;
        DisplayAllHabits();
        CheckforemptyHabits();
    }

    private void PersistHabits()
    {
        Services.Habits = allHabits;
        Services.Savehabits();
    }
    private async void AddHabit_Pressed(object sender, EventArgs e)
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

        Habit newHabit = new Habit(setName, setDescription, setFrequency, false);
        allHabits.Add(newHabit);
        PersistHabits();

        DisplayAllHabits();

        NameEntry.Text = "";
        DescriptionEntry.Text = "";
        FrequencyEntry.Text = "";

        CheckforemptyHabits();


    }
        

        //FormattedString formattedString = new FormattedString();


        //// Makes the habits look nice
        //formattedString.Spans.Add(new Span { Text = newHabit.Name + "\n", FontSize = 28, FontAttributes = FontAttributes.Bold });
        //formattedString.Spans.Add(new Span { Text = newHabit.Description, FontSize = 16 });
        //formattedString.Spans.Add(new Span { Text = "\nHow many days a week: " + newHabit.Frequency, FontSize = 11 });
        //formattedString.Spans.Add(new Span { Text = $"\nStreak: {newHabit.Streak} Days", FontSize = 11 });

        //// Adds a new Label with the Habit's text
        //Label habit = new Label();
        //habit.Margin = new Thickness(10);
        //habit.WidthRequest = 1000;
        //habit.HeightRequest = 100;
        //habit.BackgroundColor = Color.FromArgb("#2F4858");
        //habit.FormattedText = formattedString;
        //habit.HorizontalTextAlignment = TextAlignment.Center;
        //habit.LineBreakMode = LineBreakMode.WordWrap;
        //habit.BindingContext = newHabit;

        //var tapGesture = new TapGestureRecognizer();
        //tapGesture.Tapped += Selecter_Tapped;
        //habit.GestureRecognizers.Add(tapGesture);

        // Adds a checkbox to the left of the habit (doesn't do anything yet)
        //CheckBox completed = new CheckBox();
        //completed.IsChecked = false;
        //completed.Color = Color.FromArgb("#2F4858");
        //completed.HorizontalOptions = LayoutOptions.End;
        //completed.VerticalOptions = LayoutOptions.Start;
        //completed.CheckedChanged += (s, e) =>
        //{
        //    bool isChecked = e.Value;

        //    if (isChecked)
        //    {
        //        newHabit.Streak = newHabit.Streak + 1;
        //        habit.BackgroundColor = Colors.Green;
        //        formattedString.Spans.RemoveAt(formattedString.Spans.Count - 1);
        //        formattedString.Spans.Add(new Span { Text = $"\nStreak: {newHabit.Streak} Days", FontSize = 11 });
        //        CheckForStreaks(newHabit);
        //    }
        //    else
        //    {
        //        newHabit.Streak = newHabit.Streak - 1;
        //        habit.BackgroundColor = Color.FromArgb("#2F4858");
        //        formattedString.Spans.RemoveAt(formattedString.Spans.Count - 1);
        //        formattedString.Spans.Add(new Span { Text = $"\nStreak: {newHabit.Streak} Days", FontSize = 11 });
        //    }
        //};

        //Habits.Children.Add(habit);
        //Habits.Children.Add(completed);

        // Clears all the entry fields so you don't have to manually delete the text to add a new habit
       

    private void CheckforemptyHabits()
    {
        if (allHabits.Count == 0)
        {
            EmptyMessage.IsVisible = true;
        }
        else
        {
            EmptyMessage.IsVisible = false;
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
            habitLabel.BackgroundColor = Color.FromArgb("#2F4858");
            habitLabel.FormattedText = formattedString;
            habitLabel.HorizontalTextAlignment = TextAlignment.Center;
            habitLabel.LineBreakMode = LineBreakMode.WordWrap;

            habitLabel.BindingContext = habit;
            var tapGesture = new TapGestureRecognizer();
            tapGesture.Tapped += Selecter_Tapped;
            habitLabel.GestureRecognizers.Add(tapGesture);

            // Adds a checkbox to the left of the habit
            CheckBox completed = new CheckBox();
            completed.IsChecked = habit.CompletedToday;
            completed.Color = Color.FromArgb("#2F4858");
            completed.HorizontalOptions = LayoutOptions.End;
            completed.VerticalOptions = LayoutOptions.Start;
            completed.CheckedChanged += (s, e) =>
            {
                bool isChecked = e.Value;

                if (isChecked && !habit.CompletedToday)
                {
                        habit.Streak = habit.Streak + 1;
                        habitLabel.BackgroundColor = Colors.Green;
                        formattedString.Spans.RemoveAt(formattedString.Spans.Count - 1);
                        formattedString.Spans.Add(new Span { Text = $"\nStreak: {habit.Streak} Days", FontSize = 11 });
                        habit.CompletedToday = true;
                        CheckForStreaks(habit);
                }
            };

                if(habit.CompletedToday)
                {
                    habitLabel.BackgroundColor = Colors.Green;
                    formattedString.Spans.RemoveAt(formattedString.Spans.Count - 1);
                    formattedString.Spans.Add(new Span { Text = $"\nStreak: {habit.Streak} Days", FontSize = 11 });
                }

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
                    lbl.BackgroundColor = Color.FromArgb("#2F4858");
            }

            tappedLabel.BackgroundColor = Color.FromArgb("#B5DDE0");
        }
    }

    private async void EditButton_Pressed(object sender, EventArgs e)
    {
        if (selectedHabit == null) return;

        PersistHabits();
        navHabit["HabitToEdit"] = selectedHabit;
        await Shell.Current.GoToAsync(nameof(EditPage), navHabit);
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        if (!string.IsNullOrWhiteSpace(Services.CurrentUser) && allHabits.Count > 0)
        {
            PersistHabits();
            DisplayAllHabits();
        }

        if (quotes.Count == 0)
        {
            await LoadQuotes();
            ShowRandomQuote();

        }
    }

    protected override void OnDisappearing()
    {
        base.OnDisappearing();
        PersistHabits();
    }


    private async Task LoadQuotes()
    {
        try
        {
            using Stream fileString = await FileSystem.OpenAppPackageFileAsync("quotes.txt");
            using StreamReader reader = new StreamReader(fileString);

            string? line;
            while ((line = await reader.ReadLineAsync()) != null)
            {
                if (!string.IsNullOrWhiteSpace(line))
                {
                    quotes.Add(line.Trim());
                }
            }
        }
        catch (Exception ex)
        {
            await DisplayAlert("Error", $"Failed to load quotes: {ex.Message}", "OK");
        }
    }

    private void ShowRandomQuote()
    {
        if (quotes.Count > 0)
        {
            Random random = new Random();
            int index = random.Next(quotes.Count);
            WelcomeMessage.Text = quotes[index];
        }
    }

    private void CheckForStreaks(Habit habit)
    {

        switch (habit.Streak)
        {
            case 1:
                if (milestone1) { DisplayAlertAsync($"{habit.Name}", "You’ve completed your first habit!", "OK"); milestone1 = false; }
                break;
            case 7:
                if (milestone2) { DisplayAlertAsync($"{habit.Name}", "You’ve kept your streak up for an entire week, keep it up!", "OK"); milestone2 = false; }
                break;
            case 14:
                if (milestone3) { DisplayAlertAsync($"{habit.Name}", "You’ve achieved a 2 week streak! That is incredibly impressive!", "OK"); milestone3 = false; }
                break;
            case 30:
                if (milestone4) { DisplayAlertAsync($"{habit.Name}", "You’ve kept this streak going for an entire month! You’re on fire!", "OK"); milestone4 = false; }
                break;
            case 60:
                if (milestone5) { DisplayAlertAsync($"{habit.Name}", "You’ve kept this streak going for 2 entire months! You’re doing a great job!", "OK"); milestone5 = false; }
                break;
            case 90:
                if (milestone6) { DisplayAlertAsync($"{habit.Name}", "You’ve kept this streak going for 3 entire months! You’re doing an incredible job!", "OK"); milestone6 = false; }
                break;
            case 120:
                if (milestone7) { DisplayAlertAsync($"{habit.Name}", "You’ve kept this streak going for 4 entire months! You’re doing an amazing job!", "OK"); milestone7 = false; }
                break;
            case 150:
                if (milestone8) { DisplayAlertAsync($"{habit.Name}", "You’ve kept this streak going for 5 entire months! You’re doing a stupendous job!", "OK"); milestone8 = false; }
                break;
            case 180:
                if (milestone9) { DisplayAlertAsync($"{habit.Name}", "You’ve kept this streak going for 6 entire months! That’s half a year!", "OK"); milestone9 = false; }
                break;
            case 210:
                if (milestone10) { DisplayAlertAsync($"{habit.Name}", "You’ve kept this streak going for 7 entire months! You’re past the half-way point now! ", "OK"); milestone10 = false; } 
                break;
            case 240:
                if (milestone11) { DisplayAlertAsync($"{habit.Name}", "You’ve kept this streak going for 8 entire months! That’s incredibly impressive, you’re on absolute fire!", "OK"); milestone11 = false; }
                break;
            case 270:
                if (milestone12) { DisplayAlertAsync($"{habit.Name}", "You’ve kept this streak going for 9 entire months! That’s incredibly impressive, you’re doing an absolutely incredible job!", "OK"); milestone12 = false; } 
                break;
            case 300:
                if (milestone13) { DisplayAlertAsync($"{habit.Name}", "You’ve kept this streak going for 10 entire months! That’s incredibly impressive, you’re doing an absolutely amazing job!", "OK"); milestone13 = false; }
                break;
            case 330:
                if (milestone14) { DisplayAlertAsync($"{habit.Name}", "You’ve kept this streak going for 11 entire months! That’s incredibly impressive, you’re doing an absolutely stupendous job!", "OK"); milestone14 = false; }
                break;
            case 365:
                if (milestone15) { DisplayAlertAsync($"{habit.Name}", "The year long streak has been achieved! You’re unstoppable at this point! Keep up the amazing work!", "OK"); milestone15 = false; }
                break;
            case 730:
                if (milestone16) { DisplayAlertAsync($"{habit.Name}", "You’ve kept this streak going for 2 entire years! You're a habit master!", "OK"); milestone16 = false; }
                break;
        }
    }
    private async void DeleteButton_Pressed(object sender, EventArgs e)
    {
        if (selectedHabit == null)
        {
            await DisplayAlert("Error", "Please select a habit to delete.", "OK");
            return;
        }

        allHabits.Remove(selectedHabit);
        selectedHabit = null;
        PersistHabits();

        DisplayAllHabits();
        CheckforemptyHabits();

    }
}