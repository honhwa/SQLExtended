using System;
using System.Globalization;
using System.Windows.Data;

namespace SQLExtended.Monitoring
{

    /// <summary>A per-second rate, e.g. batch requests/sec. Keeps a decimal below 10 so small rates stay legible.</summary>
    internal sealed class PerSecondConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value == null) return "—";
            double rate = System.Convert.ToDouble(value, culture);
            if (double.IsNaN(rate) || double.IsInfinity(rate) || rate < 0) return "—";
            return (rate < 10 ? rate.ToString("N1", culture) : rate.ToString("N0", culture)) + "/s";
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture) => Binding.DoNothing;
    }
}
