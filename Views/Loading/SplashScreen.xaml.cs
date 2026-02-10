using System.Threading.Tasks;
using System.Windows;

namespace MyNewApp.Views.Loading
{
    public partial class SplashScreen : Window
    {
        public string LoadingText { get; set; } = "Loading";
        public string VersionText { get; set; }

        public SplashScreen()
        {
            InitializeComponent();
            VersionText = "Version " + Properties.Settings.Default.Version;
            DataContext = this;
            Loaded += SplashScreen_Loaded;
        }

        private async void SplashScreen_Loaded(object sender, RoutedEventArgs e)
        {
            await Task.Delay(3000); 
        }
    }
}
