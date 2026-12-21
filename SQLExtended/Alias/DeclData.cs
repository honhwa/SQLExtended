using System;
using System.Linq;

namespace SQLExtended.Alias
{
    internal sealed class DeclData
    {
        internal string Name;
        internal int Start;
        internal int Length;
        internal ScopeNode Scope;
        internal bool IsAlias;
    }
}
