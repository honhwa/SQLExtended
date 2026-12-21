using System;
using System.Collections.Generic;
using System.Linq;

namespace SQLExtended.Alias
{

    /// <summary>The checked plan: either a set of edits, or the reason it was refused.</summary>
    public sealed class AliasRenameResult
    {
        public bool Ok { get; set; }
        public IReadOnlyList<AliasTextEdit> Edits { get; set; } = Array.Empty<AliasTextEdit>();
        public AliasRenameReject Reason { get; set; }
    }
}
