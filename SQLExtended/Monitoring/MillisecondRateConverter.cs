using System;
using System.Globalization;
using System.Windows.Data;

namespace SQLExtended.Monitoring
{

    /// <summary>
    /// Milliseconds accumulated per second of wall clock — what a cumulative wait-time counter means once it has been
    /// differenced. Deliberately never rescaled to seconds: "1.2 s/s" reads as a ratio and invites exactly the wrong
    /// reading, whereas "1,200 ms/s" stays what it is, the wait piling up each second across all transactions.
    /// </summary>
    internal sealed class MillisecondRateConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value == null) return "—";
            double ms = System.Convert.ToDouble(value, culture);
            if (double.IsNaN(ms) || double.IsInfinity(ms) || ms < 0) return "—";
            if (ms == 0) return "0";
            return (ms < 10 ? ms.ToString("N1", culture) : ms.ToString("N0", culture)) + " ms/s";
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture) => Binding.DoNothing;
    }
}
