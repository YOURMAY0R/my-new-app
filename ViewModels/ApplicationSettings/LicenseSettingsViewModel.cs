using MyNewApp.Helpers;
using MyNewApp.Properties;
using MyNewApp.Services;
using MyNewApp.ViewModels.Base;
using System;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Input;
using MyNewApp.Controls;

namespace MyNewApp.ViewModels.ApplicationSettings
{
    public class LicenseSettingsViewModel : BaseViewModel
    {
        private readonly LoginService _loginService;

        private string _accessToken;
        public string AccessToken
        {
            get => _accessToken;
            set { _accessToken = value; OnPropertyChanged(); }
        }

        public string LicenseKey { get; set; }
        public string SecretKey { get; set; }

        public ICommand RevokeLicenseCommand { get; }

        public LicenseSettingsViewModel(string accessToken, LoginService loginService)
        {
            AccessToken = accessToken;
            _loginService = loginService;
            RevokeLicenseCommand = new RelayCommand(_ => RevokeLicense());
        }

        private async void RevokeLicense()
        {
            try
            {
                await DialogService.ShowConfirmationAsync(
                    $"Confirm License Revoke",
                    $"Are you sure you want to revoke the license of this application?",
                    onConfirm: async () =>
                    {
                        bool isConnected = await _loginService.DeveloperSessionAsync(AccessToken);

                        if (!isConnected)
                        {

                        }

                        Settings.Default.SecretKey = null;
                        Settings.Default.LastStartupDiagnostic = null;
                        Settings.Default.Save();

                        await Task.Delay(1000);
                        await DialogService.ShowSuccessAsync("License revoked successfully!");
                    },
                    onCancel: async () =>
                    {
                        await Task.Delay(1000);
                        await DialogService.ShowErrorAsync("License revoke cancelled!");
                    }
                );
            }
            catch (Exception ex)
            {
                ModernMessageBox.Show($"Failed to revoke license:\n{ex.Message}", "Error");
            }
        }
    }
}
