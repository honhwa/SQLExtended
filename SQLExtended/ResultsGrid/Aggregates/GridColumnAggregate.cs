using System;

namespace SQLExtended.ResultsGrid.Aggregates
{

    /// <summary>Aggregates for one selected column (or, for the summary row, for the whole selection).</summary>
    internal sealed class GridColumnAggregate
    {
        public string ColumnName { get; set; }

        /// <summary>0-based data column index, so the display can keep grid order. -1 for the summary row.</summary>
        public int Ordinal { get; set; } = -1;

        public GridValueKind Kind { get; set; }

        /// <summary>Every selected cell, including NULLs and blanks.</summary>
        public long Cells { get; set; }

        /// <summary>Cells that are not SQL NULL — the SQL <c>COUNT(col)</c> answer.</summary>
        public long NonNull { get; set; }

        public long Nulls { get; set; }

        /// <summary>Non-NULL cells whose text is empty or whitespace. Excluded from type inference.</summary>
        public long Blanks { get; set; }

        /// <summary>Distinct non-NULL values, compared as text — the SQL <c>COUNT(DISTINCT col)</c> answer.</summary>
        public long DistinctCount { get; set; }

        /// <summary>Exact sum. Set when the column is numeric and every value fit a <see cref="decimal"/>.</summary>
        public decimal? SumDecimal { get; set; }

        /// <summary>Fallback sum, set only when <see cref="SumDecimal"/> could not be (overflow, or a value
        /// outside decimal's range such as a float rendered in scientific notation).</summary>
        public double? SumDouble { get; set; }

        public decimal? AverageDecimal { get; set; }
        public double? AverageDouble { get; set; }

        /// <summary>Most decimal places seen in any parsed value, so a money column's total still shows cents.</summary>
        public int Scale { get; set; }

        /// <summary>The extreme values as the grid rendered them — never reformatted, so nothing is implied
        /// about precision that the cell did not already show.</summary>
        public string MinText { get; set; }
        public string MaxText { get; set; }

        public long TotalChars { get; set; }
        public long MaxChars { get; set; }

        /// <summary>Sum/Average were computed in floating point and may be off in the last digits.</summary>
        public bool Approximate => SumDouble.HasValue;
    }
}
