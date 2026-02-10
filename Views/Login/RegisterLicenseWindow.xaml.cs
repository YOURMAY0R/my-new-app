using MyNewApp.ViewModels.Login;
using MyNewApp.Services;
using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace MyNewApp.Views.Login
{
    public partial class RegisterLicenseWindow : Window
    {
        private readonly RegisterLicenseViewModel _vm;

        public RegisterLicenseWindow()
        {
            InitializeComponent();

            var licenseService = new LicenseService(new ApiService());
            var systemService = new SystemService();
            _vm = new RegisterLicenseViewModel(licenseService, systemService);
            DataContext = _vm;

            // Attach paste events
            LicenseBox1.PreviewKeyDown += LicenseBox_PreviewKeyDown;
            LicenseBox2.PreviewKeyDown += LicenseBox_PreviewKeyDown;
            LicenseBox3.PreviewKeyDown += LicenseBox_PreviewKeyDown;
        }

        private void LicensePart_PreviewTextInput(object sender, TextCompositionEventArgs e)
        {
            if (!Regex.IsMatch(e.Text, "^[a-zA-Z0-9]$"))
            {
                e.Handled = true; // Block non-alphanumeric input
                return;
            }

            if (sender is not PasswordBox box) return;

            string newText = (box.Password + e.Text).ToUpper();

            if (newText.Length > 4)
            {
                box.Password = newText.Substring(0, 4);

                // Move focus to next box
                if (box == LicenseBox1) LicenseBox2.Focus();
                else if (box == LicenseBox2) LicenseBox3.Focus();
            }
            else
            {
                box.Password = newText;
            }

            UpdateViewModel();
            e.Handled = true;
        }

        // Handle paste
        private void LicenseBox_PreviewKeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.V && (Keyboard.Modifiers & ModifierKeys.Control) == ModifierKeys.Control)
            {
                if (sender is PasswordBox box)
                {
                    var clipboardText = Clipboard.GetText().ToUpper();
                    clipboardText = Regex.Replace(clipboardText, "[^A-Z0-9]", ""); // Only alphanumeric

                    if (string.IsNullOrEmpty(clipboardText))
                        return;

                    // Take max 12 characters
                    clipboardText = clipboardText.Length > 12 ? clipboardText.Substring(0, 12) : clipboardText;

                    // Fill boxes
                    LicenseBox1.Password = clipboardText.Length >= 4 ? clipboardText.Substring(0, 4) : clipboardText;
                    LicenseBox2.Password = clipboardText.Length >= 8 ? clipboardText.Substring(4, 4) :
                                           clipboardText.Length > 4 ? clipboardText.Substring(4) : string.Empty;
                    LicenseBox3.Password = clipboardText.Length >= 12 ? clipboardText.Substring(8, 4) :
                                           clipboardText.Length > 8 ? clipboardText.Substring(8) : string.Empty;

                    UpdateViewModel();
                    e.Handled = true;
                }
            }
        }

        private void UpdateViewModel()
        {
            _vm.LicensePart1 = LicenseBox1.Password;
            _vm.LicensePart2 = LicenseBox2.Password;
            _vm.LicensePart3 = LicenseBox3.Password;
        }
    }
}
