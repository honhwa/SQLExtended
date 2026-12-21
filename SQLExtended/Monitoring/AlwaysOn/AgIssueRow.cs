using System;

namespace SQLExtended.Monitoring.AlwaysOn
{

    /// <summary>
    /// One finding from <see cref="AgDiagnostics"/>: a rule that fired, what it fired about, and what to do.
    ///
    /// The grids show state; this says whether that state is a problem. Some of the worst Always On conditions are
    /// invisible in any single grid because they are a *combination* — an automatic-failover pair whose secondary is
    /// merely SYNCHRONIZING looks fine on both the Replicas and Databases tabs, and means the cluster cannot fail
    /// over right now.
    /// </summary>
    internal sealed class AgIssueRow
    {
        public AgIssueSeverity Severity { get; set; }

        /// <summary>Which part of the configuration the finding came from — Cluster, Replica, Database, Listener…</summary>
        public string Area { get; set; }

        /// <summary>What it is about: an AG name, a replica, "AG / database on replica".</summary>
        public string Subject { get; set; }

        /// <summary>The finding, in one sentence.</summary>
        public string Detail { get; set; }

        /// <summary>What to do about it, or what it means if nothing needs doing.</summary>
        public string Recommendation { get; set; }

        public string SeverityText => Severity == AgIssueSeverity.Critical ? "CRITICAL" : Severity == AgIssueSeverity.Warning ? "WARNING" : "INFO";

        // Row tinting: the shared grid style keys off these two names.
        public bool IsUnhealthy => Severity == AgIssueSeverity.Critical;
        public bool IsWarning => Severity == AgIssueSeverity.Warning;
    }
}
