using System;
using System.Globalization;
using System.Windows.Data;
using System.Windows.Media;

namespace SQLExtended.Monitoring;

/// <summary>
/// Colours any of the HADR *_desc health/state strings. One converter covers synchronization_health_desc,
/// connected_state_desc, operational_state_desc, database_state_desc and synchronization_state_desc because
/// they share a vocabulary: the good value is HEALTHY / CONNECTED / ONLINE / SYNCHRONIZED, the warning value
/// is PARTIALLY_HEALTHY / SYNCHRONIZING, and anything else is bad.
/// </summary>
internal sealed class HealthBrushConverter : IValueConverter
{
    private static Brush Good => Theme.ThemeManager.Get("SqlxGood");
    private static Brush Warn => Theme.ThemeManager.Get("SqlxWarn");
    private static Brush Bad => Theme.ThemeManager.Get("SqlxBad");
    private static Brush Unknown => Theme.ThemeManager.Get("SqlxTextMuted");

    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        string state = value?.ToString();
        if (string.IsNullOrWhiteSpace(state)) return Unknown;

        switch (state.Trim().ToUpperInvariant())
        {
            case "HEALTHY":
            case "CONNECTED":
            case "ONLINE":
            case "SYNCHRONIZED":
            case "PRIMARY":
            case "NO_FAILURE":
            case "NONE":
                return Good;

            case "PARTIALLY_HEALTHY":
            case "SYNCHRONIZING":
            case "REVERTING":
            case "INITIALIZING":
            case "RESOLVING":
            case "ONLINE_IN_PROGRESS":
                return Warn;

            case "NOT_HEALTHY":
            case "DISCONNECTED":
            case "OFFLINE":
            case "NOT_SYNCHRONIZING":
            case "FAILED":
            case "FAILED_NO_QUORUM":
            case "SUSPENDED":
            case "RECOVERY_PENDING":
            case "RESTORING":
            case "ERROR":
                return Bad;

            default:
                return Unknown;
        }
    }

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture) => Binding.DoNothing;
}

/// <summary>Formats a KB count (the unit every HADR queue and rate column uses) as KB/MB/GB.</summary>
internal sealed class KilobytesConverter : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        if (value == null) return "—";
        double kb = System.Convert.ToDouble(value, culture);
        if (kb <= 0) return "0";
        if (kb >= 1024d * 1024d) return (kb / (1024d * 1024d)).ToString("N2", culture) + " GB";
        if (kb >= 1024d) return (kb / 1024d).ToString("N1", culture) + " MB";
        return kb.ToString("N0", culture) + " KB";
    }

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture) => Binding.DoNothing;
}
