using System;
using System.Globalization;
using System.Windows;
using System.Windows.Data;
using Assignment.Services;

namespace Assignment.Converters
{
    public class PriorityToBrushConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is int priority && priority >= 1 && priority <= 3)
                return PriorityColors.GetBrush(priority);

            return DependencyProperty.UnsetValue;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
            => throw new NotSupportedException();
    }
}
