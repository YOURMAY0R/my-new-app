using MyNewApp.Models;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;

namespace MyNewApp.ViewModels.Base
{
    public interface IBaseTableViewModel
    {
        //ObservableCollection<object> FilteredItems { get; }
        IEnumerable FilteredItems { get; }
        ObservableCollection<BaseTableColumn> Columns { get; set; }
        ObservableCollection<FilterOption> FilterOptions { get; set; }

        string SearchText { get; set; }

        int CurrentPage { get; set; }
        int TotalPages { get; set; }

    }
}
