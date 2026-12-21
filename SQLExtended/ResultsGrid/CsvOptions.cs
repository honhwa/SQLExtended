using System;
using System.Collections.Generic;

namespace SQLExtended.ResultsGrid
{

    /// <summary>Build options for <see cref="CsvBuilder.Build"/>.</summary>
    public sealed class CsvOptions
    {
        /// <summary>Prepend the column names as the first row.</summary>
        public bool IncludeHeader { get; set; }

        /// <summary>Column names used when <see cref="IncludeHeader"/> is on.</summary>
        public List<string> Header { get; } = new();

        /// <summary>Quote every field, not just those that need it.</summary>
        public bool QuoteAll { get; set; }

        /// <summary>Written for a NULL cell; null (the default) means an empty field.</summary>
        public string NullToken { get; set; }

        /// <summary>
        /// Prefix a leading <c>= + - @</c> with an apostrophe so a spreadsheet does not execute the cell as a
        /// formula. On by default; the command lets the user turn it off for data that is known safe.
        /// </summary>
        public bool GuardFormula { get; set; } = true;

        /// <summary>Field separator.</summary>
        public char Delimiter { get; set; } = ',';

        /// <summary>Prepend the UTF-8 BOM, for spreadsheet apps that otherwise misread non-ASCII text.</summary>
        public bool Utf8Bom { get; set; }
    }
}
