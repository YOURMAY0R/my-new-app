using MyNewApp.Helpers;
using MaterialDesignThemes.Wpf;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;

namespace MyNewApp.ViewModels
{
    public class ConfirmationDialogViewModel
    {
        public string Title { get; set; }
        public string Message { get; set; }

        public ICommand ConfirmCommand { get; }
        public ICommand CancelCommand { get; }

        public ConfirmationDialogViewModel(Action onConfirm, Action onCancel)
        {
            ConfirmCommand = new RelayCommand(_ =>
            {
                onConfirm?.Invoke();
                DialogHost.CloseDialogCommand.Execute(null, null);
            });

            CancelCommand = new RelayCommand(_ =>
            {
                onCancel?.Invoke();
                DialogHost.CloseDialogCommand.Execute(null, null);
            });
        }
    }

}
