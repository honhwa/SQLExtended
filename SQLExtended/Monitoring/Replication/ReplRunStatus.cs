using System;

namespace SQLExtended.Monitoring.Replication
{

    /// <summary>
    /// Replication agent run status, as stored in every <c>MS*_history</c> table's <c>runstatus</c> column. The
    /// numbers are the contract — there is no <c>*_desc</c> companion column anywhere in the distribution database.
    /// </summary>
    internal enum ReplRunStatus
    {
        Unknown = 0,
        Starting = 1,
        Succeeded = 2,
        InProgress = 3,
        Idle = 4,
        Retrying = 5,
        Failed = 6
    }
}
