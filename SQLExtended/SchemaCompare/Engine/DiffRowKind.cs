using System;
using System.Linq;

namespace SQLExtended.SchemaCompare.Engine
{
    public enum DiffRowKind
    {
        Equal,

        /// <summary>A line on each side, paired as a change; <see cref="DiffRow.LeftSpans"/>/<see cref="DiffRow.RightSpans"/> mark the words that differ.</summary>
        Changed,

        /// <summary>A line only on the left; the right shows a filler line.</summary>
        LeftOnly,

        /// <summary>A line only on the right; the left shows a filler line.</summary>
        RightOnly,
    }
}
