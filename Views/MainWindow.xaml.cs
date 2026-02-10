using MyNewApp.Constants;
using MyNewApp.Helpers;
using MyNewApp.Services;
using MyNewApp.ViewModels;
using MyNewApp.Views;
using MyNewApp.Views.Components;
using MyNewApp.Views.Login;
using MyNewApp.Views.Tables;
using MaterialDesignThemes.Wpf;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Data;
using System.Windows.Forms; // For NotifyIcon
using System.Windows.Threading;


namespace MyNewApp.Views
{
    public partial class MainWindow : Window, INotifyPropertyChanged
    {
        private NotifyIcon notifyIcon;
        private Page _currentPage;
        private ApiService _api;
        public MainWindowViewModel ViewModel { get; } = new MainWindowViewModel();
        public Page CurrentPage
        {
            get => _currentPage;
            set
            {
                _currentPage = value;
                OnPropertyChanged(nameof(CurrentPage));
            }
        }

        public ObservableCollection<MenuItemViewModel> AllMenuItems { get; set; }
        public ObservableCollection<IGrouping<string, MenuItemViewModel>> GroupedMenuItems { get; set; }

        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged(string name) =>
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));

        public MainWindow()
        {
            InitializeComponent();
            LoadPermissions();
            LoadMenus();

            //DataContext = this;
            this.DataContext = ViewModel;

            this.Title = Properties.Settings.Default.Version;

            _api = new ApiService();
            //DataContext = this;
            CollectionViewSource groupedMenus = (CollectionViewSource)FindResource("GroupedMenus");

        }

        protected override void OnClosed(EventArgs e)
        {
            notifyIcon?.Dispose();
            base.OnClosed(e);
        }
        private void SetActiveNav(ToggleButton activeButton)
        {
            foreach (var child in NavPanel.Children)
            {
                if (child is ToggleButton btn && btn != activeButton)
                    btn.IsChecked = false;
            }
            activeButton.IsChecked = true;
        }
    
        private void LoadPermissions()
        {
            var permissions = Properties.Settings.Default.Permissions;
            if (!string.IsNullOrEmpty(permissions))
            {
                PermissionModel.Permissions = JsonConvert.DeserializeObject<List<string>>(permissions);
            }
        }

        private void LoadMenus()
        {
            var menus = new List<MenuItemViewModel>
            {
                //PUT RequiredPermission = Permission.? inside the object if you want it to be permission based.
                new() { Title = "Create", IconKind = "AccountMultiplePlus", RequiredPermission = Permissions.WriteDummyMenu, Group = "Dummy Menu", Command = new RelayCommand(o => OpenPage("create_dummy_menu")) },
                new() { Title = "List", IconKind = "Table", Group = "Dummy Menu", Command = new RelayCommand(o => OpenPage("dummy_menu")) },
                new() { Title = "Dummy Menu", IconKind = "Table", Group = null, Command = new RelayCommand(o => OpenPage("dummy_menu1")) },               
            };

            var filtered = menus
                .Where(menu => string.IsNullOrEmpty(menu.RequiredPermission) || PermissionModel.HasPermission(menu.RequiredPermission))
                .ToList();

            ViewModel.AllMenuItems = new ObservableCollection<MenuItemViewModel>(filtered);

            ViewModel.GroupedMenuItems = new ObservableCollection<IGrouping<string, MenuItemViewModel>>(
                filtered
                    .Where(m => !string.IsNullOrWhiteSpace(m.Group))
                    .GroupBy(m => m.Group)
            );

        }

        public void OpenPage(string key)
        {
            switch (key)
            {
                case "dummy_menu":
                    CurrentPageHost.Content = new SamplesTable();
                    break;
                default:
                    CurrentPageHost.Content = null;
                    break;
            }
        }

        private async void Logout_Click(object sender, RoutedEventArgs e)
        {
            await PerformLogoutAsync();

            var login = new LoginWindow();
            login.Show();
            this.Close();

        }

        private bool _isLoggingOut = false;

        private async void MainWindow_Closing(object sender, CancelEventArgs e)
        {
            // Prevent double logout when clicking Logout button
            if (_isLoggingOut)
                return;

            _isLoggingOut = true;

            // Optionally delay closing until logout finishes
            e.Cancel = true;

            await PerformLogoutAsync();

            e.Cancel = false;
            this.Close();
        }

        private async Task PerformLogoutAsync()
        {
            try
            {
                dynamic logout = await _api.PostToEndpointAsync(null, "logout");

                Properties.Settings.Default.AccessToken = null;
                Properties.Settings.Default.Save();
            }
            catch
            {
                // swallow or log — don't block closing
            }
        }

    }
}
