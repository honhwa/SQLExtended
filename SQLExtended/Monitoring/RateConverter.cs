using System;
using System.Globalization;
using System.Windows.Data;

namespace SQLExtended.Monitoring
{

    /// <summary>Formats a KB/sec rate. Zero is shown explicitly — a stalled rate is a finding, not a blank.</summary>
    internal sealed class RateConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value == null) return "—";
            double kb = System.Convert.ToDouble(value, culture);
            if (kb <= 0) return "0 KB/s";
            if (kb >= 1024d) return (kb / 1024d).ToString("N1", culture) + " MB/s";
            return kb.ToString("N0", culture) + " KB/s";
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture) => Binding.DoNothing;
    }
}
