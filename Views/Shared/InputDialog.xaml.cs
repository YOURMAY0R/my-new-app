using MaterialDesignThemes.Wpf;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Printing;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace MyNewApp.Views.Shared
{
    /// <summary>
    /// Interaction logic for InputDialog.xaml
    /// </summary>
    public partial class InputDialog : UserControl
    {
        public InputDialog(string title, string message)
        {
            InitializeComponent();
            DataContext = this;
            Title = title;
            Message = message;
            Loaded += (s, e) => InputTextBox.Focus(); // Auto-focus on input
        }

        public string Title { get; }
        public string Message { get; }

        private string _responseText;
        public string ResponseText
        {
            get => _responseText;
            set
            {
                _responseText = value;
                // Notify UI of the change
                OnPropertyChanged(nameof(ResponseText));
            }
        }

        protected void OnPropertyChanged(string name)
        {
            Dispatcher.Invoke(() =>
            {
                var handler = PropertyChanged;
                handler?.Invoke(this, new System.ComponentModel.PropertyChangedEventArgs(name));
            });
        }

        public event System.ComponentModel.PropertyChangedEventHandler PropertyChanged;

        private void OkButton_Click(object sender, RoutedEventArgs e)
        {
            DialogHost.CloseDialogCommand.Execute(ResponseText, null);
        }

        private void CancelButton_Click(object sender, RoutedEventArgs e)
        {
            DialogHost.CloseDialogCommand.Execute(null, null);
        }
    }
}
