using System;
using System.Globalization;
using System.Windows.Data;

namespace SQLExtended.Monitoring
{

    /// <summary>Formats a second count as a compact duration — the RPO/RTO estimates and seeding ETA.</summary>
    internal sealed class SecondsConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value == null) return "—";
            double seconds = System.Convert.ToDouble(value, culture);
            if (double.IsNaN(seconds) || double.IsInfinity(seconds) || seconds < 0) return "—";
            if (seconds < 1) return "<1s";
            if (seconds < 60) return seconds.ToString("N0", culture) + "s";
            if (seconds < 3600) return TimeSpan.FromSeconds(seconds).ToString(@"m\m\ ss\s", culture);
            if (seconds < 86400) return TimeSpan.FromSeconds(seconds).ToString(@"h\h\ mm\m", culture);
            return TimeSpan.FromSeconds(seconds).ToString(@"d\d\ h\h", culture);
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture) => Binding.DoNothing;
    }
}
