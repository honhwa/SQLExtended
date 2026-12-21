using System;
using System.Collections.Generic;

namespace SQLExtended.Monitoring.Replication
{

    /// <summary>Everything the detail pane shows for one agent. Assembled off the UI thread.</summary>
    internal sealed class ReplAgentDetail
    {
        public int? AgentId { get; set; }
        public string AgentName { get; set; }
        public int? PublisherId { get; set; }
        public int? PublisherDatabaseId { get; set; }
        public string Publisher { get; set; }
        public string PublisherDb { get; set; }
        public string Publication { get; set; }
        public string Subscriber { get; set; }
        public string SubscriberDb { get; set; }

        public List<ReplHistoryRow> History { get; } = new List<ReplHistoryRow>();

        /// <summary>MSrepl_errors rows for the error ids in <see cref="History"/> (or the one id asked for), newest id first.</summary>
        public List<ReplErrorRow> Errors { get; } = new List<ReplErrorRow>();

        public List<string> Warnings { get; } = new List<string>();
    }
}
