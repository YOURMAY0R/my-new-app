using MyNewApp.Helpers;
using MyNewApp.Models;
using MyNewApp.Properties;
using MyNewApp.Services;
using MyNewApp.Views;
using MyNewApp.Views.Loading;
using MyNewApp.Views.Login;
using System;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Input;
using MyNewApp.Views.ApplicationSettings;
using MyNewApp.Controls;

namespace MyNewApp.Viewmodels.Login
{
    public class DeveloperViewModel: INotifyPropertyChanged
    {
        public event Action RequestClose;

        private readonly ILoginService _loginService;
        private int _versionClickCount = 0;

        private string _username;
        public string Username
        {
            get => _username;
            set { _username = value; OnPropertyChanged(); }
        }

        private string _password;
        public string Password
        {
            get => _password;
            set { _password = value; OnPropertyChanged(); }
        }

        public string Version => Settings.Default.Version;

        public ICommand LoginCommand { get; }
        public ICommand VersionClickCommand { get; }

        public DeveloperViewModel(ILoginService loginService)
        {
            _loginService = loginService;

            LoginCommand = new RelayCommand(async _ => await DeveloperLoginAsync());
        }

        private async Task DeveloperLoginAsync()
        {
            if (string.IsNullOrWhiteSpace(Username) || string.IsNullOrWhiteSpace(Password))
            {
                ModernMessageBox.Show("Please enter username and password.", "Failed");
                return;
            }

            Auth response = await _loginService.DeveloperLoginAsync(Username, Password);

            if (string.IsNullOrEmpty(response.AccessToken))
            {
                // Access token exists
            }

            string token = response.AccessToken;

            ApplicationSettingsWindow applicationSettingsWindow = new ApplicationSettingsWindow(token);
            applicationSettingsWindow.Show();
        }

        #region INotifyPropertyChanged
        public event PropertyChangedEventHandler PropertyChanged;
        private void OnPropertyChanged([CallerMemberName] string propertyName = null)
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        #endregion
    }
}
