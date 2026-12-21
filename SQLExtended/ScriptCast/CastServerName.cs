using System;
using System.Linq;

namespace SQLExtended.ScriptCast
{

    /// <summary>
    /// Matches a Cast List's server against Object Explorer's. A list written on one machine says
    /// <c>tcp:sql-eu-01,1433</c> where another's Object Explorer shows <c>SQL-EU-01</c>; and <c>.</c>, <c>(local)</c>,
    /// <c>localhost</c> and <c>127.0.0.1</c> are one server. Anything subtler (a CNAME, an AG listener vs a node) is a
    /// different name and stays different.
    /// </summary>
    internal static class CastServerName
    {
        public static string Normalize(string server)
        {
            string s = (server ?? "").Trim().ToLowerInvariant();
            foreach (var prefix in new[] { "tcp:", "np:", "lpc:" })
                if (s.StartsWith(prefix, StringComparison.Ordinal)) s = s.Substring(prefix.Length);

            if (s.EndsWith(",1433", StringComparison.Ordinal)) s = s.Substring(0, s.Length - 5);

            string host = s, instance = "";
            int slash = s.IndexOf('\\');
            if (slash >= 0) { host = s.Substring(0, slash); instance = s.Substring(slash); }

            if (host is "." or "(local)" or "localhost" or "127.0.0.1" or "(localdb)") host = host == "(localdb)" ? host : "(local)";
            return host + instance;
        }

        public static bool Same(string a, string b) => Normalize(a) == Normalize(b);
    }
}
