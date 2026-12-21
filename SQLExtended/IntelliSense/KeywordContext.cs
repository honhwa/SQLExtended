using System;
using System.Linq;

namespace SQLExtended.IntelliSense
{

    /// <summary>
    /// Context flags indicating where a keyword is syntactically valid.
    /// Multiple flags can be combined for keywords valid in several contexts.
    /// </summary>
    [Flags]
    internal enum KeywordContext
    {
        None = 0,

        /// <summary>Start of a new statement (beginning of batch or after semicolon/GO).</summary>
        StatementStart = 1 << 0,

        /// <summary>After SELECT column list (before FROM).</summary>
        AfterSelect = 1 << 1,

        /// <summary>After FROM or JOIN table reference.</summary>
        AfterFrom = 1 << 2,

        /// <summary>After WHERE condition or inside WHERE clause.</summary>
        AfterWhere = 1 << 3,

        /// <summary>After GROUP BY / HAVING.</summary>
        AfterGroupBy = 1 << 4,

        /// <summary>After ORDER BY.</summary>
        AfterOrderBy = 1 << 5,

        /// <summary>Inside an expression (comparison operators, functions, etc.).</summary>
        Expression = 1 << 6,

        /// <summary>Inside a BEGIN...END block or after control flow keywords.</summary>
        Block = 1 << 7,

        /// <summary>After JOIN (expecting ON).</summary>
        AfterJoin = 1 << 8,

        /// <summary>After INSERT INTO table (expecting column list or VALUES).</summary>
        AfterInsert = 1 << 9,

        /// <summary>After UPDATE table (expecting SET).</summary>
        AfterUpdate = 1 << 10,

        /// <summary>After SET clause in UPDATE.</summary>
        AfterSet = 1 << 11,

        /// <summary>After SET TRANSACTION ISOLATION LEVEL (expecting the level). Deliberately not part of General.</summary>
        AfterIsolationLevel = 1 << 12,

        /// <summary>Valid almost everywhere as a general keyword.</summary>
        General = StatementStart | AfterSelect | AfterFrom | AfterWhere | AfterGroupBy |
                  AfterOrderBy | Expression | Block | AfterJoin | AfterInsert | AfterUpdate | AfterSet,
    }
}
