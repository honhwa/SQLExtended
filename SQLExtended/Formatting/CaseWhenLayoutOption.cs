using System;

namespace SQLExtended.Formatting
{
    public enum CaseWhenLayoutOption
    {
        /// <summary>Leave ScriptDom's layout alone.</summary>
        Unchanged,
        /// <summary>
        /// CASE alone on its line, every WHEN/ELSE one indent level under it, END back at the CASE's column:
        /// <code>
        /// CASE
        ///     WHEN a THEN 1
        ///     ELSE 0
        /// END
        /// </code>
        /// </summary>
        Stacked,
        /// <summary>
        /// The first WHEN stays on the CASE line and the rest align under it, END at the CASE's column:
        /// <code>
        /// CASE WHEN a THEN 1
        ///      WHEN b THEN 2
        ///      ELSE 0
        /// END
        /// </code>
        /// </summary>
        WhenAligned
    }
}
