using System;

namespace SQLExtended.Monitoring.Replication
{

    /// <summary>What this instance's role in replication is, and how the dashboard was able to read it.</summary
    internal sealed class ReplRole
    {
        public bool IsDistributor { get; set; }
        public bool IsPublisher { get; set; }
        public bool IsSubscriber { get; set; }

        /// <summary>The local distribution database, when this instance is the distributor.</summary>
        public string DistributionDatabase { get; set; }

        /// <summary>From sp_helpdistributor — may name a remote server this dashboard cannot read.</summary>
        public string DistributorName { get; set; }
        public double? MinDistributionRetentionHours { get; set; }
        public double? MaxDistributionRetentionHours { get; set; }
        public double? HistoryRetentionHours { get; set; }
    }
}
