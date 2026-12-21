using System;
using System.Collections.Generic;
using System.Linq;

namespace SQLExtended.ScriptCast
{

    /// <summary>One result set read from one database.</summary>
    internal sealed class ResultSetCapture(int ordinal, List<ResultColumn> columns)
    {
        /// <summary>0-based position among the result sets this database returned, across all batches.</summary>
        public int Ordinal { get; } = ordinal;
        public List<ResultColumn> Columns { get; } = columns;
        public List<object[]> Rows { get; } = new();

        /// <summary>Column names and SQL types: what has to agree for two databases' rows to share a grid.</summary>
        public string Shape => string.Join("\u001f", Columns.Select(c => c.Name.ToLowerInvariant() + "\u001e" + c.SqlType.ToLowerInvariant()));
    }
}
