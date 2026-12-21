using System;
using System.Globalization;
using System.Windows.Data;

namespace SQLExtended.Monitoring.Replication
{

    /// <summary>
    /// A 0–1 fraction as a percentage, for how much of the retention window a subscription has used. Values above 1
    /// are kept rather than clamped: "140%" says something "100%" does not.
    /// </summary>
    internal sealed class ReplFractionConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value == null) return "—";

            double fraction = System.Convert.ToDouble(value, culture);
            if (double.IsNaN(fraction) || double.IsInfinity(fraction) || fraction < 0) return "—";

            double percent = fraction * 100d;
            if (percent < 0.1) return "<0.1%";
            return percent.ToString(percent < 10 ? "N1" : "N0", culture) + "%";
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture) => Binding.DoNothing;
    }
}
