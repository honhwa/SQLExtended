using System;
using System.Linq;

namespace SQLExtended.ScriptCast
{

    /// <summary>A row of a merged grid: where it came from, then the database's own values.</summary>
    internal sealed class MergedRow(string server, string database, object[] values)
    {
        public string Server { get; } = server;
        public string Database { get; } = database;
        public object[] Values { get; } = values;
    }
}
