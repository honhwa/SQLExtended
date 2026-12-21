using System;
using System.Linq;

namespace SQLExtended.SchemaCompare.Engine
{

    /// <summary>A changed range within one line (start, length), in characters.</summary>
    public struct Span
    {
        public Span(int start, int length)
        {
            Start = start;
            Length = length;
        }

        public int Start { get; }
        public int Length { get; }
    }
}
