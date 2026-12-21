using System;
using System.Collections.Generic;
using System.Linq;

namespace SQLExtended.SchemaCompare.Engine
{
    public sealed class DiffResult
    {
        public string[] LeftLines { get; set; }
        public string[] RightLines { get; set; }
        public List<DiffRow> Rows { get; } = new();

        /// <summary>First row of each block of differences, for next/previous navigation.</summary>
        public List<int> HunkStarts { get; } = new();

        public bool HasDifferences => HunkStarts.Count > 0;
    }
}
