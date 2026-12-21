using System;

namespace SQLExtended.Monitoring.Replication
{

    /// <summary>One publication, from MSpublications in the distribution database.</summary>
    internal sealed class ReplPublicationRow : ReplRowBase
    {
        public string Key => $"{Publisher}|{PublisherDb}|{Publication}";

        public string Publisher { get; set; }
        public string PublisherDb { get; set; }
        public string Publication { get; set; }

        private string _publicationType; public string PublicationType { get => _publicationType; set => Set(ref _publicationType, value); }
        private int _articleCount; public int ArticleCount { get => _articleCount; set => Set(ref _articleCount, value); }
        private int _subscriptionCount; public int SubscriptionCount { get => _subscriptionCount; set { Set(ref _subscriptionCount, value); Raise(nameof(IsWarning)); } }
        private bool? _immediateSync; public bool? ImmediateSync { get => _immediateSync; set => Set(ref _immediateSync, value); }
        private bool? _allowPush; public bool? AllowPush { get => _allowPush; set => Set(ref _allowPush, value); }
        private bool? _allowPull; public bool? AllowPull { get => _allowPull; set => Set(ref _allowPull, value); }
        private bool? _allowAnonymous; public bool? AllowAnonymous { get => _allowAnonymous; set => Set(ref _allowAnonymous, value); }
        private bool? _independentAgent; public bool? IndependentAgent { get => _independentAgent; set => Set(ref _independentAgent, value); }
        private double? _retentionHours; public double? RetentionHours { get => _retentionHours; set => Set(ref _retentionHours, value); }
        private string _description; public string Description { get => _description; set => Set(ref _description, value); }

        // Snapshot agent state, so "the snapshot never ran" is visible next to the publication it belongs to.
        private ReplRunStatus _snapshotStatus; public ReplRunStatus SnapshotStatus { get => _snapshotStatus; set { Set(ref _snapshotStatus, value); Raise(nameof(SnapshotStatusText)); Raise(nameof(IsUnhealthy)); } }
        private DateTime? _snapshotTime; public DateTime? SnapshotTime { get => _snapshotTime; set => Set(ref _snapshotTime, value); }

        public string SnapshotStatusText => ReplValueParser.Describe(SnapshotStatus);

        /// <summary>A failed snapshot means new or reinitialized subscriptions cannot start.</summary>
        public bool IsUnhealthy => SnapshotStatus == ReplRunStatus.Failed;

        /// <summary>A publication nobody subscribes to still costs the log reader work on the publisher.</summary>
        public bool IsWarning => !IsUnhealthy && SubscriptionCount == 0;
    }
}
