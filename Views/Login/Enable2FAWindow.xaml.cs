using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Linq;
using System.Net.Http;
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
    /// Interaction logic for Enable2FAWindow.xaml
    /// </summary>
    public partial class Enable2FAWindow : Window
    {
        private readonly HttpClient _client = new();
        private ApiService _api;
        private readonly string _otpToken;
        private string _setupKey;
        public bool IsVerified { get; private set; }
        public Enable2FAWindow(string qrBase64, string otpToken, string setupKey)
        {
            InitializeComponent();

            var base64 = qrBase64.Replace("data:image/png;base64,", "");
            var bytes = Convert.FromBase64String(base64);

            using var ms = new MemoryStream(bytes);

            var image = new BitmapImage();
            image.BeginInit();
            image.StreamSource = ms;
            image.CacheOption = BitmapCacheOption.OnLoad;
            image.EndInit();

            QrImage.Source = image;

            _api = new ApiService();
            _otpToken = otpToken;
            _setupKey = setupKey;

            SecretTextBox.Text = _setupKey;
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

        private async void Activate_Click(object sender, RoutedEventArgs e)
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
                ModernMessageBox.Show("Invalid OTP format. Please enter a 6-digit numeric OTP.");
                return;
            }

            dynamic response = await _api.PostToEndpointAsync(new
            {
                otp_token = _otpToken,
                otp = otp
            }, "admin/confirm-2fa");

            if (response.success)
            {
                IsVerified = true;
                ModernMessageBox.Show("2FA Enabled successfully!", "Success");
                Close();
            }
            else
            {
                ModernMessageBox.Show(response.message ?? "Invalid OTP", "OTP Failed");
            }
        }

        //private async void Enable2FAwindow_Closing(object sender, CancelEventArgs e)
        //{
        //    this.Close();
        //}
    }

}
