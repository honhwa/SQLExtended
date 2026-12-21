using System;
using System.Collections.Generic;

namespace SQLExtended.Monitoring.AlwaysOn
{

    /// <summary>Everything one poll cycle collected. Assembled off the UI thread, then merged into the grids.</summary>
    internal sealed class AgSnapshot
    {
        public List<AgGroupRow> Groups { get; } = new List<AgGroupRow>();
        public List<AgReplicaRow> Replicas { get; } = new List<AgReplicaRow>();
        public List<AgDatabaseRow> Databases { get; } = new List<AgDatabaseRow>();
        public List<AgSeedingRow> Seeding { get; } = new List<AgSeedingRow>();
        public List<AgAutoSeedRow> AutoSeeding { get; } = new List<AgAutoSeedRow>();
        public List<AgClusterMemberRow> ClusterMembers { get; } = new List<AgClusterMemberRow>();
        public List<AgClusterNetworkRow> ClusterNetworks { get; } = new List<AgClusterNetworkRow>();
        public List<AgClusterNodeRow> ClusterNodes { get; } = new List<AgClusterNodeRow>();
        public List<AgListenerRow> Listeners { get; } = new List<AgListenerRow>();
        public List<AgRoutingRow> Routing { get; } = new List<AgRoutingRow>();
        public List<AgThroughputRow> Throughput { get; } = new List<AgThroughputRow>();
        public List<AgTransportRow> Transport { get; } = new List<AgTransportRow>();

        /// <summary>Derived by <see cref="AgDiagnostics"/> after collection, not read from a DMV.</summary>
        public List<AgIssueRow> Issues { get; } = new List<AgIssueRow>();

        /// <summary>The cluster hosting this instance, or null when cluster_type is NONE or the view is empty.</summary>
        public AgClusterInfo Cluster { get; set; }

        public string ServerName { get; set; }

        /// <summary>The login this poll ran as, per <c>SUSER_SNAME()</c>. Shown beside the server in the header.</summary>
        public string LoginName { get; set; }
        public DateTime CollectedAtLocal { get; set; }
        public TimeSpan Duration { get; set; }

        /// <summary>
        /// How many sections this poll read and how many of those failed, reported next to the timing. What the window
        /// covers varies with the release and the login's rights, so "9 sections in 212 ms" says considerably more
        /// about an empty tab than the duration alone.
        /// </summary>
        public int SectionsRead { get; set; }

        public int SectionsFailed { get; set; }

        /// <summary>
        /// Seconds between the two counter readings the rates were computed from, per the server's own ms_ticks.
        /// Null on the very first poll of a server, where the rate columns have no baseline to work from.
        /// </summary>
        public double? CounterIntervalSeconds { get; set; }

        /// <summary>The local replica's role, resolved once so callers do not re-scan the replica list.</summary>
        public string LocalRole { get; set; }

        /// <summary>
        /// Per-section failures. Each DMV section is collected independently so an unexpected schema
        /// difference on one view degrades that tab instead of blanking the whole dashboard.
        /// </summary>
        public List<string> Warnings { get; } = new List<string>();

        /// <summary>Set when HADR is off or the instance has no groups — the UI shows this instead of empty grids.</summary>
        public string UnavailableReason { get; set; }
        public bool IsAvailable => UnavailableReason == null;
    }
}
