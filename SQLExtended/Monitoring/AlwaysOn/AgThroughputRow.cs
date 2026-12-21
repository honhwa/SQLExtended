using System;

namespace SQLExtended.Monitoring.AlwaysOn
{

    // -------------------------------------------------------------------------------------------------------
    // Throughput and commit latency, from the AG performance counters
    // -------------------------------------------------------------------------------------------------------

    /// <summary>
    /// Per-database throughput from the <c>SQLServer:Database Replica</c> counter object. These are only populated
    /// for databases on the instance being queried, so this tab describes the local replica's own work.
    ///
    /// The reason this exists alongside the queue columns on the Databases tab: queue sizes tell you how far behind
    /// a secondary is, but not what synchronous commit is costing the primary. Transaction Delay divided by
    /// Mirrored Write Transactions/sec does, in milliseconds per commit — both differenced first, see
    /// <see cref="AvgCommitDelayMs"/>.
    /// </summary>
    internal sealed class AgThroughputRow : AgRowBase
    {
        public string Key => DatabaseName ?? "";
        public string DatabaseName { get; set; }

        // Point-in-time gauges (raw counters) — already a level, so no delta needed.
        private long? _logSendQueueKb; public long? LogSendQueueKb { get => _logSendQueueKb; set => Set(ref _logSendQueueKb, value); }
        private long? _recoveryQueueKb; public long? RecoveryQueueKb { get => _recoveryQueueKb; set => Set(ref _recoveryQueueKb, value); }
        private long? _redoBytesRemainingKb; public long? RedoBytesRemainingKb { get => _redoBytesRemainingKb; set => Set(ref _redoBytesRemainingKb, value); }
        private long? _logRemainingForUndoKb; public long? LogRemainingForUndoKb { get => _logRemainingForUndoKb; set => Set(ref _logRemainingForUndoKb, value); }
        private long? _totalLogRequiringUndoKb; public long? TotalLogRequiringUndoKb { get => _totalLogRequiringUndoKb; set => Set(ref _totalLogRequiringUndoKb, value); }

        // Rates, derived from the cumulative counters against the server's own tick interval.

        /// <summary>
        /// Milliseconds of commit wait accumulated per second — Transaction Delay <em>differenced</em>, not the raw
        /// counter. Despite the name, the DMV reports it as a running total since the counters started, so the raw
        /// value is a whole-uptime figure. See <see cref="AvgCommitDelayMs"/>; this shipped undifferenced once.
        /// </summary>
        private double? _transactionDelayMsPerSec; public double? TransactionDelayMsPerSec { get => _transactionDelayMsPerSec; set { Set(ref _transactionDelayMsPerSec, value); Raise(nameof(AvgCommitDelayMs)); Raise(nameof(IsWarning)); } }

        private double? _mirroredWriteTransactionsPerSec; public double? MirroredWriteTransactionsPerSec { get => _mirroredWriteTransactionsPerSec; set { Set(ref _mirroredWriteTransactionsPerSec, value); Raise(nameof(AvgCommitDelayMs)); Raise(nameof(IsWarning)); } }
        private double? _logBytesReceivedPerSec; public double? LogBytesReceivedPerSec { get => _logBytesReceivedPerSec; set => Set(ref _logBytesReceivedPerSec, value); }
        private double? _redoneBytesPerSec; public double? RedoneBytesPerSec { get => _redoneBytesPerSec; set => Set(ref _redoneBytesPerSec, value); }
        private double? _fileBytesReceivedPerSec; public double? FileBytesReceivedPerSec { get => _fileBytesReceivedPerSec; set => Set(ref _fileBytesReceivedPerSec, value); }

        /// <summary>Amber above this many milliseconds of added commit latency. Set from settings each poll.</summary>
        internal double CommitDelayWarningMs { get; set; } = 20d;

        /// <summary>
        /// Average commit delay in milliseconds per transaction. This is the number that answers "what is synchronous
        /// commit costing me"; single-digit milliseconds is normal, tens of milliseconds is a network or
        /// remote-log-flush problem.
        ///
        /// <b>Both operands are per-second rates, and that is what makes the units work.</b> Commit wait accumulated
        /// per second over commits completed per second cancels the seconds and leaves milliseconds per commit — the
        /// same division Microsoft's own guidance describes, where Performance Monitor has already differenced both
        /// counters. This shipped dividing the *raw* Transaction Delay by the commit rate, which is a whole-uptime
        /// total over a rate: dimensionally ms·s per commit, and a number that climbs for as long as the instance stays
        /// up. It read as 63 seconds per commit on a healthy AG. If this ever looks implausibly large again, check that
        /// the numerator is still being differenced before believing the AG is slow.
        /// </summary>
        public double? AvgCommitDelayMs => TransactionDelayMsPerSec != null && MirroredWriteTransactionsPerSec.GetValueOrDefault() > 0
            ? TransactionDelayMsPerSec / MirroredWriteTransactionsPerSec
            : null;

        public bool IsWarning => AvgCommitDelayMs.GetValueOrDefault() > CommitDelayWarningMs;

        internal void RaiseThresholdChanged() => Raise(nameof(IsWarning));
    }
}
