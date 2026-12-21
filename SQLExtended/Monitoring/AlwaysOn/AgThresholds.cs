using System;
using System.Linq;

namespace SQLExtended.Monitoring.AlwaysOn
{

    /// <summary>
    /// The thresholds the diagnostic rules judge against. Defaults are deliberately conservative — a rule that
    /// fires on a healthy production system trains people to ignore the tab.
    /// </summary>
    internal sealed class AgThresholds
    {
        /// <summary>Estimated data loss (send queue ÷ send rate) that counts as degraded, then as broken.</summary>
        public double RpoWarningSeconds { get; set; } = 60d;
        public double RpoCriticalSeconds { get; set; } = 300d;

        /// <summary>secondary_lag_seconds above this is a warning. Only meaningful where the column exists.</summary>
        public double SecondaryLagWarningSeconds { get; set; } = 60d;

        /// <summary>Queue sizes, in KB, above which a queue is called out on its own rather than only via the RPO estimate.</summary>
        public long SendQueueWarningKb { get; set; } = 100_000L;
        public long RedoQueueWarningKb { get; set; } = 100_000L;

        /// <summary>Added commit latency per transaction, in milliseconds, before synchronous commit is called expensive.</summary>
        public double CommitDelayWarningMs { get; set; } = 20d;
    }
}
