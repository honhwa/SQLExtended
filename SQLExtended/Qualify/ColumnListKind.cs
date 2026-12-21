using System;

namespace SQLExtended.Qualify
{
    internal enum ColumnListKind
    {
        /// <summary><c>INSERT [INTO] t (</c> — the target's own columns, bare.</summary>
        InsertColumns,

        /// <summary><c>GROUP BY</c>, <c>ORDER BY</c> or <c>PARTITION BY</c> — the query's tables' columns, prefixed.</summary>
        QueryList
    }
}
