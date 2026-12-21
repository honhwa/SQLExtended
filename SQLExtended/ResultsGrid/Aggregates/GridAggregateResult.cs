using System;
using System.Collections.Generic;

namespace SQLExtended.ResultsGrid.Aggregates
{

    /// <summary>The whole selection: one row per column, plus a combined row when more than one is selected.</summary>
    internal sealed class GridAggregateResult
    {
        public List<GridColumnAggregate> Columns { get; } = new();

        /// <summary>Every selected cell treated as one set. Null when only one column is selected (it would
        /// duplicate the single row).</summary>
        public GridColumnAggregate Combined { get; set; }

        public long TotalCells { get; set; }
    }
}
