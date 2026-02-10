using MyNewApp.Services;
using MyNewApp.Viewmodels.Login;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace MyNewApp.Views.Login
{
    public partial class LoginWindow : Window
    {
        public LoginWindow()
        {
            InitializeComponent();
            var vm = new LoginViewModel(new LoginService(new ApiService()));
            DataContext = vm;

            vm.RequestClose += () => this.Dispatcher.Invoke(this.Close);
        }

        private void PasswordBox_PasswordChanged(object sender, RoutedEventArgs e)
        {
            if (DataContext is LoginViewModel vm)
                vm.Password = ((PasswordBox)sender).Password;
        }

        private void VersionTextBlock_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            if (DataContext is LoginViewModel vm)
                vm.VersionClickCommand.Execute(null);
        }
    }
}
