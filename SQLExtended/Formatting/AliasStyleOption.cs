using System;

namespace SQLExtended.Formatting
{
    public enum AliasStyleOption
    {
        AS,
        NoAS,
        Unchanged,
        /// <summary>
        /// SELECT column aliases as "Alias = expression" instead of "expression AS Alias".
        /// Table aliases in FROM/JOIN are left alone (they cannot use this syntax).
        /// </summary>
        ColumnEquals
    }
}
