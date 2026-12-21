using System;
using System.Globalization;
using System.Windows.Data;

namespace SQLExtended.Monitoring
{

    /// <summary>Local time-of-day with date only when it is not today, so the grids stay narrow.</summary>
    internal sealed class TimestampConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (!(value is DateTime when)) return "—";
            if (when == default) return "—";
            return when.Date == DateTime.Today ? when.ToString("HH:mm:ss", culture) : when.ToString("yyyy-MM-dd HH:mm:ss", culture);
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture) => Binding.DoNothing;
    }
}
