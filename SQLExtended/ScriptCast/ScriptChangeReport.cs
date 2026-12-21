using System.Collections.Generic;
using System.Linq;

namespace SQLExtended.ScriptCast
{

    /// <summary>What <see cref="ScriptCastAnalyzer"/> found: the kinds of statement that may change data or schema.</summary>
    internal sealed class ScriptChangeReport
    {
        /// <summary>Distinct statement kinds in script order, e.g. <c>UPDATE</c>, <c>CREATE PROCEDURE</c>, <c>EXEC</c>.</summary>
        public List<string> Kinds { get; } = new();

        /// <summary>The script didn't parse (or is SQLCMD), so nothing could be ruled out. Treated as changing.</summary>
        public bool ParseFailed { get; set; }

        public bool MayChange => ParseFailed || Kinds.Count > 0;
    }
}
