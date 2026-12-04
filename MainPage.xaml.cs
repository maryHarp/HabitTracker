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
                imageNumber++;
            }

            if (imageNumber == 1)
            {
                LogoImage.Source = "enter_name.png";
            }
            else if (imageNumber == 2)
            {
                LogoImage.Source = "enter_description.png";
            }
            else if (imageNumber == 3)
            {
                LogoImage.Source = "enter_days.png";
            }
            else if (imageNumber == 4)
            {
                LogoImage.Source = "add_habit.png";
            }
            else if (imageNumber == 5)
            {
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