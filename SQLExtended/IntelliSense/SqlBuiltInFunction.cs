using System;
using System.Collections.Generic;
using System.Linq;

namespace SQLExtended.IntelliSense
{

    /// <summary>
    /// Describes a built-in T-SQL function (e.g. GETDATE, DATEADD, STRING_SPLIT) for
    /// IntelliSense completion and signature help. These are not stored in the schema
    /// cache — they are intrinsic to the language and available without a connection.
    /// </summary>
    internal sealed class SqlBuiltInFunction
    {
        public SqlBuiltInFunction(
            string name, string category, string returnType, string description,
            IReadOnlyList<BuiltInParam> parameters, bool requiresParentheses)
        {
            Name = name;
            Category = category;
            ReturnType = returnType;
            Description = description;
            Parameters = parameters;
            RequiresParentheses = requiresParentheses;
        }

        public string Name { get; }
        public string Category { get; }
        public string ReturnType { get; }
        public string Description { get; }
        public IReadOnlyList<BuiltInParam> Parameters { get; }

        /// <summary>
        /// True for ordinary functions called with parentheses (even no-argument ones
        /// like GETDATE()). False for niladic functions that take no parentheses at all
        /// (e.g. CURRENT_TIMESTAMP, SESSION_USER).
        /// </summary>
        public bool RequiresParentheses { get; }

        /// <summary>
        /// The full signature, e.g. "DATEADD(datepart, number, date)" or "GETDATE()"
        /// or "CURRENT_TIMESTAMP".
        /// </summary>
        public string Signature => RequiresParentheses
            ? $"{Name}({string.Join(", ", Parameters.Select(p => p.Display))})"
            : Name;
    }
}
