using System;
using System.Collections.Generic;
using System.Linq;

namespace SQLExtended.Alias
{
    internal sealed class ScopeNode
    {
        internal ScopeNode Parent { get; set; }
        internal readonly List<DeclData> Declarations = new();
        internal readonly List<RefData> References = new();

        // The query specification's span. Stable across two independent Build() calls on the same SQL,
        // so scope containment can be compared by offset rather than by object identity.
        internal int Start = -1;
        internal int End = -1;

        internal bool Contains(ScopeNode inner) =>
            Start >= 0 && inner.Start >= Start && inner.End <= End;
    }
}
