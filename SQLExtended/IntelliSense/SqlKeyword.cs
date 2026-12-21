using System;
using System.Linq;

namespace SQLExtended.IntelliSense
{

    /// <summary>
    /// Defines a T-SQL keyword for completion, including where it is syntactically valid.
    /// </summary>
    internal sealed class SqlKeyword
    {
        public string Text { get; }
        public KeywordContext ValidContexts { get; }

        /// <summary>
        /// False for a completion-only keyword: offered in the list but left out of the type-time recasing set,
        /// because one of its words is also a common column name (the LEVEL of ISOLATION LEVEL, the IO and
        /// PROFILE of STATISTICS). Recasing reads single words with no context, so it cannot tell the two apart.
        /// </summary>
        public bool Recase { get; }

        public SqlKeyword(string text, KeywordContext validContexts, bool recase = true)
        {
            Text = text;
            ValidContexts = validContexts;
            Recase = recase;
        }
    }
}
