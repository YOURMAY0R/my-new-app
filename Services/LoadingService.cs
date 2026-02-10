using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyNewApp.Services
{
    public class LoadingService : INotifyPropertyChanged
    {
        public static LoadingService Instance { get; } = new LoadingService();
        public static LoadingService Global => Instance;

        private bool _isLoading;
        public bool IsLoading
        {
            get => _isLoading;
            set
            {
                _isLoading = value;
                OnPropertyChanged(nameof(IsLoading));
            }
        }

        private string _loadingMessage = "Loading, please wait...";
        public string LoadingMessage
        {
            get => _loadingMessage;
            set
            {
                _loadingMessage = value;
                OnPropertyChanged(nameof(LoadingMessage));
            }
        }

        public void Show(string message = "Loading, please wait...")
        {
            LoadingMessage = message;
            IsLoading = true;
        }

        public void Hide()
        {
            IsLoading = false;
            LoadingMessage = "Loading, please wait...";
        }

        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged(string name)
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }

}
