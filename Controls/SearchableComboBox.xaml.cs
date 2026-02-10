using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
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
using System.Windows.Navigation;
using System.Windows.Shapes;
using System.Windows.Threading;

namespace MyNewApp.Controls
{
    /// <summary>
    /// Interaction logic for SearchableComboBox.xaml
    /// </summary>
    public partial class SearchableComboBox : UserControl, INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler PropertyChanged;

        private TextBox _editableTextBox;
        private bool _suppressFilter;

        public SearchableComboBox()
        {
            InitializeComponent();

            Loaded += SearchableComboBox_Loaded;
            Combo.SelectionChanged += Combo_SelectionChanged;
            Combo.PreviewKeyDown += Combo_PreviewKeyDown;
        }

        private void SearchableComboBox_Loaded(object sender, RoutedEventArgs e)
        {
            EnsureEditableTextBox();
        }

        private void EnsureEditableTextBox()
        {
            if (_editableTextBox != null) return;
            Combo.ApplyTemplate();
            _editableTextBox = Combo.Template.FindName("PART_EditableTextBox", Combo) as TextBox;
        }

        private void Combo_PreviewKeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Down)
            {
                if (!Combo.IsDropDownOpen && FilteredItems.Any())
                {
                    Combo.IsDropDownOpen = true;
                    e.Handled = true;
                }
            }
            else if (e.Key == Key.Enter)
            {
                // If an item is currently highlighted or selected, commit it.
                if (Combo.IsDropDownOpen && Combo.SelectedItem != null)
                {
                    CommitSelection(Combo.SelectedItem);
                    Combo.IsDropDownOpen = false;
                    e.Handled = true;
                }
            }
            else if (e.Key == Key.Escape)
            {
                Combo.IsDropDownOpen = false;
                e.Handled = true;
            }
        }

        private void Combo_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            // Use the ComboBox's SelectedItem (authoritative) rather than relying
            // on the UserControl DP which may update slightly later.
            var sel = Combo.SelectedItem;
            if (sel == null) return;
            CommitSelection(sel);
        }

        private void CommitSelection(object sel)
        {
            try
            {
                _suppressFilter = true;
                SelectedItem = sel;

                var display = GetDisplayValue(sel);
                if (SearchText != display)
                    SearchText = display;
            }
            finally
            {
                _suppressFilter = false;
            }

            // close dropdown and restore caret/selection in the editable textbox
            Combo.IsDropDownOpen = false;

            Dispatcher.BeginInvoke(new Action(() =>
            {
                EnsureEditableTextBox();
                if (_editableTextBox != null)
                {
                    _editableTextBox.CaretIndex = _editableTextBox.Text?.Length ?? 0;
                    _editableTextBox.SelectionLength = 0;
                    _editableTextBox.Focus();
                }
            }), DispatcherPriority.Input);
        }

        private string GetDisplayValue(object item)
        {
            if (item == null) return string.Empty;

            if (!string.IsNullOrEmpty(DisplayMemberPath))
            {
                var prop = item.GetType().GetProperty(DisplayMemberPath);
                if (prop != null)
                    return prop.GetValue(item)?.ToString() ?? string.Empty;
            }

            return item.ToString();
        }

        private string _searchText;
        public string SearchText
        {
            get => _searchText;
            set
            {
                if (_searchText == value) return;
                _searchText = value;
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(SearchText)));

                if (_suppressFilter) return;

                FilterItems();

                // open dropdown only when we have a non-empty search and results
                if (!string.IsNullOrWhiteSpace(_searchText))
                    Combo.IsDropDownOpen = FilteredItems.Any();
                else
                    Combo.IsDropDownOpen = false;

                // fix caret/selection so next typed character appends (not overwrite)
                Dispatcher.BeginInvoke(new Action(() =>
                {
                    EnsureEditableTextBox();
                    if (_editableTextBox != null)
                    {
                        _editableTextBox.CaretIndex = _editableTextBox.Text?.Length ?? 0;
                        _editableTextBox.SelectionLength = 0;
                    }
                }), DispatcherPriority.Input);
            }
        }

        public static readonly DependencyProperty ItemsSourceProperty =
            DependencyProperty.Register(nameof(ItemsSource), typeof(IEnumerable), typeof(SearchableComboBox),
                new PropertyMetadata(null, OnItemsSourceChanged));

        public IEnumerable ItemsSource
        {
            get => (IEnumerable)GetValue(ItemsSourceProperty);
            set => SetValue(ItemsSourceProperty, value);
        }

        public static readonly DependencyProperty DisplayMemberPathProperty =
            DependencyProperty.Register(nameof(DisplayMemberPath), typeof(string), typeof(SearchableComboBox), new PropertyMetadata(""));

        public string DisplayMemberPath
        {
            get => (string)GetValue(DisplayMemberPathProperty);
            set => SetValue(DisplayMemberPathProperty, value);
        }

        public static readonly DependencyProperty SelectedItemProperty =
    DependencyProperty.Register(
        nameof(SelectedItem),
        typeof(object),
        typeof(SearchableComboBox),
        new FrameworkPropertyMetadata(
            null,
            FrameworkPropertyMetadataOptions.BindsTwoWayByDefault,
            OnSelectedItemChanged));

        public object SelectedItem
        {
            get => GetValue(SelectedItemProperty);
            set => SetValue(SelectedItemProperty, value);
        }

        private static void OnSelectedItemChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            var control = (SearchableComboBox)d;

            // Only update if not being set by user interaction
            if (control._suppressFilter) return;

            var newItem = e.NewValue;
            if (newItem != null)
            {
                var display = control.GetDisplayValue(newItem);
                if (control.SearchText != display)
                {
                    control._suppressFilter = true;
                    control.SearchText = display;
                    control._suppressFilter = false;
                }

                // Update the ComboBox's SelectedItem to stay in sync
                control.Combo.SelectedItem = newItem;
            }
            else
            {
                control.SearchText = string.Empty;
                control.Combo.SelectedItem = null;
            }
        }

        private static void OnItemsSourceChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            var control = (SearchableComboBox)d;
            control.FilterItems();
        }

        private ObservableCollection<object> _filteredItems = new ObservableCollection<object>();
        public ObservableCollection<object> FilteredItems
        {
            get => _filteredItems;
            set
            {
                _filteredItems = value;
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(FilteredItems)));
            }
        }

        private void FilterItems()
        {
            FilteredItems.Clear();

            if (ItemsSource == null) return;
            var items = ItemsSource.Cast<object>();

            if (string.IsNullOrWhiteSpace(SearchText))
            {
                // empty search -> no dropdown results (you can change this to show all if desired)
                return;
            }

            var query = SearchText.Trim();

            // Suggested ordering: place items that start with the query first, then contains.
            var starts = items.Where(i =>
            {
                var v = GetDisplayValue(i);
                return v.IndexOf(query, StringComparison.OrdinalIgnoreCase) == 0;
            });

            var contains = items.Where(i =>
            {
                var v = GetDisplayValue(i);
                return v.IndexOf(query, StringComparison.OrdinalIgnoreCase) > 0;
            });

            foreach (var i in starts.Concat(contains))
                FilteredItems.Add(i);
        }

    }
}

