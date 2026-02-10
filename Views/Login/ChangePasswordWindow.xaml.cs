using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using MyNewApp.Controls;
using MyNewApp.Services;

namespace MyNewApp.Views.Login
{
    /// <summary>
    /// Interaction logic for ChangePasswordWindow.xaml
    /// </summary>
    public partial class ChangePasswordWindow : Window
    {
        private readonly ApiService _api;
        private readonly string _otpToken;

        public bool Success { get; private set; }

        public ChangePasswordWindow(ApiService api, string otpToken)
        {
            InitializeComponent();
            _api = api;
            _otpToken = otpToken;
        }

        private async void Submit_Click(object sender, RoutedEventArgs e)
        {
            if (NewPasswordBox.Password != ConfirmPasswordBox.Password)
            {
                ModernMessageBox.Show("New passwords do not match", "Error");
                return;
            }

            dynamic result = await _api.ChangePasswordWithOtpAsync(
                _otpToken,
                OldPasswordBox.Password,
                NewPasswordBox.Password
            );

            if (result.success != true)
            {
                ModernMessageBox.Show((string)result.message ?? "Password change failed", "Error");
                return;
            }

            Success = true;
            Close();
        }

        private async void Cancel_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }
    }


}
