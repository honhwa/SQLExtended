using System;
using System.Linq;

namespace SQLExtended.ScriptCast
{

    /// <summary>Where a database's transaction stands in transaction mode (issue #13, stage 2). <c>None</c> outside it.</summary>
    internal enum TxOutcome { None, Open, Committed, RolledBack, CommitFailed, CommitUnknown, Lost }
}
