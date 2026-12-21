using System;
using System.Linq;

namespace SQLExtended.Formatting
{
    public class FormatResult
    {
        public string FormattedSql { get; }
        public bool Success { get; }
        public string ErrorMessage { get; }

        public FormatResult(string formattedSql, bool success, string errorMessage = null)
        {
            FormattedSql = formattedSql;
            Success = success;
            ErrorMessage = errorMessage;
        }
    }
}
