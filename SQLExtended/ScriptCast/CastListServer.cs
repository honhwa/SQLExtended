using System;
using System.Collections.Generic;
using System.Linq;

namespace SQLExtended.ScriptCast
{

    /// <summary>One server in a Cast List and the databases ticked on it.</summary>
    internal sealed class CastListServer(string server, List<string> databases)
    {
        public string Server { get; } = server;
        public List<string> Databases { get; } = databases;
    }
}
