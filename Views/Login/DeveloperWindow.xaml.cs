using MyNewApp.Services;
using MyNewApp.Viewmodels.Login;
using MyNewApp.Services;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace MyNewApp.Views.Login
{
    public partial class DeveloperWindow : Window
    {
        public DeveloperWindow()
        {
            InitializeComponent();
            DataContext = new DeveloperViewModel(new LoginService(new ApiService()));
        }

        private void PasswordBox_PasswordChanged(object sender, RoutedEventArgs e)
        {
            if (DataContext is DeveloperViewModel vm)
                vm.Password = ((PasswordBox)sender).Password;
        }
    }
}
