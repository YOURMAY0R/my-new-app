using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Data;

namespace MyNewApp.Converters
{
    public class PageHighlightConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            int currentPage = (int)value;
            if (parameter is BindingExpression be && be.DataItem is int paramPage)
                return currentPage == paramPage ? Brushes.LightBlue : Brushes.White;

            if (parameter is int page)
                return currentPage == page ? Brushes.LightBlue : Brushes.White;

            return Brushes.White;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture) => throw new NotImplementedException();
    }

}
