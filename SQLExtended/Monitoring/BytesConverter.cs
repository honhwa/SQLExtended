using System;
using System.Globalization;
using System.Windows.Data;

namespace SQLExtended.Monitoring
{

    /// <summary>Formats a raw byte count — used by the seeding tab, which reports bytes rather than KB.</summary>
    internal sealed class BytesConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value == null) return "—";
            double bytes = System.Convert.ToDouble(value, culture);
            string[] units = { "B", "KB", "MB", "GB", "TB" };
            int unit = 0;
            while (bytes >= 1024d && unit < units.Length - 1) { bytes /= 1024d; unit++; }
            return bytes.ToString(unit == 0 ? "N0" : "N2", culture) + " " + units[unit];
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture) => Binding.DoNothing;
    }
}
