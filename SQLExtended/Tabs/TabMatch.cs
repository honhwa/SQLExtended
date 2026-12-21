using System;
using System.Collections.Generic;
using System.Linq;

namespace SQLExtended.Tabs
{
    public sealed class TabMatch
    {
        public TabRecord Record { get; set; }
        public IReadOnlyList<TabMatchSpan> MatchSpans { get; set; } = Array.Empty<TabMatchSpan>();
    }
}
