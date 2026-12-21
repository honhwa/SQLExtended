using System;
using System.Linq;

namespace SQLExtended.Qualify
{
    internal sealed class ColumnQualifierResult
    {
        public bool Success { get; set; }
        public string Sql { get; set; }
        public string ErrorMessage { get; set; }
        public int TablesAliased { get; set; }
        public int ColumnsQualified { get; set; }

        /// <summary>Unqualified column references left as written: not found, ambiguous, or in a scope with a source whose
        /// columns are unknown.</summary>
        public int ColumnsLeft { get; set; }
    }
}
