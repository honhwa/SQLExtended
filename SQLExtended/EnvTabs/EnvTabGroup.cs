using System;
using System.Collections.Generic;
using System.Linq;

namespace SQLExtended.EnvTabs
{

    /// <summary>One managed group: the rule it came from, and the document paths currently assigned to it.</summary>
    internal sealed class EnvTabGroup
    {
        public string RuleKey { get; set; }
        public string Label { get; set; }
        public int ColorIndex { get; set; }
        public List<string> Paths { get; } = new();
    }
}
