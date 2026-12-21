using System;
using System.Collections.Generic;
using System.Linq;

namespace SQLExtended.Formatting
{

    /// <summary>The profile inferred from a pasted sample, plus what changed and what could not be reproduced.</summary>
    public sealed class StyleMatchResult
    {
        public bool Parsed { get; set; }
        public string Error { get; set; }
        public FormatterOptions Options { get; set; }
        public List<StyleChange> Changes { get; } = new List<StyleChange>();
        public List<int> UnreproducedLines { get; } = new List<int>();
    }
}
