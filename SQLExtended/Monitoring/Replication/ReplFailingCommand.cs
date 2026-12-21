using System;

namespace SQLExtended.Monitoring.Replication
{

    /// <summary>
    /// The command a distribution agent stopped on, decoded by <c>sp_browsereplcmds</c> from the transaction sequence
    /// number and command id that MSrepl_errors recorded. The command text carries the row's values, which is usually
    /// what turns "conversion … out-of-range" into a fixable fact.
    /// </summary>
    internal sealed class ReplFailingCommand
    {
        public string XactSeqno { get; set; }
        public int? CommandId { get; set; }
        public int? ArticleId { get; set; }
        public string Article { get; set; }
        public string SourceObject { get; set; }
        public string DestinationObject { get; set; }
        public string CommandText { get; set; }

        /// <summary>How many commands the failing transaction holds — one bad row can sit inside a large batch.</summary>
        public int CommandsInTransaction { get; set; }

        /// <summary>Set when the command could not be found or read, in place of the text.</summary>
        public string Problem { get; set; }
    }
}
