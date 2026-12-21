using System;
using System.Linq;

namespace SQLExtended.Formatting
{

    /// <summary>What <see cref="SelectionFormatter.Format"/> decided: the span of the document to replace, and with what.</summary>
    public sealed class SelectionFormatResult
    {
        public bool Success { get; private set; }
        public string ErrorMessage { get; private set; }

        /// <summary>Start of the replaced span, as an offset into the document text.</summary>
        public int Start { get; private set; }

        /// <summary>End of the replaced span (exclusive).</summary>
        public int End { get; private set; }

        public string Replacement { get; private set; }

        /// <summary>Something worth telling the user alongside success — a rule that was skipped, and why.</summary>
        public string Note { get; private set; }

        internal static SelectionFormatResult Fail(string message) => new() { ErrorMessage = message };

        internal static SelectionFormatResult Ok(int start, int end, string replacement, string note = null) =>
            new() { Success = true, Start = start, End = end, Replacement = replacement, Note = note };
    }
}
