using System;

namespace SQLExtended.Monitoring.Replication
{

    /// <summary>
    /// A published database as seen from the publisher itself: whether the log can be truncated, how full it is,
    /// and what sp_replcounters says about the backlog.
    ///
    /// log_reuse_wait_desc = REPLICATION is the reason this tab exists. It is the symptom of stalled replication
    /// that costs you the server — the log grows until the disk fills — and nothing in the distribution database
    /// mentions it.
    /// </summary>
    internal sealed class ReplPublisherDatabaseRow : ReplRowBase
    {
        public string Key => DatabaseName ?? "";
        public string DatabaseName { get; set; }

        private bool _isPublished; public bool IsPublished { get => _isPublished; set => Set(ref _isPublished, value); }
        private bool _isMergePublished; public bool IsMergePublished { get => _isMergePublished; set => Set(ref _isMergePublished, value); }
        private bool _isSubscribed; public bool IsSubscribed { get => _isSubscribed; set => Set(ref _isSubscribed, value); }
        private bool _isSyncWithBackup; public bool IsSyncWithBackup { get => _isSyncWithBackup; set => Set(ref _isSyncWithBackup, value); }
        private string _recoveryModel; public string RecoveryModel { get => _recoveryModel; set => Set(ref _recoveryModel, value); }

        private string _logReuseWait; public string LogReuseWait { get => _logReuseWait; set { Set(ref _logReuseWait, value); Raise(nameof(IsUnhealthy)); Raise(nameof(IsWarning)); } }
        private double? _logPercentUsed; public double? LogPercentUsed { get => _logPercentUsed; set { Set(ref _logPercentUsed, value); Raise(nameof(IsUnhealthy)); Raise(nameof(IsWarning)); } }
        private long? _logSizeKb; public long? LogSizeKb { get => _logSizeKb; set => Set(ref _logSizeKb, value); }

        // From sp_replcounters, which is publisher-side and needs elevated rights; null when it could not be read.
        private long? _replicatedTransactions; public long? ReplicatedTransactions { get => _replicatedTransactions; set => Set(ref _replicatedTransactions, value); }
        private double? _replicationRate; public double? ReplicationRate { get => _replicationRate; set => Set(ref _replicationRate, value); }
        private double? _replicationLatencySeconds; public double? ReplicationLatencySeconds { get => _replicationLatencySeconds; set { Set(ref _replicationLatencySeconds, value); Raise(nameof(IsWarning)); } }

        internal ReplThresholds Thresholds { get; set; }

        /// <summary>Log pinned by replication and nearly full: this is how a stalled log reader takes an instance down.</summary>
        public bool IsUnhealthy => IsLogHeldByReplication && LogPercentUsed.GetValueOrDefault() >= 80d;

        public bool IsWarning => !IsUnhealthy
                              && (IsLogHeldByReplication
                               || ReplicationLatencySeconds.GetValueOrDefault() > (Thresholds?.LatencyWarningSeconds ?? double.MaxValue));

        public bool IsLogHeldByReplication => string.Equals(LogReuseWait, "REPLICATION", StringComparison.OrdinalIgnoreCase);

        internal void RaiseThresholdChanged() { Raise(nameof(IsUnhealthy)); Raise(nameof(IsWarning)); }
    }
}
