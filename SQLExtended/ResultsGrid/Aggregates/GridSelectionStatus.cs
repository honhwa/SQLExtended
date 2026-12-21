using System;

namespace SQLExtended.ResultsGrid.Aggregates
{

    /// <summary>Why a read produced nothing, so the pane can say which of the three it was.</summary>
    internal enum GridSelectionStatus
    {
        Ok,
        /// <summary>No grid, or nothing selected in it.</summary>
        NoSelection,
        /// <summary>The selection is larger than the configured cell cap. Nothing is computed — see the
        /// class remarks on <see cref="GridSelectionReader"/>.</summary>
        TooLarge
    }
}
