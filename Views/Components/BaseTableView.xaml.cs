using MyNewApp.ViewModels.Base;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Reflection;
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

namespace MyNewApp.Views.Components
{
    /// <summary>
    /// Interaction logic for BaseTableView.xaml
    /// </summary>
    public partial class BaseTableView : UserControl
    {
        public ObservableCollection<DataGridColumn> ExtraColumns { get; }
            = new ObservableCollection<DataGridColumn>();

        public BaseTableView()
        {
            InitializeComponent();
            Loaded += BaseTableView_Loaded;
        }

        public static readonly DependencyProperty RowDoubleClickCommandProperty =
            DependencyProperty.Register(
                nameof(RowDoubleClickCommand),
                typeof(ICommand),
                typeof(BaseTableView),
                new PropertyMetadata(null));

        public ICommand RowDoubleClickCommand
        {
            get => (ICommand)GetValue(RowDoubleClickCommandProperty);
            set => SetValue(RowDoubleClickCommandProperty, value);
        }

        private void DataGrid_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            // Walk up visual tree to check if double-click happened on a row
            DependencyObject dep = (DependencyObject)e.OriginalSource;
            while (dep != null && !(dep is DataGridRow))
            {
                dep = VisualTreeHelper.GetParent(dep);
            }

            if (dep is DataGridRow row)
            {
                var item = row.Item;
                if (RowDoubleClickCommand != null && RowDoubleClickCommand.CanExecute(item))
                {
                    RowDoubleClickCommand.Execute(item);
                    e.Handled = true;
                }
            }
        }

        private void BaseTableView_Loaded(object sender, RoutedEventArgs e)
        {
            if (DataContext is IBaseTableViewModel vm && vm.Columns != null)
            {
                // Completely reset columns first
                DataGrid.Columns.Clear();

                // Add base columns
                foreach (var column in vm.Columns)
                {
                    DataGrid.Columns.Add(new DataGridTextColumn
                    {
                        Header = column.Header,
                        Binding = new Binding(column.BindingPath)
                    });
                }

                // Add extra columns manually
                foreach (var col in ExtraColumns)
                {
                    DataGrid.Columns.Add(col);
                }

                    DataGrid.ItemsSource = vm.FilteredItems;
            }
        }
    }





}
