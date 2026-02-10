using CommunityToolkit.Mvvm.Input;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Input;

namespace MyNewApp.ViewModels.Control
{
    public class ModernMessageBoxViewModel
    {
        public string Title { get; }
        public string Message { get; }
        public bool ShowCancel { get; }

        public ICommand OkCommand { get; }
        public ICommand CancelCommand { get; }

        public bool Result { get; private set; }

        public ModernMessageBoxViewModel(Window window, string title, string message, bool showCancel)
        {
            Title = title;
            Message = message;
            ShowCancel = showCancel;

            OkCommand = new RelayCommand(() =>
            {
                Result = true;
                window.Close();
            });

            CancelCommand = new RelayCommand(() =>
            {
                Result = false;
                window.Close();
            });
        }
    }

}
