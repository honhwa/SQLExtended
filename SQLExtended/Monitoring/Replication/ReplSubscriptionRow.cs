using System;
using System.Collections.Generic;

namespace SQLExtended.Monitoring.Replication
{

    /// <summary>
    /// One subscription — the row that answers "is replication working". Assembled from MSsubscriptions (grouped
    /// down from its one-row-per-article shape), the distribution agent's latest history row, and the publisher
    /// database's log reader latency.
    /// </summary>
    internal sealed class ReplSubscriptionRow : ReplRowBase
    {
        public string Key => $"{Publisher}|{PublisherDb}|{Publication}|{Subscriber}|{SubscriberDb}";

        public string Publisher { get; set; }
        public string PublisherDb { get; set; }
        public string Publication { get; set; }
        public string Subscriber { get; set; }
        public string SubscriberDb { get; set; }

        /// <summary>MSsubscriptions.agent_id — how the pending-command load matches rows back to this one.</summary>
        public int? AgentId { get; set; }

        private string _publicationType; public string PublicationType { get => _publicationType; set => Set(ref _publicationType, value); }
        private string _subscriptionType; public string SubscriptionType { get => _subscriptionType; set => Set(ref _subscriptionType, value); }
        private string _syncType; public string SyncType { get => _syncType; set => Set(ref _syncType, value); }
        private int _articleCount; public int ArticleCount { get => _articleCount; set => Set(ref _articleCount, value); }
        private string _subscriptionSeqno; public string SubscriptionSeqno { get => _subscriptionSeqno; set => Set(ref _subscriptionSeqno, value); }

        private string _status; public string Status { get => _status; set { Set(ref _status, value); Raise(nameof(IsUnhealthy)); } }

        private ReplRunStatus _runStatus; public ReplRunStatus RunStatus { get => _runStatus; set { Set(ref _runStatus, value); Raise(nameof(RunStatusText)); Raise(nameof(IsUnhealthy)); Raise(nameof(IsWarning)); } }
        private string _lastComment; public string LastComment { get => _lastComment; set => Set(ref _lastComment, value); }
        private string _lastError; public string LastError { get => _lastError; set { Set(ref _lastError, value); Raise(nameof(IsUnhealthy)); } }
        private DateTime? _lastActivity; public DateTime? LastActivity { get => _lastActivity; set { Set(ref _lastActivity, value); Raise(nameof(HoursSinceActivity)); } }
        private DateTime? _lastStart; public DateTime? LastStart { get => _lastStart; set => Set(ref _lastStart, value); }

        private long? _deliveredTransactions; public long? DeliveredTransactions { get => _deliveredTransactions; set => Set(ref _deliveredTransactions, value); }
        private long? _deliveredCommands; public long? DeliveredCommands { get => _deliveredCommands; set => Set(ref _deliveredCommands, value); }
        private double? _deliveryRate; public double? DeliveryRate { get => _deliveryRate; set => Set(ref _deliveryRate, value); }

        // Latency is stored in seconds throughout, though the history tables report milliseconds — one unit in the
        // model means the thresholds and the total do not have to keep converting.
        private double? _distributionLatency; public double? DistributionLatencySeconds { get => _distributionLatency; set { Set(ref _distributionLatency, value); Raise(nameof(TotalLatencySeconds)); Raise(nameof(IsWarning)); } }
        private double? _logReaderLatency; public double? LogReaderLatencySeconds { get => _logReaderLatency; set { Set(ref _logReaderLatency, value); Raise(nameof(TotalLatencySeconds)); Raise(nameof(IsWarning)); } }

        // Filled by the on-demand pending-command load; null until then, which the grid shows as a dash rather
        // than as zero — "no backlog" and "not measured" must not look the same.
        private long? _undeliveredCommands; public long? UndeliveredCommands { get => _undeliveredCommands; set { Set(ref _undeliveredCommands, value); Raise(nameof(IsWarning)); } }
        private long? _deliveredCommandsInDistDb; public long? DeliveredCommandsInDistDb { get => _deliveredCommandsInDistDb; set => Set(ref _deliveredCommandsInDistDb, value); }

        // The agent's own SQL Server Agent job, when msdb was readable. A disabled job explains a subscription that
        // never moves far better than any latency number does.
        private bool? _jobEnabled; public bool? JobEnabled { get => _jobEnabled; set { Set(ref _jobEnabled, value); Raise(nameof(IsWarning)); } }
        private bool? _jobRunning; public bool? JobRunning { get => _jobRunning; set => Set(ref _jobRunning, value); }
        private string _jobName; public string JobName { get => _jobName; set => Set(ref _jobName, value); }

        /// <summary>Distribution retention for this publication, used to judge how close the subscription is to expiring.</summary>
        public double? RetentionHours { get; set; }

        internal ReplThresholds Thresholds { get; set; }

        public string RunStatusText => ReplValueParser.Describe(RunStatus);

        /// <summary>Publisher → subscriber, the number an application actually experiences.</summary>
        public double? TotalLatencySeconds =>
            DistributionLatencySeconds == null && LogReaderLatencySeconds == null
                ? null
                : DistributionLatencySeconds.GetValueOrDefault() + LogReaderLatencySeconds.GetValueOrDefault();

        public double? HoursSinceActivity => LastActivity == null ? null : (DateTime.Now - LastActivity.Value).TotalHours;

        /// <summary>
        /// How much of the distribution retention window has been used up since the last activity. Past 1.0 the
        /// expiry job deactivates the subscription and it has to be reinitialized, so this is the number to watch on
        /// a subscription that has been down for a while.
        /// </summary>
        public double? RetentionUsedFraction =>
            RetentionHours.GetValueOrDefault() > 0 && HoursSinceActivity != null ? HoursSinceActivity / RetentionHours : null;

        public bool IsUnhealthy => RunStatus == ReplRunStatus.Failed
                                || string.Equals(Status, "Inactive", StringComparison.OrdinalIgnoreCase)
                                || TotalLatencySeconds.GetValueOrDefault() > (Thresholds?.LatencyCriticalSeconds ?? double.MaxValue)
                                || RetentionUsedFraction.GetValueOrDefault() >= 1d;

        public bool IsWarning
        {
            get
            {
                if (IsUnhealthy) return false;

                var thresholds = Thresholds ?? new ReplThresholds();
                if (RunStatus == ReplRunStatus.Retrying) return true;
                if (JobEnabled == false) return true;
                if (TotalLatencySeconds.GetValueOrDefault() > thresholds.LatencyWarningSeconds) return true;
                if (RetentionUsedFraction.GetValueOrDefault() > thresholds.ExpiryWarningFraction) return true;
                if (UndeliveredCommands.GetValueOrDefault() > thresholds.PendingCommandWarning) return true;

                return false;
            }
        }

        /// <summary>Rolling latency samples backing the trend sparkline. Owned by <see cref="ReplHistory"/>.</summary>
        public IReadOnlyList<double> LatencyHistory { get; internal set; }

        internal void RaiseHistoryChanged() => Raise(nameof(LatencyHistory));
        internal void RaiseThresholdChanged() { Raise(nameof(IsUnhealthy)); Raise(nameof(IsWarning)); }
    }
}
