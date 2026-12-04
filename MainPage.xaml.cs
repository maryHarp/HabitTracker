namespace HabitTracker
{
    public partial class MainPage : ContentPage
    {
        int imageNumber = 0;
        public MainPage()
        {
            InitializeComponent();
            ImageRotation();
        }

        private void ImageRotation()
        {
            if (imageNumber == 6)
            {
                imageNumber = 1;
            }
            else
            {
                await DisplayAlertAsync("Error", "Please enter a name for your habit.", "OK");
                return;
                imageNumber++;
            }

            if (imageNumber == 1)
            {
                if (allHabits[i].Name == setName)
                {
                    await DisplayAlertAsync("Error", "Please enter a unique name for your habit.", "OK");
                    return;
                }
                LogoImage.Source = "enter_name.png";
            }
            else if (imageNumber == 2)
            {
                LogoImage.Source = "enter_description.png";
            }
            else if (imageNumber == 3)
            {
                await DisplayAlertAsync("Error", "Please enter a description for your habit.", "OK");
                return;
                LogoImage.Source = "enter_days.png";
            }
            else if (imageNumber == 4)
            {
                await DisplayAlertAsync("Error", "Please enter a number between 1 and 7 for your habit's frequency.", "OK");
                return;
                LogoImage.Source = "add_habit.png";
            }
            else if (imageNumber == 5)
            {
                bool isChecked = e.Value;

                if (isChecked)
                {
                    newHabit.Streak = newHabit.Streak + 1;
                    habit.BackgroundColor = Colors.Green;
                    formattedString.Spans.RemoveAt(formattedString.Spans.Count - 1);
                    formattedString.Spans.Add(new Span { Text = $"\nStreak: {newHabit.Streak} Days", FontSize = 11 });
                    switch (newHabit.Streak)
                    {
                        case 1:
                            DisplayAlertAsync($"{newHabit.Name}", "You’ve completed your first habit!", "OK");
                            break;
                        case 7:
                            DisplayAlertAsync($"{newHabit.Name}", "You’ve kept your streak up for an entire week, keep it up!", "OK");
                            break;
                        case 14:
                            DisplayAlertAsync($"{newHabit.Name}", "You’ve achieved a 2 week streak! That is incredibly impressive!", "OK");
                            break;
                        case 30:
                            DisplayAlertAsync($"{newHabit.Name}", "You’ve kept this streak going for an entire month! You’re on fire!", "OK");
                            break;
                        case 60:
                            DisplayAlertAsync($"{newHabit.Name}", "You’ve kept this streak going for 2 entire months! You’re doing a great job!", "OK");
                            break;
                        case 90:
                            DisplayAlertAsync($"{newHabit.Name}", "You’ve kept this streak going for 3 entire months! You’re doing an incredible job!", "OK");
                            break;
                        case 120:
                            DisplayAlertAsync($"{newHabit.Name}", "You’ve kept this streak going for 4 entire months! You’re doing an amazing job!", "OK");
                            break;
                        case 150:
                            DisplayAlertAsync($"{newHabit.Name}", "You’ve kept this streak going for 5 entire months! You’re doing a stupendous job!", "OK");
                            break;
                        case 180:
                            DisplayAlertAsync($"{newHabit.Name}", "You’ve kept this streak going for 6 entire months! That’s half a year!", "OK");
                            break;
                        case 210:
                            DisplayAlertAsync($"{newHabit.Name}", "You’ve kept this streak going for 7 entire months! You’re past the half-way point now! ", "OK");
                            break;
                        case 240:
                            DisplayAlertAsync($"{newHabit.Name}", "You’ve kept this streak going for 8 entire months! That’s incredibly impressive, you’re on absolute fire!", "OK");
                            break;
                        case 270:
                            DisplayAlertAsync($"{newHabit.Name}", "You’ve kept this streak going for 9 entire months! That’s incredibly impressive, you’re doing an absolutely incredible job!", "OK");
                            break;
                        case 300:
                            DisplayAlertAsync($"{newHabit.Name}", "You’ve kept this streak going for 10 entire months! That’s incredibly impressive, you’re doing an absolutely amazing job!", "OK");
                            break;
                        case 330:
                            DisplayAlertAsync($"{newHabit.Name}", "You’ve kept this streak going for 11 entire months! That’s incredibly impressive, you’re doing an absolutely stupendous job!", "OK");
                            break;
                        case 365:
                            DisplayAlertAsync($"{newHabit.Name}", "The year long streak has been achieved! You’re unstoppable at this point! Keep up the amazing work!", "OK");
                            break;
                        case 730:
                            DisplayAlertAsync($"{newHabit.Name}", "You’ve kept this streak going for 2 entire years! You're a habit master!", "OK");
                            break;
                    }
                    ;
                    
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

            Habits.Children.Add(habit);
            Habits.Children.Add(completed);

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
                LogoImage.Source = "habit_information.png";
            }
            else if (imageNumber == 6)
            {
                LogoImage.Source = "habit_complete.png";
            }

            Device.StartTimer(TimeSpan.FromSeconds(5), () =>
            {
                ImageRotation();
                return false;
            });
        }
        private async void OnLoginClicked(object? sender, EventArgs e)
        {
            await Shell.Current.GoToAsync(nameof(Login));
        }
        private async void OnSignUpClicked(object? sender, EventArgs e)
        {
            await Shell.Current.GoToAsync(nameof(SignUpPage));
        }
    }
}