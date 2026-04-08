using Odis.Models;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.Text;

namespace Odis.Converters
{
    public class OrderStatusBGConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is Order order)
                return order.CreatedDate > DateTime.Now.AddMinutes(-5) ? Colors.MediumSeaGreen : Colors.OrangeRed;

            return value;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
            => throw new NotImplementedException();
    }
}
