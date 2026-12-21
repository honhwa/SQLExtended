using System;
using System.Linq;

namespace SQLExtended.ResultsGrid.Columns
{

    /// <summary>One column of one results grid, as the Go to Column picker lists it.</summary>
    internal sealed class GridColumnEntry
    {
        /// <summary>Which grid, in the order the picker lists them: the grid that had the focus first, then the rest in result-set order.</summary>
        public int GridOrder { get; set; }

        /// <summary>"Result 2", or null when there is only one grid to tell apart.</summary>
        public string GridLabel { get; set; }

        /// <summary>The grid's storage column index — column 0 is the row-number column, so data starts at 1.</summary>
        public int StorageColumn { get; set; }

        /// <summary>1-based position as the column appears on screen, which differs from storage order once a header has been dragged.</summary>
        public int Position { get; set; }

        public string Name { get; set; }

        /// <summary>"int", "nvarchar(50)" … or null when SSMS's result set would not say.</summary>
        public string DataType { get; set; }

        /// <summary>The grid this entry belongs to. Opaque here, so this file stays free of the grid assembly.</summary>
        public object Grid { get; set; }
    }
}
