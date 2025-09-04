using System;
using System.Globalization;
using System.Windows.Data;

namespace Mobile_Operator
{
    public class DebtConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is decimal balance && balance < 0)
            {
                return Math.Abs(balance).ToString("C2");
            }
            return "0";
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}
