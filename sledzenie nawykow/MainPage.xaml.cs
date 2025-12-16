using Plugin.LocalNotification;

namespace sledzenie_nawykow
{

    public partial class MainPage : ContentPage
    {
        int waterCount = 0;

        public MainPage()
        {
            InitializeComponent();
            RequestPermission();
        }

        void OnAddWaterClicked(object sender, EventArgs e)
        {
            waterCount++;

            WaterLabel.Text = $"Wypite szklanki: {waterCount}";

            if (waterCount == 1)
                BottleImage.Source = "butelka1.png";
            else if (waterCount == 2)
                BottleImage.Source = "butelka2.png";
            else if (waterCount == 3)
                BottleImage.Source = "butelka3.png";
            else if (waterCount == 4)
                BottleImage.Source = "butelka4.png";
            else if (waterCount == 5)
                BottleImage.Source = "butelka5.png";
            else if (waterCount == 6)
                BottleImage.Source = "butelka6.png";
            else if (waterCount == 7)
                BottleImage.Source = "butelka7.png";
            else if (waterCount >= 8)
                BottleImage.Source = "butelka8.png";
        }

        private void ResetButton(object sender, EventArgs e)
        {
            waterCount=0;
            WaterLabel.Text = $"Wypite szklanki: {waterCount}";
            BottleImage.Source = "butelka0.png";
        }


        async void RequestPermission()
        {
            await LocalNotificationCenter.Current.RequestNotificationPermission();
        }

        void OnShowNotificationClicked(object sender, EventArgs e)
        {
            var notification = new NotificationRequest
            {
                NotificationId = 100,
                Title = "Pij wodę!",
                Description = "Napełnij szklankę wodą i ją wypij",
                Schedule = new NotificationRequestSchedule
                {
                    NotifyTime = DateTime.Now.AddSeconds(2)
                }
            };

            LocalNotificationCenter.Current.Show(notification);
        }

        void ShowDailyNotification(object sender, EventArgs e)
        {
            var notification = new NotificationRequest
            {
                NotificationId = 102,
                Title = "Nawyki",
                Description = "Pij wodę",

                Schedule = new NotificationRequestSchedule
                {
                    NotifyTime = DateTime.Today.AddDays(0).AddHours(0).AddMinutes(0).AddSeconds(4),

                    RepeatType = NotificationRepeat.Daily
                }
            };

            LocalNotificationCenter.Current.Show(notification);
        }

        void OnScheduleNotificationClicked(object sender, EventArgs e)
        {
            var selectedDate = datePicker.Date;

            var selectedTime = timePicker.Time;

            var notifyDateTime = selectedDate.Add(selectedTime);

            var notification = new NotificationRequest
            {
                NotificationId = 200,
                Title = "Wypij wodę!",
                Description = $"Napełnij szklankę wodą i ją wypij",

                Schedule = new NotificationRequestSchedule
                {
                    NotifyTime = notifyDateTime
                }
            };

            LocalNotificationCenter.Current.Show(notification);
        }
    }
}


