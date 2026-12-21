using System;
using System.Collections.Generic;
using System.Linq;

namespace SQLExtended.Alias
{

    /// <summary>
    /// One alias (or table name used as a qualifier) and every column reference bound to it in scope.
    /// </summary>
    public sealed class AliasBinding
    {
        public string Name { get; set; }
        public AliasOccurrence Declaration { get; set; }
        public IReadOnlyList<AliasOccurrence> References { get; set; } = Array.Empty<AliasOccurrence>();

        // Scope info used by AliasRename for taken/shadow checks. Populated only for bindings produced by
        // AnalyzeAll; the public surface stays independent of the visitor internals.
        internal ScopeNode Scope { get; set; }
        internal bool IsAlias { get; set; }
    }
}
