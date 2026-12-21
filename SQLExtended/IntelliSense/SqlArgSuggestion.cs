using System;
using System.Linq;

namespace SQLExtended.IntelliSense
{

    /// <summary>
    /// A suggestion offered for a function argument position (a data type or a datepart).
    /// </summary>
    internal sealed class SqlArgSuggestion
    {
        public SqlArgSuggestion(string name, string detail, string sortKey)
        {
            Name = name;
            Detail = detail;
            SortKey = sortKey ?? name;
        }

        public string Name { get; }
        public string Detail { get; }
        public string SortKey { get; }
    }
}
