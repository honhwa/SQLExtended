using System;
using System.Collections.Generic;
using System.Linq;

namespace SQLExtended.Qualify
{

    /// <summary>How an expanded <c>*</c> lays out its column list: on one line, or one column per line under the first.</summary>
    internal sealed class StarListLayout
    {
        public bool Stacked { get; set; }
        public bool LeadingCommas { get; set; }

        /// <summary>The leading comma sits at the column's own indent rather than being pulled back two characters.</summary>
        public bool LeadingCommaKeepIndent { get; set; }

        /// <summary>Whitespace reaching from the start of the line to the <c>*</c> — see <see cref="IndentFor"/>.</summary>
        public string Indent { get; set; } = "";

        public string NewLine { get; set; } = "\r\n";

        /// <summary>The text in front of the <c>*</c> on its line, as whitespace: tabs kept, everything else a space, so the
        /// stacked columns line up under the first whatever the tab width.</summary>
        public static string IndentFor(string lineTextBeforeStar) =>
            new((lineTextBeforeStar ?? "").Select(c => c == '\t' ? '\t' : ' ').ToArray());

        public string Join(IReadOnlyList<string> items)
        {
            if (!Stacked)
                return string.Join(", ", items);
            if (!LeadingCommas)
                return string.Join("," + NewLine + Indent, items);

            string commaIndent = !LeadingCommaKeepIndent && Indent.EndsWith("  ", StringComparison.Ordinal) ? Indent.Substring(0, Indent.Length - 2) : Indent;
            return string.Join(NewLine + commaIndent + ", ", items);
        }
    }
}
