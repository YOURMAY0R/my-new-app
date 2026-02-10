using System.Windows;
using System.Windows.Media;
using System.Globalization;
using System;
using System.Windows.Data;

namespace MyNewApp.Converters
{
    public class StatusToBrushConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            string status = value as string;
            if (status == null) return Application.Current.FindResource("StatusWaitingBrush") as Brush;

            return status switch
            {
                "Pending" => Application.Current.FindResource("StatusPendingBrush") as Brush,
                "Approved" => Application.Current.FindResource("StatusApprovedBrush") as Brush,
                "Disapproved" => Application.Current.FindResource("StatusDisapprovedBrush") as Brush,
                "Waiting" => Application.Current.FindResource("StatusWaitingBrush") as Brush,
                _ => Application.Current.FindResource("StatusWaitingBrush") as Brush
            };
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
            => throw new NotImplementedException();
    }


}
