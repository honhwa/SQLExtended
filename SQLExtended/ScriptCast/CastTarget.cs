using System;
using System.Linq;

namespace SQLExtended.ScriptCast
{

    /// <summary>One database to cast to. The connection string is the server's Object Explorer one, harvested credential-free for Entra.</summary>
    internal sealed class CastTarget(string server, string database, string serverConnectionString)
    {
        public string Server { get; } = server;
        public string Database { get; } = database;
        public string ServerConnectionString { get; } = serverConnectionString;
    }
}
