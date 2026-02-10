using MyNewApp.Services;
using MyNewApp.ViewModels.Loading;
using System.Windows;

namespace MyNewApp.Views.Loading
{
    public partial class StartupDiagnosticScreen : Window
    {
        public StartupDiagnosticScreen()
        {
            InitializeComponent();
            var vm = new StartupDiagnosticViewModel();
            DataContext = vm;

            // Subscribe to close request
            vm.RequestClose += () => this.Dispatcher.Invoke(this.Close);
        }
    }
}
