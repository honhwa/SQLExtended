using System;
using System.Collections.Generic;
using System.Linq;

namespace SQLExtended.ScriptCast
{

    /// <summary>One grid of the results: result set N from every database whose result set N has the same columns.</summary>
    internal sealed class MergedResultSet
    {
        public int Ordinal { get; set; }
        public List<ResultColumn> Columns { get; set; } = new();
        public List<MergedRow> Rows { get; } = new();

        /// <summary><c>server / database</c> for each database in this grid, in target order.</summary>
        public List<string> Sources { get; } = new();

        /// <summary>
        /// This result set's columns differ from the main grid for the same ordinal. Kept apart rather than padded or
        /// coerced into the main grid: a column that lines up by position but means something else is the kind of
        /// wrong answer that looks right.
        /// </summary>
        public bool Mismatched { get; set; }
    }
}
