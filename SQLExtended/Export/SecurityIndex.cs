using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace SQLExtended.Export
{

    /// <summary>
    /// A database's permissions and role memberships, read in one query and handed out file by file. Each file gets its own,
    /// sorted: memberships first (as ALTER ROLE … ADD MEMBER in the member's file), then permissions.
    /// </summary>
    internal sealed class SecurityIndex
    {
        private readonly Dictionary<string, List<PermissionRow>> permissions = new(StringComparer.Ordinal);
        private readonly Dictionary<string, List<string>> memberOf = new(StringComparer.Ordinal);

        public bool IncludePermissions { get; set; } = true;
        public bool IncludeMemberships { get; set; } = true;

        public void AddPermission(PermissionRow row)
        {
            string key = ExportStatements.KeyFor(row);
            if (key == null) return;
            if (!permissions.TryGetValue(key, out var list)) permissions[key] = list = new List<PermissionRow>();
            list.Add(row);
        }

        public void AddMembership(string role, string member)
        {
            if (string.IsNullOrEmpty(role) || string.IsNullOrEmpty(member)) return;
            string key = ExportStatements.PrincipalKey(member);
            if (!memberOf.TryGetValue(key, out var list)) memberOf[key] = list = new List<string>();
            list.Add(role);
        }

        /// <summary>
        /// The batches to append to the file of the object <paramref name="key"/> names, each followed by GO and a blank line,
        /// as the rest of the file is. Empty when there are none.
        /// </summary>
        public string ScriptFor(string key)
        {
            if (key == null) return "";
            var sb = new StringBuilder();

            if (IncludeMemberships && memberOf.TryGetValue(key, out var roles))
            {
                string member = key.Substring(key.IndexOf('|') + 1);
                AppendBatch(sb, roles.OrderBy(r => r, StringComparer.Ordinal).Distinct().Select(r => ExportStatements.AddMember(r, member)));
            }

            if (IncludePermissions && permissions.TryGetValue(key, out var rows))
            {
                var ordered = rows
                    .OrderBy(r => r.Class)
                    .ThenBy(r => r.Column ?? "", StringComparer.Ordinal)
                    .ThenBy(r => r.Permission ?? "", StringComparer.Ordinal)
                    .ThenBy(r => r.State ?? "", StringComparer.Ordinal)
                    .ThenBy(r => r.Grantee ?? "", StringComparer.Ordinal)
                    .ThenBy(r => r.Name ?? "", StringComparer.Ordinal);
                AppendBatch(sb, ordered.Select(ExportStatements.Statement).Where(s => s != null));
            }

            return sb.ToString();
        }

        private static void AppendBatch(StringBuilder sb, IEnumerable<string> statements)
        {
            var list = statements.ToList();
            if (list.Count == 0) return;
            foreach (string statement in list) sb.Append(statement).Append("\r\n");
            sb.Append("GO\r\n\r\n");
        }
    }
}
