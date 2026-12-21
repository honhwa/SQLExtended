using System;
using System.Linq;

namespace SQLExtended.ScriptCast
{

    /// <summary>Settings for one cast, read on the UI thread before it starts (settings must not be faulted in from a worker).</summary>
    internal sealed class CastOptions
    {
        public int MaxParallelism { get; set; } = 8;
        public int CommandTimeoutSeconds { get; set; }
        public int MaxRowsPerResultSet { get; set; } = 100_000;

        /// <summary>Each database runs inside its own transaction, left open for Commit All / Rollback All.</summary>
        public bool InTransaction { get; set; }

        /// <summary>In transaction mode: the first database to fail cancels the rest, and every transaction is rolled back.</summary>
        public bool AutoRollback { get; set; }
    }
}
