using System;
using System.Globalization;
using System.Windows.Data;

namespace Mobile_Operator.Converters
{
    public class DebtConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is decimal balance)
            {
                // Если баланс отрицательный - показываем задолженность как положительное число
                if (balance < 0)
                    return Math.Abs(balance).ToString("F2", culture);

                return "0.00 $"; // или string.Empty если хотите скрыть нулевую задолженность
            }
            return value;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}