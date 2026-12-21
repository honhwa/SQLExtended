using System;
using System.Collections.Generic;
using System.Linq;

namespace SQLExtended.SchemaCompare.Engine
{

    /// <summary>One row of the side-by-side view: a line on each side, or a line on one side and a filler on the other.</summary>
    public sealed class DiffRow
    {
        public DiffRowKind Kind { get; set; }

        /// <summary>Index into the left lines, or -1 for a filler.</summary>
        public int Left { get; set; } = -1;

        public int Right { get; set; } = -1;

        public List<Span> LeftSpans { get; } = new();

        public List<Span> RightSpans { get; } = new();
    }
}
