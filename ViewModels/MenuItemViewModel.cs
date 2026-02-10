using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;

namespace MyNewApp.ViewModels
{
    public class MenuItemViewModel
    {
        public string Title { get; set; }
        public string IconKind { get; set; }
        public ICommand Command { get; set; }
        public string RequiredPermission { get; set; }
        public string Group { get; set; }
        public bool IsGroupHeader { get; internal set; }
        public ObservableCollection<MenuItemViewModel> Children { get; set; }


    }


}
