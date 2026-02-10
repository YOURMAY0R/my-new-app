using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Data;

namespace MyNewApp.Converters
{
    public class PercentageToWidthConverter : IMultiValueConverter
    {
        public object Convert(object[] values, Type targetType, object parameter, CultureInfo culture)
        {
            if (values == null || values.Length < 2) return 0.0;

            if (!double.TryParse(values[0]?.ToString(), out var percent)) percent = 0.0;
            if (!double.TryParse(values[1]?.ToString(), out var totalWidth)) totalWidth = 0.0;

            // clamp percent 0..100
            percent = Math.Max(0, Math.Min(100, percent));
            return totalWidth * (percent / 100.0);
        }

        public object[] ConvertBack(object value, Type[] targetTypes, object parameter, CultureInfo culture)
            => throw new NotSupportedException();
    }
}
