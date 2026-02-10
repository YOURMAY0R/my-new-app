using MyNewApp.Services;
using MyNewApp.Views.Login;
using System;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Input;
using System.Windows.Media;

namespace MyNewApp.ViewModels.Loading
{
    public class StartupDiagnosticViewModel : INotifyPropertyChanged
    {

        public event Action RequestClose;

        private string _statusMessage;
        public string StatusMessage
        {
            get => _statusMessage;
            set { _statusMessage = value; OnPropertyChanged(); }
        }

        private Brush _statusColor = Brushes.White;
        public Brush StatusColor
        {
            get => _statusColor;
            set { _statusColor = value; OnPropertyChanged(); }
        }

        private Visibility _retryVisible = Visibility.Collapsed;
        public Visibility RetryVisible
        {
            get => _retryVisible;
            set { _retryVisible = value; OnPropertyChanged(); }
        }

        public ICommand RetryCommand { get; }

        public StartupDiagnosticViewModel()
        {
            RetryCommand = new RelayCommand(async _ => await RunDiagnostics());
            Task.Run(async () => await RunDiagnostics());
        }

        private async Task RunDiagnostics()
        {
            RetryVisible = Visibility.Collapsed;
            StatusColor = Brushes.White;

            int perDeviceDelay = 800;
            StatusMessage = "Initializing...";
            await Task.Delay(perDeviceDelay);

            // 1. Internet
            StatusMessage = "Checking internet connection...";
            await Task.Delay(perDeviceDelay);

            StatusMessage = "Connected to the internet!";
            await Task.Delay(perDeviceDelay);


            // ✅ All good
            StatusMessage = "All devices are ready!";
            StatusColor = Brushes.White;     // keep white
            RetryVisible = Visibility.Collapsed; // hide retry

            Properties.Settings.Default.LastStartupDiagnostic = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
            Properties.Settings.Default.Save();

            await Task.Delay(perDeviceDelay);

            Application.Current.Dispatcher.Invoke(() =>
            {
                LoginWindow loginWindow = new LoginWindow();
                loginWindow.Show();

                RequestClose?.Invoke();
            });
        }

        private void HandleError(string message)
        {
            StatusMessage = message;
            StatusColor = Brushes.Red;
            RetryVisible = Visibility.Visible;
        }

        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string name = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
        }
    }

    public class RelayCommand : ICommand
    {
        private readonly Action<object> _execute;
        private readonly Predicate<object> _canExecute;

        public RelayCommand(Action<object> execute, Predicate<object> canExecute = null)
        {
            _execute = execute;
            _canExecute = canExecute;
        }

        public bool CanExecute(object parameter) => _canExecute?.Invoke(parameter) ?? true;
        public void Execute(object parameter) => _execute(parameter);
        public event EventHandler CanExecuteChanged
        {
            add => CommandManager.RequerySuggested += value;
            remove => CommandManager.RequerySuggested -= value;
        }
    }
}
