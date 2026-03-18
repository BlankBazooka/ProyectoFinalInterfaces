using System;
using System.Globalization;
using System.Windows.Data;

namespace Wiki.Helpers
{
    public class RutaImagenConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value == null) return null;
            return $"pack://application:,,,/images/{value}";
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}