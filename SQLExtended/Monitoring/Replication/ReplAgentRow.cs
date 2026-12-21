using System;

namespace SQLExtended.Monitoring.Replication
{

    /// <summary>
    /// One replication agent of any type, from its <c>MS*_agents</c> table joined to its latest history row.
    /// The merge counters are only populated for merge agents and show as dashes elsewhere.
    /// </summary>
    internal sealed class ReplAgentRow : ReplRowBase
    {
        public string Key => $"{AgentType}|{AgentId}";

        public ReplAgentType AgentType { get; set; }
        public int AgentId { get; set; }
        public string Name { get; set; }
        public string Publisher { get; set; }
        public string PublisherDb { get; set; }
        public string Publication { get; set; }
        public string Subscriber { get; set; }
        public string SubscriberDb { get; set; }
        public Guid? JobId { get; set; }

        public string AgentTypeText
        {
            get
            {
                switch (AgentType)
                {
                    case ReplAgentType.LogReader: return "Log Reader";
                    case ReplAgentType.Distribution: return "Distribution";
                    case ReplAgentType.Snapshot: return "Snapshot";
                    case ReplAgentType.Merge: return "Merge";
                    default: return "Queue Reader";
                }
            }
        }

        private ReplRunStatus _runStatus; public ReplRunStatus RunStatus { get => _runStatus; set { Set(ref _runStatus, value); Raise(nameof(RunStatusText)); Raise(nameof(IsUnhealthy)); Raise(nameof(IsWarning)); } }
        private DateTime? _startTime; public DateTime? StartTime { get => _startTime; set => Set(ref _startTime, value); }
        private DateTime? _lastActivity; public DateTime? LastActivity { get => _lastActivity; set => Set(ref _lastActivity, value); }
        private long? _durationSeconds; public long? DurationSeconds { get => _durationSeconds; set => Set(ref _durationSeconds, value); }
        private string _comments; public string Comments { get => _comments; set => Set(ref _comments, value); }
        private string _lastError; public string LastError { get => _lastError; set { Set(ref _lastError, value); Raise(nameof(IsUnhealthy)); } }
        private double? _latencySeconds; public double? LatencySeconds { get => _latencySeconds; set => Set(ref _latencySeconds, value); }
        private double? _deliveryRate; public double? DeliveryRate { get => _deliveryRate; set => Set(ref _deliveryRate, value); }
        private long? _deliveredTransactions; public long? DeliveredTransactions { get => _deliveredTransactions; set => Set(ref _deliveredTransactions, value); }
        private long? _deliveredCommands; public long? DeliveredCommands { get => _deliveredCommands; set => Set(ref _deliveredCommands, value); }

        // Merge only.
        private long? _uploadedChanges; public long? UploadedChanges { get => _uploadedChanges; set => Set(ref _uploadedChanges, value); }
        private long? _downloadedChanges; public long? DownloadedChanges { get => _downloadedChanges; set => Set(ref _downloadedChanges, value); }
        private long? _conflicts; public long? Conflicts { get => _conflicts; set { Set(ref _conflicts, value); Raise(nameof(IsWarning)); } }

        private bool? _jobEnabled; public bool? JobEnabled { get => _jobEnabled; set { Set(ref _jobEnabled, value); Raise(nameof(IsWarning)); } }
        private bool? _jobRunning; public bool? JobRunning { get => _jobRunning; set => Set(ref _jobRunning, value); }
        private string _jobName; public string JobName { get => _jobName; set => Set(ref _jobName, value); }

        public string RunStatusText => ReplValueParser.Describe(RunStatus);

        public bool IsUnhealthy => RunStatus == ReplRunStatus.Failed;
        public bool IsWarning => !IsUnhealthy && (RunStatus == ReplRunStatus.Retrying || JobEnabled == false || Conflicts.GetValueOrDefault() > 0);
    }
}
