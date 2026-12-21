using System;
using System.Globalization;
using System.Windows.Data;
using System.Windows.Media;

namespace SQLExtended.Monitoring.Replication
{

    /// <summary>Colours a diagnostic finding's severity. Same triad as the rest of the monitoring windows.</summary>
    internal sealed class ReplSeverityBrushConverter : IValueConverter
    {
        private static Brush Critical => Theme.ThemeManager.Get("SqlxBad");
        private static Brush Warning => Theme.ThemeManager.Get("SqlxWarn");
        private static Brush Information => Theme.ThemeManager.Get("SqlxGood");

        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is ReplIssueSeverity severity)
            {
                switch (severity)
                {
                    case ReplIssueSeverity.Critical: return Critical;
                    case ReplIssueSeverity.Warning: return Warning;
                    default: return Information;
                }
            }

            return Information;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture) => Binding.DoNothing;
    }
}
