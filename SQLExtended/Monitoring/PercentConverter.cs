using System;
using System.Globalization;
using System.Windows.Data;

namespace SQLExtended.Monitoring
{

    /// <summary>A 0–100 value as a percentage. Sub-0.1% collapses to "&lt;0.1%" rather than a misleading "0.0%".</summary>
    internal sealed class PercentConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value == null) return "—";
            double percent = System.Convert.ToDouble(value, culture);
            if (percent <= 0) return "0%";
            if (percent < 0.1) return "<0.1%";
            return percent.ToString("N1", culture) + "%";
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture) => Binding.DoNothing;
    }
}
