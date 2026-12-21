using System;

namespace SQLExtended.Formatting
{
    public enum SelectColumnLayoutOption
    {
        SameLine,
        StackedIndented,
        StackedAligned,
        /// <summary>
        /// SELECT keyword alone on its line; every column on its own line indented one level
        /// under SELECT (FROM/WHERE/etc. stay at the SELECT keyword's level). Combined with
        /// leading commas this yields the classic stacked T-SQL layout.
        /// </summary>
        StackedFirstOnNewLine
    }
}
