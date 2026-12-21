using System;

namespace SQLExtended.Monitoring.Replication
{

    /// <summary>
    /// A subscription as the *subscriber* records it, from that database's own MSreplication_subscriptions table.
    /// Worth reading separately because a pull subscription's subscriber may be the only place its progress is
    /// visible, and because it is what the subscriber believes regardless of what the distributor thinks.
    /// </summary>
    internal sealed class ReplSubscriberDatabaseRow : ReplRowBase
    {
        public string Key => $"{SubscriberDb}|{Publisher}|{PublisherDb}|{Publication}";

        public string SubscriberDb { get; set; }
        public string Publisher { get; set; }
        public string PublisherDb { get; set; }
        public string Publication { get; set; }

        private string _subscriptionType; public string SubscriptionType { get => _subscriptionType; set => Set(ref _subscriptionType, value); }
        private DateTime? _lastApplied; public DateTime? LastApplied { get => _lastApplied; set { Set(ref _lastApplied, value); Raise(nameof(HoursSinceApplied)); } }
        private string _transactionTimestamp; public string TransactionTimestamp { get => _transactionTimestamp; set => Set(ref _transactionTimestamp, value); }
        private string _description; public string Description { get => _description; set => Set(ref _description, value); }

        public double? HoursSinceApplied => LastApplied == null ? null : (DateTime.Now - LastApplied.Value).TotalHours;
    }
}
