using System;

namespace SQLExtended.ResultsGrid.Aggregates
{
    internal sealed class GridSelectionRead
    {
        public GridSelectionStatus Status { get; set; }
        public GridAggregateResult Result { get; set; }

        /// <summary>Cells the selection covers, counted before the cap is applied — so a "too large"
        /// message can name the real size.</summary>
        public long SelectedCells { get; set; }

        public int SelectedColumns { get; set; }
    }
}
