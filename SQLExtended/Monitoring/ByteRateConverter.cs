using System;
using System.Globalization;
using System.Windows.Data;

namespace SQLExtended.Monitoring
{

    /// <summary>Formats a byte/sec rate for the seeding tab.</summary>
    internal sealed class ByteRateConverter : IValueConverter
    {
        private static readonly BytesConverter Bytes = new BytesConverter();

        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value == null) return "—";
            if (System.Convert.ToDouble(value, culture) <= 0) return "stalled";
            return Bytes.Convert(value, targetType, parameter, culture) + "/s";
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture) => Binding.DoNothing;
    }
}
