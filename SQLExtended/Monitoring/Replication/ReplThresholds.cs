using System;
using System.Linq;

namespace SQLExtended.Monitoring.Replication
{

    /// <summary>
    /// The thresholds the replication rules judge against. Transactional replication normally runs a few seconds
    /// behind, so the warning level starts well above that — a rule that fires on a healthy topology teaches people
    /// to ignore the tab.
    /// </summary>
    internal sealed class ReplThresholds
    {
        /// <summary>End-to-end latency (log reader + distribution) that counts as degraded, then as broken.</summary>
        public double LatencyWarningSeconds { get; set; } = 60d;
        public double LatencyCriticalSeconds { get; set; } = 300d;

        /// <summary>
        /// Fraction of the distribution retention period a subscription may go without activity before it is
        /// reported. Past 1.0 the expiry job deactivates it and it needs reinitializing, so the default leaves room.
        /// </summary>
        public double ExpiryWarningFraction { get; set; } = 0.75d;

        /// <summary>Undelivered command count above which a backlog is reported. Only ever set by the on-demand load.</summary>
        public long PendingCommandWarning { get; set; } = 100_000L;
    }
}
