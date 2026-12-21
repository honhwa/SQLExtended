using System;

namespace SQLExtended.Formatting
{
    public enum InsertTemplateStyleOption
    {
        /// <summary>(cols) VALUES (vals) form.</summary>
        Values,
        /// <summary>(cols) SELECT col = val, ... form.</summary>
        SelectAssign
    }
}
