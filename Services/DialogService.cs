using MyNewApp.ViewModels;
using MyNewApp.Views.Shared;
using MaterialDesignThemes.Wpf;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyNewApp.Services
{
    public static class DialogService
    {
        public static async Task ShowConfirmationAsync(string title, string message, Action onConfirm, Action onCancel = null)
        {
            var vm = new ConfirmationDialogViewModel(onConfirm, onCancel)
            {
                Title = title,
                Message = message
            };

            await DialogHost.Show(new ConfirmationDialog { DataContext = vm }, "RootDialogHost");
        }

        public static async Task ShowSuccessAsync(string message)
        {
            var vm = new ConfirmationDialogViewModel(
                () => DialogHost.CloseDialogCommand.Execute(null, null),
                null)
            {
                Title = "Success",
                Message = message
            };

            await DialogHost.Show(new ConfirmationDialog { DataContext = vm }, "RootDialogHost");
        }

        public static async Task ShowErrorAsync(string message, string errorCode = null)
        {
            var displayMessage = string.IsNullOrWhiteSpace(errorCode)
                ? message
                : $"{message}\n\nError Code: {errorCode}";

            var vm = new
            {
                Message = displayMessage,
                ErrorCode = errorCode
            };

            await DialogHost.Show(new ErrorDialog { DataContext = vm }, "RootDialogHost");
        }

        public static async Task<string> ShowInputDialogAsync(string title, string message)
        {
            var dialog = new InputDialog(title, message);
            var result = await DialogHost.Show(dialog, "RootDialogHost");
            return result as string;
        }
    }

}
