using System;

namespace SQLExtended.Monitoring.Replication
{

    /// <summary>How badly a diagnostic finding wants attention. Ordered so a plain sort puts the worst first.</summary>
    internal enum ReplIssueSeverity
    {
        Critical = 0,
        Warning = 1,
        Information = 2
    }
}
