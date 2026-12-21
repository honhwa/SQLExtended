using System;
using System.Linq;

namespace SQLExtended.Alias
{

    /// <summary>A minimal edit over the original SQL text: replace <c>Length</c> chars at <c>Start</c>.</summary>
    public struct AliasTextEdit
    {
        public int Start { get; set; }
        public int Length { get; set; }
        public string NewText { get; set; }
    }
}
