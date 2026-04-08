using Odis.Models;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace Odis.Converters
{
    public class ProductsTotalConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is OrderProduct orderProduct)
                return $"₡{orderProduct.Product.Price * orderProduct.Quantity}";
            return value;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
            => throw new NotImplementedException();
    }
}
