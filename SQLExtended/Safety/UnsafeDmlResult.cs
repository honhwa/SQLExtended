using System.Collections.Generic;
using System.Linq;

namespace SQLExtended.Safety
{
    internal sealed class UnsafeDmlResult
    {
        public List<UnsafeDmlFinding> Findings { get; } = new();

        /// <summary>
        /// The script did not parse, so nothing was checked. The guard lets it through — the server reports the
        /// syntax error itself — but this is also what SQLCMD-mode scripts (<c>:setvar</c>, <c>$(var)</c>) look like.
        /// </summary>
        public bool ParseFailed { get; set; }
    }
}
