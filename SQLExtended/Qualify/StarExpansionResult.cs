using System;
using System.Collections.Generic;
using System.Linq;

namespace SQLExtended.Qualify
{
    internal sealed class StarExpansionResult
    {
        public bool Success { get; set; }
        public string ErrorMessage { get; set; }

        /// <summary>The input itself did not parse — a smaller piece of the script around the caret may.</summary>
        public bool DidNotParse { get; set; }

        /// <summary>The input with the edits applied.</summary>
        public string Sql { get; set; }

        /// <summary>The edits, in offsets of the input, for applying to an editor buffer as one change.</summary>
        public IReadOnlyList<(int Start, int Length, string Text)> Edits { get; set; }

        /// <summary>Where the column list ends in <see cref="Sql"/> — the caret goes there.</summary>
        public int ExpansionEnd { get; set; }

        public int ColumnsExpanded { get; set; }
        public int TablesAliased { get; set; }

        /// <summary>The column picker was closed without a choice: nothing was changed, and there is nothing to report.</summary>
        public bool Cancelled { get; set; }
    }
}
