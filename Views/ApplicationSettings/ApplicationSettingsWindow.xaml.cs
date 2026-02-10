using MyNewApp.Services;
using MyNewApp.ViewModels.ApplicationSettings;
using System.Windows;

namespace MyNewApp.Views.ApplicationSettings
{
    public partial class ApplicationSettingsWindow : Window
    {
        public string AccessToken { get; private set; }

        public ApplicationSettingsWindow(string accessToken)
        {
            InitializeComponent();
            AccessToken = accessToken;

            DataContext = new ApplicationSettingsViewModel(new SystemService(), new LoginService(new ApiService()), accessToken);
        }
    }
}
