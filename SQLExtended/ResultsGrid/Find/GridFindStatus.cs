using System;
using System.Linq;

namespace SQLExtended.ResultsGrid.Find
{

    /// <summary>What the window shows about the search. Everything the status line needs, already decided.</summary>
    internal sealed class GridFindStatus
    {
        public string Text { get; set; } = string.Empty;
        public bool IsError { get; set; }
        public bool IsSearching { get; set; }

        /// <summary>1-based position of the current match, 0 when none.</summary>
        public int Ordinal { get; set; }

        public int Count { get; set; }

        /// <summary>The count is a floor rather than a total — the scan is still running, or a cap stopped it.</summary>
        public bool CountIsPartial { get; set; }

        public bool CanStep { get; set; }
    }
}
