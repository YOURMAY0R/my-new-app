using MyNewApp.Converters;
using MyNewApp.Helpers;
using MyNewApp.Models;
using MyNewApp.Properties;
using MyNewApp.Services;
using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Dynamic;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Input;
using MyNewApp.Controls;
using SystemFilesManagementInterface.Models;

namespace MyNewApp.ViewModels.Login
{
    public class RegisterLicenseViewModel : INotifyPropertyChanged
    {
        private readonly LicenseService _licenseService;
        private readonly SystemService _systemtService;


        public RegisterLicenseViewModel(LicenseService licenseService, SystemService systemtService)
        {
            _licenseService = licenseService;
            _systemtService = systemtService;
            RegisterCommand = new RelayCommand(async (_) => await RegisterLicense(), (_) => CanRegister);
        }

        private string _accessPass;
        public string AccessPass
        {
            get => _accessPass;
            set { _accessPass = value; OnPropertyChanged(); OnPropertyChanged(nameof(CanRegister)); }
        }

        private string _branchCode;
        public string BranchCode
        {
            get => _branchCode;
            set { _branchCode = value; OnPropertyChanged(); OnPropertyChanged(nameof(CanRegister)); }
        }

        private string _terminalNumber;
        public string TerminalNumber
        {
            get => _terminalNumber;
            set { _terminalNumber = value; OnPropertyChanged(); OnPropertyChanged(nameof(_terminalNumber)); }
        }

        private string _licensePart1;
        public string LicensePart1
        {
            get => _licensePart1;
            set { _licensePart1 = value; OnPropertyChanged(); OnPropertyChanged(nameof(LicenseKey)); OnPropertyChanged(nameof(CanRegister)); }
        }

        private string _licensePart2;
        public string LicensePart2
        {
            get => _licensePart2;
            set { _licensePart2 = value; OnPropertyChanged(); OnPropertyChanged(nameof(LicenseKey)); OnPropertyChanged(nameof(CanRegister)); }
        }

        private string _licensePart3;
        public string LicensePart3
        {
            get => _licensePart3;
            set { _licensePart3 = value; OnPropertyChanged(); OnPropertyChanged(nameof(LicenseKey)); OnPropertyChanged(nameof(CanRegister)); }
        }

        public string LicenseKey => $"{LicensePart1}{LicensePart2}{LicensePart3}";

        public bool CanRegister => !string.IsNullOrWhiteSpace(AccessPass)
                                   && !string.IsNullOrWhiteSpace(BranchCode)
                                   && !string.IsNullOrWhiteSpace(TerminalNumber)
                                   && LicenseKey.Length == 12;

        public ICommand RegisterCommand { get; }

        private async Task RegisterLicense()
        {
            dynamic register = await _licenseService.RegisterLicense(AccessPass, BranchCode, TerminalNumber, LicenseKey);

            if (register?.success)
            {
                await DialogService.ShowConfirmationAsync(
                    $"License Registered",
                    $"The application will now restart!",
                    onConfirm: async () =>
                    {
                        var expandoObj = register.data as ExpandoObject;
                        LicenseModel license = ModelMapper.ToModel<LicenseModel>(expandoObj);
                        Settings.Default.SecretKey = license.Secret;
                        Settings.Default.TerminalNumber = TerminalNumber;
                        Settings.Default.Save();

                        _systemtService.Restart();
                    }
                );
            }
            else
            {
                ModernMessageBox.Show("Registration Failed. Check your data.", "Failed Registration");
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;
        private void OnPropertyChanged([CallerMemberName] string propName = null)
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propName));
    }
}
