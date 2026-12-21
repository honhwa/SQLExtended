using System;
using System.Collections.Generic;

namespace SQLExtended.Monitoring.Jobs
{

    /// <summary>Everything one poll cycle collected. Assembled off the UI thread, then merged into the grid.</summary>
    internal sealed class JobsSnapshot
    {
        public List<JobRow> Jobs { get; } = new List<JobRow>();

        public string ServerName { get; set; }

        /// <summary>The login this poll ran as, per <c>SUSER_SNAME()</c>. Shown beside the server in the header.</summary>
        public string LoginName { get; set; }
        public DateTime CollectedAtLocal { get; set; }
        public TimeSpan Duration { get; set; }

        /// <summary>
        /// How many sections this poll read and how many of those failed, reported next to the timing. What the window
        /// covers varies with the release and the login's rights, so "3 sections in 212 ms" says considerably more
        /// about an empty column than the duration alone.
        /// </summary>
        public int SectionsRead { get; set; }

        public int SectionsFailed { get; set; }

        /// <summary>
        /// Per-section failures and the permission note. Each result set is read independently so an unexpected
        /// difference in one msdb table degrades a few columns instead of blanking the dashboard.
        /// </summary>
        public List<string> Warnings { get; } = new List<string>();

        /// <summary>Set when Agent is not installed or msdb is unreadable — the UI shows this instead of an empty grid.</summary>
        public string UnavailableReason { get; set; }
        public bool IsAvailable => UnavailableReason == null;
    }
}
