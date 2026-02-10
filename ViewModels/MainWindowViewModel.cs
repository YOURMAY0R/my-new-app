using MyNewApp.Constants;
using MyNewApp.Helpers;
using MyNewApp.Models;
using MyNewApp.Services;
using MyNewApp.Views.Tables ;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace MyNewApp.ViewModels
{
    public class MainWindowViewModel : ObservableObject
    {
        public NotificationService Notifications => NotificationService.Instance;
        public ObservableCollection<MenuItemViewModel> MenuItems { get; } = new();

        private ObservableCollection<MenuItemViewModel> _allMenuItems;
        public ObservableCollection<MenuItemViewModel> AllMenuItems
        {
            get => _allMenuItems;
            set => SetProperty(ref _allMenuItems, value);
        }

        private ObservableCollection<IGrouping<string, MenuItemViewModel>> _groupedMenuItems;
        public ObservableCollection<IGrouping<string, MenuItemViewModel>> GroupedMenuItems
        {
            get => _groupedMenuItems;
            set => SetProperty(ref _groupedMenuItems, value);
        }

        private bool _isQueueOpen;
        public bool IsQueueOpen
        {
            get => _isQueueOpen;
            set => SetProperty(ref _isQueueOpen, value);
        }

        public ICommand ToggleQueueCommand { get; }
        public ICommand AddNotificationCommand { get; }

        public MainWindowViewModel()
        {
            ToggleQueueCommand = new Helpers.RelayCommand(_ => IsQueueOpen = !IsQueueOpen);
            ToggleReportQueueCommand = new CommunityToolkit.Mvvm.Input.RelayCommand(ToggleReportQueue);
        }


        private Page _currentPage;
        public Page CurrentPage
        {
            get => _currentPage;
            set => SetProperty(ref _currentPage, value);
        }

        private int _notificationCount;
        public int NotificationCount
        {
            get => _notificationCount;
            //set => SetProperty(ref _notificationCount, value);
            set
            {
                _notificationCount = value;
                OnPropertyChanged(nameof(NotificationCount));
            }
        }

        public ICommand RemoveNotificationCommand => new RelayCommand<NotificationItem>(RemoveNotification);

        private void RemoveNotification(NotificationItem item)
        {
            if (item != null)
            {
                NotificationService.Instance.RemoveNotification(item.Id);
            }
        }

        private bool _isReportQueueOpen;
        public bool IsReportQueueOpen
        {
            get => _isReportQueueOpen;
            set => SetProperty(ref _isReportQueueOpen, value);
        }

        public ICommand ToggleReportQueueCommand { get; }

        private void ToggleReportQueue()
        {
            IsReportQueueOpen = !IsReportQueueOpen;
        }
    }
}
