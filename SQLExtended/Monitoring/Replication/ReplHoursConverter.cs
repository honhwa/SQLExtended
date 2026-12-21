using System;
using System.Globalization;
using System.Windows.Data;

namespace SQLExtended.Monitoring.Replication
{

    /// <summary>
    /// Formats an hour count as a duration. Distribution retention and "time since last activity" are both in hours,
    /// and a bare "37.4" in a column headed Retention is not something anyone should have to interpret.
    /// </summary>
    internal sealed class ReplHoursConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value == null) return "—";

            double hours = System.Convert.ToDouble(value, culture);
            if (double.IsNaN(hours) || double.IsInfinity(hours) || hours < 0) return "—";

            double seconds = hours * 3600d;
            if (seconds < 60) return "<1m";
            if (seconds < 3600) return TimeSpan.FromSeconds(seconds).ToString(@"m\m", culture);
            if (seconds < 86400) return TimeSpan.FromSeconds(seconds).ToString(@"h\h\ mm\m", culture);
            return TimeSpan.FromSeconds(seconds).ToString(@"d\d\ h\h", culture);
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture) => Binding.DoNothing;
    }
}
