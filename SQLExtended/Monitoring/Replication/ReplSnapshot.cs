using System;
using System.Collections.Generic;

namespace SQLExtended.Monitoring.Replication
{

    /// <summary>Everything one poll cycle collected. Assembled off the UI thread, then merged into the grids.</summary>
    internal sealed class ReplSnapshot
    {
        public List<ReplPublicationRow> Publications { get; } = new List<ReplPublicationRow>();
        public List<ReplSubscriptionRow> Subscriptions { get; } = new List<ReplSubscriptionRow>();
        public List<ReplAgentRow> Agents { get; } = new List<ReplAgentRow>();
        public List<ReplPublisherDatabaseRow> PublisherDatabases { get; } = new List<ReplPublisherDatabaseRow>();
        public List<ReplSubscriberDatabaseRow> SubscriberDatabases { get; } = new List<ReplSubscriberDatabaseRow>();
        public List<ReplIssueRow> Issues { get; } = new List<ReplIssueRow>();

        public ReplRole Role { get; set; } = new ReplRole();

        public string ServerName { get; set; }

        /// <summary>The login this poll ran as, per <c>SUSER_SNAME()</c>. Shown beside the server in the header.</summary>
        public string LoginName { get; set; }
        public DateTime CollectedAtLocal { get; set; }
        public TimeSpan Duration { get; set; }

        /// <summary>
        /// How many sections this poll read and how many of those failed, reported next to the timing. This dashboard
        /// reads three different databases with different rights needed for each, so "8 sections in 212 ms" says
        /// considerably more about an empty tab than the duration alone.
        /// </summary>
        public int SectionsRead { get; set; }

        public int SectionsFailed { get; set; }

        /// <summary>Per-section failures, so an unavailable table costs one tab rather than the dashboard.</summary>
        public List<string> Warnings { get; } = new List<string>();

        /// <summary>Set when replication is not configured here — the UI shows this instead of empty grids.</summary>
        public string UnavailableReason { get; set; }
        public bool IsAvailable => UnavailableReason == null;
    }
}
