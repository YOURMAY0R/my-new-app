using Microsoft.VisualBasic.Logging;
using System;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Input;
using MyNewApp.Controls;
using MyNewApp.Helpers;
using MyNewApp.Properties;
using MyNewApp.Services;
using MyNewApp.Views;
using MyNewApp.Views.Login;

namespace MyNewApp.Viewmodels.Login
{
    public class LoginViewModel : INotifyPropertyChanged
    {
        public event Action RequestClose;
        private ApiService _api;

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

        public LoginViewModel(ILoginService loginService)
        {
            _loginService = loginService;
            _api = new ApiService();
            LoginCommand = new RelayCommand(async _ => await LoginAsync());
            VersionClickCommand = new RelayCommand(_ => VersionClicked());
        }

        private async Task LoginAsync()
        {
            if (string.IsNullOrWhiteSpace(Username) || string.IsNullOrWhiteSpace(Password))
            {
                ModernMessageBox.Show(
                    "Please enter username and password.",
                    "Login Failed"
                );
                return;
            }

            var loginResult = await _loginService.LoginAsync(Username, Password);

            if (!loginResult.Success)
            {
                //MessageBox.Show("Login failed.");
                return;
            }

            string otpToken = loginResult.OtpToken;

            if (loginResult.MustChangePassword)
            {
                var pwd = new ChangePasswordWindow(_api, otpToken);
                pwd.ShowDialog();

                if (!pwd.Success) {
                    ModernMessageBox.Show(
                           "Password change cancelled.",
                           "Change Password"
                       );
                    await CancelLoginAsync(otpToken);
                    return;
                }                   
            }

            // User must have OTP now
            if (!loginResult.TwoFactorEnabled)
            {
                // 1️⃣ Force enrollment
                var setup = await _loginService.Get2FAEnrollmentAsync(otpToken);
                string setupKey = setup.Secret;
                var qrWindow = new Enable2FAWindow(setup.QrImage, otpToken, setupKey);
                qrWindow.ShowDialog();

                if (!qrWindow.IsVerified)
                {
                    ModernMessageBox.Show(
                        "Two-Factor setup cancelled."
                    );
                    await CancelLoginAsync(otpToken);
                    return;
                }
            }

            // 2️⃣ Always verify OTP (both new and existing users)
            var otpWindow = new OtpWindow(new OtpService(), otpToken);
            otpWindow.ShowDialog();

            if (!otpWindow.IsVerified)
            {
                ModernMessageBox.Show(
                    "OTP verification failed.",
                    "OTP Failed"
                );

                await CancelLoginAsync(otpToken);
                return;
            }

            // 3️⃣ Token is now guaranteed
            var mainWindow = new MainWindow();
            Application.Current.Windows[0]?.Close();
            mainWindow.Show();
        }

        private async Task CancelLoginAsync(string otpToken)
        {
            if (string.IsNullOrWhiteSpace(otpToken))
                return;

            var data = new
            {
                otp_token = otpToken
            };

            await _api.PostToEndpointAsync(data, "cancel-login");
        }

        private void VersionClicked()
        {
            _versionClickCount++;
            if (_versionClickCount >= 5)
            {
                _versionClickCount = 0;

                Application.Current.Dispatcher.Invoke(() =>
                {
                    DeveloperWindow developerWindow = new DeveloperWindow();
                    developerWindow.Show();

                    RequestClose?.Invoke();
                });
            }
        }

        #region INotifyPropertyChanged
        public event PropertyChangedEventHandler PropertyChanged;
        private void OnPropertyChanged([CallerMemberName] string propertyName = null)
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        #endregion
    }
}
