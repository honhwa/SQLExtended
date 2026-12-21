using System;
using System.Collections.Generic;

namespace SQLExtended.Monitoring.Performance
{

    /// <summary>Everything one poll collected.</summary>
    internal sealed class PerfSnapshot
    {
        public PerfVitals Vitals { get; } = new PerfVitals();
        public List<PerfRequestRow> Requests { get; } = new List<PerfRequestRow>();
        public List<PerfBlockingRow> Blocking { get; } = new List<PerfBlockingRow>();
        public List<PerfWaitRow> Waits { get; } = new List<PerfWaitRow>();
        public List<PerfQueryRow> Queries { get; } = new List<PerfQueryRow>();
        public List<PerfFileRow> Files { get; } = new List<PerfFileRow>();

        public string ServerName { get; set; }

        /// <summary>The login this poll ran as, per <c>SUSER_SNAME()</c>. Shown beside the server in the header.</summary>
        public string LoginName { get; set; }
        public DateTime CollectedAtLocal { get; set; }
        public TimeSpan Duration { get; set; }

        /// <summary>
        /// How many sections this poll read and how many of those failed, reported next to the timing. What the window
        /// covers varies with the release and the login's rights, so "6 sections in 212 ms" says considerably more
        /// about an empty tab than the duration alone.
        /// </summary>
        public int SectionsRead { get; set; }

        public int SectionsFailed { get; set; }

        /// <summary>
        /// The Server info tab. Null on the polls that did not ask for it — it is collected on the first poll for a
        /// server and on an explicit Refresh, not on the timer.
        /// </summary>
        public PerfServerInfo ServerInfo { get; set; }

        /// <summary>Seconds covered by the delta columns. Null on the very first poll, before a baseline exists.</summary>
        public double? IntervalSeconds { get; set; }

        /// <summary>Per-section failures, so one unavailable DMV degrades one tab rather than the dashboard.</summary>
        public List<string> Warnings { get; } = new List<string>();
    }
}
