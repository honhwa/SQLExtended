using System;
using System.Globalization;
using System.Windows.Data;

namespace SQLExtended.Monitoring
{

    /// <summary>
    /// A millisecond duration. Used for both I/O latency (single-digit ms matters, so sub-millisecond values keep
    /// a decimal) and accumulated wait time (where hours are common).
    /// </summary>
    internal sealed class MillisecondsConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value == null) return "—";
            double ms = System.Convert.ToDouble(value, culture);
            if (double.IsNaN(ms) || double.IsInfinity(ms) || ms < 0) return "—";
            if (ms == 0) return "0";
            if (ms < 10) return ms.ToString("N1", culture) + " ms";
            if (ms < 1000) return ms.ToString("N0", culture) + " ms";
            if (ms < 60000) return (ms / 1000d).ToString("N1", culture) + " s";
            if (ms < 3600000) return TimeSpan.FromMilliseconds(ms).ToString(@"m\m\ ss\s", culture);
            if (ms < 86400000) return TimeSpan.FromMilliseconds(ms).ToString(@"h\h\ mm\m", culture);
            return TimeSpan.FromMilliseconds(ms).ToString(@"d\d\ h\h", culture);
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture) => Binding.DoNothing;
    }
}
