using System;
using System.Collections.Generic;
using System.Linq;

namespace SQLExtended.ScriptCast
{

    /// <summary>What one database returned, in the order the targets are listed.</summary>
    internal sealed class DatabaseResults(string server, string database, IReadOnlyList<ResultSetCapture> resultSets)
    {
        public string Server { get; } = server;
        public string Database { get; } = database;
        public IReadOnlyList<ResultSetCapture> ResultSets { get; } = resultSets;
    }
}
