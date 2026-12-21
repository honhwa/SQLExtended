using System;
using System.Globalization;
using System.Windows.Data;
using System.Windows.Media;

namespace SQLExtended.Monitoring.Replication;

/// <summary>
/// Colours a replication agent's run status. Replication has its own vocabulary — Idle is healthy here, and an
/// idle agent is what a working continuous subscription looks like most of the time — so the shared
/// <c>HealthBrushConverter</c>, which knows the HADR <c>*_desc</c> strings, cannot be reused.
/// </summary>
internal sealed class ReplStatusBrushConverter : IValueConverter
{
    private static Brush Good => Theme.ThemeManager.Get("SqlxGood");
    private static Brush Active => Theme.ThemeManager.Get("SqlxHeading");
    private static Brush Warn => Theme.ThemeManager.Get("SqlxWarn");
    private static Brush Bad => Theme.ThemeManager.Get("SqlxBad");
    private static Brush Unknown => Theme.ThemeManager.Get("SqlxTextMuted");

    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        if (!(value is ReplRunStatus status)) return Unknown;

        switch (status)
        {
            // Idle and Succeeded are both the steady state of a working agent: a continuous distribution agent
            // sits Idle between batches, and a scheduled one reports Succeeded after each run.
            case ReplRunStatus.Idle:
            case ReplRunStatus.Succeeded:
                return Good;

            case ReplRunStatus.InProgress:
            case ReplRunStatus.Starting:
                return Active;

            case ReplRunStatus.Retrying:
                return Warn;

            case ReplRunStatus.Failed:
                return Bad;

            default:
                return Unknown;
        }
    }

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture) => Binding.DoNothing;
}

/// <summary>
/// Colours a subscription's status. Only three values, and only one of them is a problem — Inactive means the
/// subscription has expired and needs reinitializing, which is the most consequential word on the tab.
/// </summary>
internal sealed class ReplSubscriptionStatusBrushConverter : IValueConverter
{
    private static Brush Good => Theme.ThemeManager.Get("SqlxGood");
    private static Brush Bad => Theme.ThemeManager.Get("SqlxBad");
    private static Brush Unknown => Theme.ThemeManager.Get("SqlxTextMuted");

    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        string status = value?.ToString();
        if (string.IsNullOrWhiteSpace(status)) return Unknown;

        if (string.Equals(status, "Inactive", StringComparison.OrdinalIgnoreCase)) return Bad;
        if (string.Equals(status, "Active", StringComparison.OrdinalIgnoreCase)) return Good;
        return Unknown;
    }

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture) => Binding.DoNothing;
}
