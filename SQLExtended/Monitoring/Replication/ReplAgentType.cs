using System;

namespace SQLExtended.Monitoring.Replication
{

    /// <summary>Which agent produced a row. Each type reads from its own pair of tables but is presented as one list.</summary>
    internal enum ReplAgentType
    {
        LogReader,
        Distribution,
        Snapshot,
        Merge,
        QueueReader
    }
}
