using System;
using System.Linq;

namespace SQLExtended.Execution
{

    /// <summary>What <see cref="CurrentStatementFinder.Find"/> decided: the span of the document to run, or why there is none.</summary>
    public sealed class CurrentStatementResult
    {
        public bool Success { get; private set; }

        /// <summary>Why nothing was found, worded to follow "Execute Current Statement: ".</summary>
        public string ErrorMessage { get; private set; }

        /// <summary>Start of the statement, as an offset into the document text.</summary>
        public int Start { get; private set; }

        /// <summary>End of the statement (exclusive).</summary>
        public int End { get; private set; }

        internal static CurrentStatementResult Fail(string message) => new() { ErrorMessage = message };

        internal static CurrentStatementResult Ok(int start, int end) => new() { Success = true, Start = start, End = end };
    }
}
