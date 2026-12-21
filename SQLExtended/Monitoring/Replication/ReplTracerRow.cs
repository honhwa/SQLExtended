using System;

namespace SQLExtended.Monitoring.Replication
{

    /// <summary>
    /// A tracer token and its two measured hops. This is the only end-to-end measurement in replication that is not
    /// an estimate: the token is a real transaction, written at the publisher and timed as it lands.
    /// </summary>
    internal sealed class ReplTracerRow
    {
        public int TracerId { get; set; }
        public string Publisher { get; set; }
        public string PublisherDb { get; set; }
        public string Publication { get; set; }
        public string Subscriber { get; set; }
        public string SubscriberDb { get; set; }

        public DateTime? PublisherCommit { get; set; }
        public DateTime? DistributorCommit { get; set; }
        public DateTime? SubscriberCommit { get; set; }

        /// <summary>Publisher → distributor: the log reader's hop.</summary>
        public double? PublisherToDistributorSeconds => Span(PublisherCommit, DistributorCommit);

        /// <summary>Distributor → subscriber: the distribution agent's hop.</summary>
        public double? DistributorToSubscriberSeconds => Span(DistributorCommit, SubscriberCommit);

        public double? TotalSeconds => Span(PublisherCommit, SubscriberCommit);

        /// <summary>A token with no subscriber commit has not arrived — either still in flight, or it never will.</summary>
        public bool IsWarning => PublisherCommit != null && SubscriberCommit == null;

        private static double? Span(DateTime? from, DateTime? to)
        {
            if (from == null || to == null) return null;
            double seconds = (to.Value - from.Value).TotalSeconds;
            return seconds < 0 ? null : seconds;
        }
    }
}
