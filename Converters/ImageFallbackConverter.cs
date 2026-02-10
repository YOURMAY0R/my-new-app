using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Data;
using System.Windows.Media.Imaging;

namespace MyNewApp.Converters
{
    public class ImageFallbackConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            string url = value as string;

            if (!string.IsNullOrEmpty(url))
            {
                try
                {
                    return new BitmapImage(new Uri(url));
                }
                catch
                {
                    // ignore and fallback
                }
            }

            // Return default embedded resource image:
            return new BitmapImage(new Uri("pack://application:,,,/Assets/NoImage.png"));
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture) =>
            throw new NotImplementedException();
    }



}
