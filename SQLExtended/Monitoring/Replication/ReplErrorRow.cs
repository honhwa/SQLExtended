using System;

namespace SQLExtended.Monitoring.Replication
{

    /// <summary>One row of MSrepl_errors — the error text the history tables only reference by id.</summary>
    internal sealed class ReplErrorRow
    {
        /// <summary>
        /// MSrepl_errors.id — not unique. One failure writes several rows under the same id: the agent's own message
        /// and then each layer beneath it (the subscriber's SQL error, the data source, …). The history tables point
        /// at this id, so it is how the detail pane gathers the whole chain.
        /// </summary>
        public int? Id { get; set; }
        public DateTime? Time { get; set; }
        /// <summary>MSrepl_errors.error_code is sysname, not int: "MSSQL_REPL20011", "08001", or a bare number.</summary>
        public string ErrorCode { get; set; }
        public string ErrorText { get; set; }
        public string SourceName { get; set; }
        public int? SourceTypeId { get; set; }
        public int? ErrorTypeId { get; set; }
        public string XactSeqno { get; set; }
        public int? CommandId { get; set; }
        public int? SessionId { get; set; }

        /// <summary>Everything in MSrepl_errors is an error; the tint is unconditional.</summary>
        public bool IsError => true;
    }
}
