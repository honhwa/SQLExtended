using System;

namespace SQLExtended.Monitoring.Performance
{

    /// <summary>Which column the Top Queries tab sorts and truncates by.</summary>
    internal enum PerfQueryMetric
    {
        AvgCpu,
        TotalCpu,
        AvgDuration,
        TotalDuration,
        AvgLogicalReads,
        TotalLogicalReads,
        ExecutionCount
    }
}
