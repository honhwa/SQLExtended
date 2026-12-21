using System;
using System.Linq;

namespace SQLExtended.Monitoring
{

    /// <summary>
    /// One dashboard's pin: the connection it was opened with, and the names to show for it.
    ///
    /// The connection is kept exactly as it was harvested, not normalised to a database. Each dashboard re-points it
    /// at whatever it needs on every poll (msdb, master, the distribution database, a subscriber database), and the
    /// replication monitor needs three at once — so normalising here would throw away what it has to derive from.
    /// </summary>
    internal sealed class MonitorPin
    {
        /// <summary>The pinned connection as harvested, or null while unpinned.</summary>
        public string Connection { get; private set; }

        /// <summary>The instance this window connects <i>through</i>, i.e. the connection string's Data Source.</summary>
        public string Target { get; private set; }

        /// <summary>
        /// The login the pinned connection authenticates as, as far as the connection string can say — see
        /// <see cref="MonitorWindows.ConnectionLogin"/>. Every reading and every action in these windows is taken as
        /// this login, and with several windows open on servers reached with different rights the header is the only
        /// place that is visible.
        /// </summary>
        public string Login { get; private set; }

        /// <summary>Matching identity — see <see cref="MonitorWindows.ServerKey"/>.</summary>
        public string ServerKey { get; private set; }

        public bool IsPinned => !string.IsNullOrEmpty(Connection);

        /// <summary>
        /// Pins to a connection. Returns true when this is a <i>different</i> instance than the one already pinned,
        /// which is the signal to throw away per-server state: cached capability probes, delta baselines, history
        /// buffers and the grids themselves all describe the old server and none of it transfers.
        /// </summary>
        public bool Set(string connectionString)
        {
            string key = MonitorWindows.ServerKey(connectionString);
            bool changed = !string.Equals(key, ServerKey, StringComparison.Ordinal);

            Connection = connectionString;
            Target = MonitorWindows.ServerTarget(connectionString);
            Login = MonitorWindows.ConnectionLogin(connectionString);
            ServerKey = key;

            return changed;
        }

        /// <summary>
        /// The tooltip for the window's server label. Names the connect target even when it agrees with the server's
        /// own name, because it answers both "which of these windows is which" and "why does this not say what I
        /// typed" — behind an availability-group listener or a CNAME the two differ.
        /// </summary>
        public string Describe(string displayName, string login = null)
        {
            if (Target == null) return null;

            string alias = string.Equals(Target, displayName, StringComparison.OrdinalIgnoreCase) ? "" : $" (reports itself as {displayName})";
            string as_ = string.IsNullOrEmpty(login) ? "" : $"  Connected as {login}.";
            return "Pinned to " + Target + alias + "." + as_ + "  This window keeps this connection regardless of which query window has focus.";
        }

        /// <summary>
        /// What to show as the login: the server's own answer when a poll has produced one, else what the connection
        /// string says. Same preference order as the server name — the server is authoritative (it resolves a Windows
        /// group login, an alias, a contained user), but it is only known once a poll has succeeded.
        /// </summary>
        public string LoginFor(string reportedLogin) => string.IsNullOrWhiteSpace(reportedLogin) ? Login : reportedLogin.Trim();
    }
}
