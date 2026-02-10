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
    public class ApiImageUrlConverter : IValueConverter
    {
        public string FallbackImage { get; set; } = "pack://application:,,,/Assets/CustomerDefault.jpg";

        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            try
            {
                if (value == null)
                    return new BitmapImage(new Uri(FallbackImage));

                string path = value.ToString();

                // If already absolute
                if (Uri.IsWellFormedUriString(path, UriKind.Absolute))
                    return new BitmapImage(new Uri(path));

                // Build base URL
                var baseUrl = Properties.Settings.Default.ApiUrl;
                if (baseUrl.EndsWith("/")) baseUrl = baseUrl.TrimEnd('/');
                baseUrl = baseUrl.Replace("/api/admin", "");

                if (!path.StartsWith("/"))
                    path = "/" + path;

                var fullUrl = $"{baseUrl}{path}";

                return new BitmapImage(new Uri(fullUrl));
            }
            catch
            {
                // fallback if invalid URL or missing file
                return new BitmapImage(new Uri(FallbackImage));
            }
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}
