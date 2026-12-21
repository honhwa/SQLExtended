using System;
using System.Collections.Generic;

namespace SQLExtended.Monitoring.Performance
{

    /// <summary>
    /// One wait type over the sample window. The delta columns are the point of this tab — cumulative wait stats
    /// since instance start tell you about last month, not about the slowdown happening right now.
    /// </summary>
    internal sealed class PerfWaitRow : PerfRowBase
    {
        public string Key => WaitType ?? "";

        public string WaitType { get; set; }

        private long _waitTimeMsDelta; public long WaitTimeMsDelta { get => _waitTimeMsDelta; set { Set(ref _waitTimeMsDelta, value); Raise(nameof(AvgMsPerWait)); } }
        private long _signalWaitMsDelta; public long SignalWaitMsDelta { get => _signalWaitMsDelta; set { Set(ref _signalWaitMsDelta, value); Raise(nameof(SignalWaitPercent)); } }
        private long _waitingTasksDelta; public long WaitingTasksDelta { get => _waitingTasksDelta; set { Set(ref _waitingTasksDelta, value); Raise(nameof(AvgMsPerWait)); } }
        private double _percentOfTotal; public double PercentOfTotal { get => _percentOfTotal; set => Set(ref _percentOfTotal, value); }
        private long _waitTimeMsTotal; public long WaitTimeMsTotal { get => _waitTimeMsTotal; set => Set(ref _waitTimeMsTotal, value); }
        private long _waitingTasksTotal; public long WaitingTasksTotal { get => _waitingTasksTotal; set => Set(ref _waitingTasksTotal, value); }
        private long _maxWaitTimeMs; public long MaxWaitTimeMs { get => _maxWaitTimeMs; set => Set(ref _maxWaitTimeMs, value); }

        public double? AvgMsPerWait => WaitingTasksDelta > 0 ? WaitTimeMsDelta / (double)WaitingTasksDelta : null;

        /// <summary>High signal wait share points at CPU pressure rather than the resource the wait names.</summary>
        public double? SignalWaitPercent => WaitTimeMsDelta > 0 ? SignalWaitMsDelta * 100d / WaitTimeMsDelta : null;

        /// <summary>
        /// Waits that indicate the server is out of a resource entirely rather than merely busy. Worth colouring
        /// because seeing any of these at all changes what you investigate next.
        /// </summary>
        private static readonly HashSet<string> PoisonWaits = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
    {
        "THREADPOOL", "RESOURCE_SEMAPHORE", "RESOURCE_SEMAPHORE_QUERY_COMPILE",
        "LOG_RATE_GOVERNOR", "SE_REPL_CATCHUP_THROTTLE", "PAGELATCH_DT", "PAGELATCH_EX_DT"
    };

        public bool IsUnhealthy => WaitTimeMsDelta > 0 && PoisonWaits.Contains(WaitType ?? "");
    }
}
