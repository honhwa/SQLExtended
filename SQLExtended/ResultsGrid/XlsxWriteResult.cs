using System;

namespace SQLExtended.ResultsGrid
{

    /// <summary>What <see cref="XlsxWriter.Write"/> had to do to the data to make a valid workbook.</summary>
    public sealed class XlsxWriteResult
    {
        public long Rows { get; set; }
        public int Columns { get; set; }

        /// <summary>Text cells cut to Excel's 32,767-character limit. Excel refuses ("repairs") a file with a longer cell.</summary>
        public int TruncatedCells { get; set; }

        /// <summary>Date cells whose time had digits below the millisecond, cut to it — Excel keeps milliseconds. Typically <c>datetime2(7)</c>.</summary>
        public int TruncatedTimes { get; set; }
    }
}
