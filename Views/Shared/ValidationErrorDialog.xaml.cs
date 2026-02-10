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

namespace MyNewApp.Views.Shared
{
    /// <summary>
    /// Interaction logic for ValidationErrorDialog.xaml
    /// </summary>
    public partial class ValidationErrorDialog : Window
    {
        public string ErrorMessages { get; set; }

        public ValidationErrorDialog(string messages)
        {
            InitializeComponent();
            ErrorMessages = messages;
            DataContext = this;
        }

        private void Ok_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }
    }
}
