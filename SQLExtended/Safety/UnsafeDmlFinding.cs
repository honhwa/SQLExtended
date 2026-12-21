using System.Linq;

namespace SQLExtended.Safety
{

    /// <summary>One statement that would remove data or an object: UPDATE/DELETE with no WHERE, a TRUNCATE, or a DROP.</summary>
    internal sealed class UnsafeDmlFinding
    {
        public string Kind { get; set; }    // "UPDATE", "DELETE", "TRUNCATE" or "DROP"
        public string Target { get; set; }
        public int Line { get; set; }
        public string Snippet { get; set; }
    }
}
