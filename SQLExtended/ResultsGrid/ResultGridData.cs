using System;
using System.Collections.Generic;
using System.Linq;

namespace SQLExtended.ResultsGrid
{

    /// <summary>
    /// One result set captured from an SSMS results grid. Cell values are the grid's display strings;
    /// a null entry means SQL NULL.
    /// </summary>
    public sealed class ResultGridData
    {
        public string[] ColumnNames { get; set; }

        /// <summary>
        /// Formatted SQL type per column (e.g. "nvarchar(50)"). Entries may be null/empty when SSMS
        /// internals were unavailable — the generator then infers a type from the data.
        /// </summary>
        public string[] SqlTypes { get; set; }

        public List<string[]> Rows { get; } = new();
    }
}
