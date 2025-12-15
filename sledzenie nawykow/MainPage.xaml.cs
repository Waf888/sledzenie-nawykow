using Plugin.LocalNotification;

namespace sledzenie_nawykow
{

    public partial class MainPage : ContentPage
    {
        int waterCount = 0;

        public MainPage()
        {
            InitializeComponent();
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
    }
}


