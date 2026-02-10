using System;
using System.Globalization;
using System.Windows.Data;

namespace MyNewApp.Converters
{
    public class GroupIconConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            string groupName = value as string;

            return groupName switch
            {
                "Reports" => "FileChart",
                "For Approvals" => "Approval",
                "Employees" => "AccountTie",
                "Transactions" => "CashMultiple",
                "Reconciliation" => "BankCheck",
                _ => "Folder" // Default icon
            };
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
            => throw new NotImplementedException();
    }
}
