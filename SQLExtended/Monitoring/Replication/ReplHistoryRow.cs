using System;

namespace SQLExtended.Monitoring.Replication
{

    /// <summary>One row of an agent's history table, newest first in the detail pane.</summary>
    internal sealed class ReplHistoryRow
    {
        public DateTime? Time { get; set; }
        public ReplRunStatus RunStatus { get; set; }
        public string Comments { get; set; }
        public int? ErrorId { get; set; }
        public long? DeliveredTransactions { get; set; }
        public long? DeliveredCommands { get; set; }

        public string RunStatusText => ReplValueParser.Describe(RunStatus);
        public bool HasError => ErrorId.GetValueOrDefault() > 0;

        public bool IsUnhealthy => RunStatus == ReplRunStatus.Failed || HasError;
        public bool IsWarning => !IsUnhealthy && RunStatus == ReplRunStatus.Retrying;
    }
}
