using System;

namespace SQLExtended.EnvTabs
{

    /// <summary>What an auto-created rule keys on when the user connects somewhere unmapped.</summary>
    public enum EnvTabGrouping
    {
        /// <summary>One rule (one colour, one caption) per server, whatever database is selected.</summary>
        Server,

        /// <summary>One rule per server + database pair.</summary>
        ServerAndDatabase,
    }
}
