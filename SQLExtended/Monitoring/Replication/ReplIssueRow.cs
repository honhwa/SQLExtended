using System;

namespace SQLExtended.Monitoring.Replication
{

    /// <summary>One finding from <see cref="ReplDiagnostics"/>. Same shape and purpose as the Always On equivalent.</summary>
    internal sealed class ReplIssueRow
    {
        public ReplIssueSeverity Severity { get; set; }
        public string Area { get; set; }
        public string Subject { get; set; }
        public string Detail { get; set; }
        public string Recommendation { get; set; }

        public string SeverityText => Severity == ReplIssueSeverity.Critical ? "CRITICAL" : Severity == ReplIssueSeverity.Warning ? "WARNING" : "INFO";

        public bool IsUnhealthy => Severity == ReplIssueSeverity.Critical;
        public bool IsWarning => Severity == ReplIssueSeverity.Warning;
    }
}
