using MyNewApp.Helpers;
using MyNewApp.Services;
using MyNewApp.ViewModels.Base;
using System;
using System.Diagnostics;
using System.Windows;
using System.Windows.Input;
using MyNewApp.Controls;

namespace MyNewApp.ViewModels.ApplicationSettings
{
    public class ApplicationSettingsViewModel : BaseViewModel
    {
        private readonly SystemService _systemService;
        private readonly LoginService _loginService;

        private string _accessToken;
        public string AccessToken
        {
            get => _accessToken;
            set { _accessToken = value; OnPropertyChanged(); }
        }

        public ICommand ShowLicenseCommand { get; }
        public ICommand ShowDevicesCommand { get; }
        public ICommand ShowInformationCommand { get; }
        public ICommand ExitAndRestartCommand { get; }

        private object _currentView;
        public object CurrentView
        {
            get => _currentView;
            set { _currentView = value; OnPropertyChanged(); }
        }

        public ApplicationSettingsViewModel(SystemService systemService, LoginService loginService, string accessToken)
        {
            _systemService = systemService;
            _loginService = loginService;
            AccessToken = accessToken;

            CurrentView = new InformationSettingsViewModel();

            ShowLicenseCommand = new RelayCommand(_ => CurrentView = new LicenseSettingsViewModel(AccessToken, _loginService));
            ShowInformationCommand = new RelayCommand(_ => CurrentView = new InformationSettingsViewModel());

            ExitAndRestartCommand = new RelayCommand(_ => ExitAndRestart());
        }

        private async void ExitAndRestart()
        {
            try
            {
                await DialogService.ShowConfirmationAsync(
                    $"Confirm Exit & Restart",
                    $"Are you sure you want to exit and restart application?",
                    onConfirm: async () =>
                    {
                        _systemService.Restart();
                    }
                );
            }
            catch (Exception ex)
            {
                ModernMessageBox.Show($"An error occurred while trying to restart the application:\n{ex.Message}", "Error");
            }
        }
    }
}
