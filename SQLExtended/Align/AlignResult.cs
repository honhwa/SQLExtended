using System;

namespace SQLExtended.Align
{

    /// <summary>What <see cref="ColumnAligner.Align"/> did: the new text, and how many lines it moved a token on.</summary>
    public sealed class AlignResult
    {
        public string Text { get; internal set; }
        public int LinesAligned { get; internal set; }
        public bool Changed { get; internal set; }
    }
}
