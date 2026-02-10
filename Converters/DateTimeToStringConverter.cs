using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Data;

namespace MyNewApp.Converters
{
    public class DateTimeToStringConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is DateTime dt)
            {
                // Format as "MMM dd, yyyy" e.g. "Aug 11, 2025"
                return dt.ToString("MMM dd, yyyy", CultureInfo.InvariantCulture);
            }
            return ""; // or return "N/A" if you want a default string when null
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            // Usually not needed for display converters
            throw new NotImplementedException();
        }
    }
}
