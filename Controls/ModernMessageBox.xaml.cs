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
using MyNewApp.ViewModels.Control;

namespace MyNewApp.Controls
{
    /// <summary>
    /// Interaction logic for ModernMessageBox.xaml
    /// </summary>
    public partial class ModernMessageBox : Window
    {
        private ModernMessageBoxViewModel _vm;

        private ModernMessageBox(
                Window owner,
                string title,
                string message,
                bool showCancel)
                    {
                        InitializeComponent();

                        _vm = new ModernMessageBoxViewModel(this, title, message, showCancel);
                        DataContext = _vm;

                        if (owner != null)
                            Owner = owner;
        }

        public static bool Show(
            string message,
            string title = "Message",
            bool showCancel = false)
                {
                    Window owner = Application.Current.Windows
                        .OfType<Window>()
                        .FirstOrDefault(w => w.IsActive);

                    var box = new ModernMessageBox(
                        owner,
                        title,
                        message,
                        showCancel
                    );

                    box.ShowDialog();
                    return box._vm.Result;
        }


    }

}
