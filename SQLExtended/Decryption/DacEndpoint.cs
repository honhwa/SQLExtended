using System;
using System.Collections.Generic;

namespace SQLExtended.Decryption
{

    /// <summary>
    /// What a server says about its own DAC. Every field is best effort: <see cref="Reached"/> is the only one
    /// that means anything on its own.
    /// </summary>
    internal sealed class DacEndpoint
    {
        private readonly List<int> _ports = new();

        /// <summary>The ordinary connection opened, so the rest of the fields are answers rather than guesses.</summary>
        public bool Reached { get; set; }

        /// <summary>
        /// Ports worth trying, in order. Never a claim that one of them is the DAC: the instance's normal
        /// endpoint is in here too, and only connecting and asking the session settles it.
        /// </summary>
        public IReadOnlyList<int> Ports => _ports;

        /// <summary><c>remote admin connections</c>. Null when the setting could not be read.</summary>
        public bool? RemoteAdminEnabled { get; set; }

        /// <summary>Whether this client is on a different machine from the server. Null when unknown.</summary>
        public bool? ClientIsRemote { get; set; }

        /// <summary>Whether the instance's TCP protocol is enabled. Null when unknown. Only read when no port was found.</summary>
        public bool? TcpEnabled { get; set; }

        /// <summary><c>SERVERPROPERTY('EngineEdition')</c>, or 0. 4 is Express, 5 Azure SQL Database.</summary>
        public int EngineEdition { get; set; }

        /// <summary>The server's host name, for the message that names the address that was tried.</summary>
        public string Host { get; set; }

        /// <summary>Why the probe failed, when it did.</summary>
        public string Error { get; set; }

        /// <summary>Azure SQL Database: a DAC exists, but only into a named user database — never into master.</summary>
        public bool HasNoDac => EngineEdition == 5;

        internal void AddPort(int port)
        {
            if (port > 0 && !_ports.Contains(port)) _ports.Add(port);
        }
    }
}
