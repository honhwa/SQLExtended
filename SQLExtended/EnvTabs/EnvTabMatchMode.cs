using System;

namespace SQLExtended.EnvTabs
{

    /// <summary>How a rule's server/database patterns are interpreted.</summary>
    public enum EnvTabMatchMode
    {
        /// <summary>Shell-style wildcards: <c>*</c> for any run, <c>?</c> for one character. The default.</summary>
        Wildcard,

        /// <summary>The pattern is a .NET regular expression, applied case-insensitively.</summary>
        Regex,
    }
}
