using MyNewApp.ViewModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Controls;
using System.Windows;

namespace MyNewApp.Selectors
{
    public class MenuTemplateSelector : DataTemplateSelector
    {
        public DataTemplate GroupHeaderTemplate { get; set; }
        public DataTemplate ItemTemplate { get; set; }

        public override DataTemplate SelectTemplate(object item, DependencyObject container)
        {
            if (item is MenuItemViewModel vm && vm.IsGroupHeader)
                return GroupHeaderTemplate;
            return ItemTemplate;
        }
    }

}
