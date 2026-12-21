using System;
using System.Linq;

namespace SQLExtended.Qualify
{

    /// <summary>One column a SELECT-list <c>*</c> covers, as the column picker (issue #24) is offered it.</summary>
    internal sealed class StarColumn(string table, string alias, string column, string text, int tableIndex)
    {
        /// <summary>The table as the FROM names it (<c>dbo.Person</c>), or its alias for a source with no name of its own.</summary>
        public string Table { get; } = table;

        /// <summary>What goes in front of the column: the table's alias, new or existing, or its name when it has none. Null
        /// in an INSERT column list, where columns are never prefixed.</summary>
        public string Alias { get; } = alias;

        public string Column { get; } = column;

        /// <summary>What is inserted for it: <c>p.[Ongoing Qty]</c>.</summary>
        public string Text { get; } = text;

        /// <summary>Which of the star's tables it belongs to, in FROM order — two tables can share a name and an alias cannot.</summary>
        public int TableIndex { get; } = tableIndex;
    }
}
