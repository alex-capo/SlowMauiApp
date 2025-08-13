using Microsoft.Maui.Controls;
using System.Threading.Tasks;

namespace SlowMauiApp
{
    public partial class MainPage : ContentPage
    {
        public MainPage()
        {
            InitializeComponent();
            LoadData();
        }

        private async void LoadData()
        {
            // Simulate slow startup
            await Task.Delay(5000);
        }
    }
}