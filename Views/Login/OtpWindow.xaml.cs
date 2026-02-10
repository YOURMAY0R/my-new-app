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
using SystemFilesManagementInterface.Interfaces;

namespace MyNewApp.Views.Login
{
    /// <summary>
    /// Interaction logic for OtpWindow.xaml
    /// </summary>
    public partial class OtpWindow : Window
    {
        private readonly IOtpService _otpService;
        private readonly string _username;
        private ApiService _api;

        public bool IsVerified { get; private set; } = false;

        public OtpWindow(IOtpService otpService, string username)
        {
            InitializeComponent();
            _otpService = otpService;
            _username = username;

            _api = new ApiService();
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            Otp1.Focus();
        }

        private void Otp_PreviewTextInput(object sender, TextCompositionEventArgs e)
        {
            e.Handled = !char.IsDigit(e.Text, 0);
        }

        private void Otp_TextChanged(object sender, TextChangedEventArgs e)
        {
            var tb = sender as TextBox;

            if (tb.Text.Length == 1)
            {
                tb.MoveFocus(new TraversalRequest(FocusNavigationDirection.Next));
            }
        }

        private void Otp_PreviewKeyDown(object sender, KeyEventArgs e)
        {
            var tb = sender as TextBox;

            if (e.Key == Key.Back && string.IsNullOrEmpty(tb.Text))
            {
                tb.MoveFocus(new TraversalRequest(FocusNavigationDirection.Previous));
            }
        }


        private async void Verify_Click(object sender, RoutedEventArgs e)
        {
            string otp =
                Otp1.Text +
                Otp2.Text +
                Otp3.Text +
                Otp4.Text +
                Otp5.Text +
                Otp6.Text;

            if (otp.Length != 6 || otp.Any(c => !char.IsDigit(c)))
            {
                ModernMessageBox.Show("Invalid OTP. Please enter a 6-digit numeric code.", "Invalid OTP");
                return;
            }

            bool valid = await _otpService.VerifyOtpAsync(_username, otp);

            if (valid)
            {
                IsVerified = true;
                this.Close();
            }
            else
            {
                ModernMessageBox.Show("Invalid OTP. Please try again.", "Invalid OTP");
                ClearOtp();
            }
        }

        private void ClearOtp()
        {
            Otp1.Clear();
            Otp2.Clear();
            Otp3.Clear();
            Otp4.Clear();
            Otp5.Clear();
            Otp6.Clear();

            Otp1.Focus();
        }

        private async void Cancel_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
            
        }
    }

}
