using System;

namespace SQLExtended.Monitoring.Replication
{

    /// <summary>
    /// What the detail pane was opened on: an agent (from the Overview, Subscriptions or Agents grids) or a single
    /// error id (from the Errors tab, whose rows do not name their agent — the agent is looked up from history).
    /// </summary>
    internal sealed class ReplDetailTarget
    {
        public ReplAgentType AgentType { get; set; } = ReplAgentType.Distribution;
        public int? AgentId { get; set; }
        public int? ErrorId { get; set; }

        public string Title { get; set; }
        public string JobName { get; set; }

        /// <summary>The error the grid row already showed, used until the full chain arrives (and if it never does).</summary>
        public string KnownError { get; set; }

        public string Key => $"{AgentType}|{AgentId}|{ErrorId}";
    }
}
