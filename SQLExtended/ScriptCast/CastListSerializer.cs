using System;
using System.Collections.Generic;
using System.Linq;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace SQLExtended.ScriptCast
{

    /// <summary>Reads and writes Cast List JSON. Pure; linked into the tests.</summary>
    internal static class CastListSerializer
    {
        // Keys that would carry a credential if someone added one by hand. Ignored with an issue, never read.
        private static readonly string[] CredentialKeys = { "password", "pwd", "user", "userid", "user id", "uid", "login", "connectionstring", "accesstoken", "token" };

        public static CastList Parse(string json, string fallbackName = "")
        {
            JToken root;
            try
            {
                root = JToken.Parse(json ?? "");
            }
            catch (JsonReaderException ex)
            {
                throw new CastListFormatException($"Not valid JSON: {ex.Message}");
            }

            if (root is not JObject obj)
                throw new CastListFormatException("A Cast List must be a JSON object with a \"servers\" array.");

            var list = new CastList
            {
                Name = StringValue(obj, "name") ?? fallbackName ?? "",
                Description = StringValue(obj, "description") ?? "",
            };
            if (string.IsNullOrWhiteSpace(list.Name)) list.Name = fallbackName ?? "";

            if (Property(obj, "servers")?.Value is not JArray servers)
                throw new CastListFormatException("A Cast List must have a \"servers\" array.");

            var byServer = new Dictionary<string, CastListServer>(StringComparer.Ordinal);

            for (int i = 0; i < servers.Count; i++)
            {
                string where = $"servers[{i}]";
                if (servers[i] is not JObject entry)
                {
                    list.Issues.Add($"{where}: not an object; skipped.");
                    continue;
                }

                string server = StringValue(entry, "server")?.Trim();
                if (string.IsNullOrEmpty(server))
                {
                    list.Issues.Add($"{where}: no \"server\" name; skipped.");
                    continue;
                }
                where = $"{where} ({server})";

                foreach (var p in entry.Properties())
                    if (CredentialKeys.Contains(p.Name.Trim().ToLowerInvariant()))
                        list.Issues.Add($"{where}: \"{p.Name}\" ignored. Cast Lists never carry credentials; the server's Object Explorer connection is used.");

                string key = CastServerName.Normalize(server);
                if (!byServer.TryGetValue(key, out var target))
                {
                    target = new CastListServer(server, new List<string>());
                    byServer.Add(key, target);
                    list.Servers.Add(target);
                }
                else
                {
                    list.Issues.Add($"{where}: server listed more than once; its databases were merged.");
                }

                var dbProp = Property(entry, "databases");
                if (dbProp == null)
                {
                    list.Issues.Add($"{where}: no \"databases\" array; nothing selected on it.");
                    continue;
                }
                if (dbProp.Value is not JArray dbs)
                {
                    list.Issues.Add($"{where}: \"databases\" is not an array; skipped.");
                    continue;
                }

                for (int d = 0; d < dbs.Count; d++)
                {
                    if (dbs[d].Type != JTokenType.String || string.IsNullOrWhiteSpace((string)dbs[d]))
                    {
                        list.Issues.Add($"{where}: databases[{d}] is not a database name; skipped.");
                        continue;
                    }

                    string db = ((string)dbs[d]).Trim();
                    if (target.Databases.Any(x => string.Equals(x, db, StringComparison.OrdinalIgnoreCase)))
                    {
                        list.Issues.Add($"{where}: database \"{db}\" listed more than once.");
                        continue;
                    }
                    target.Databases.Add(db);
                }
            }

            return list;
        }

        public static string Serialize(CastList list)
        {
            var root = new JObject
            {
                ["name"] = list.Name ?? "",
                ["description"] = list.Description ?? "",
                ["servers"] = new JArray(list.Servers.Select(s => new JObject
                {
                    ["server"] = s.Server,
                    ["databases"] = new JArray(s.Databases.Cast<object>().ToArray()),
                })),
            };
            return root.ToString(Newtonsoft.Json.Formatting.Indented);
        }

        // JSON written by hand gets the case wrong; "Servers" is as clearly meant as "servers".
        private static JProperty Property(JObject obj, string name)
            => obj.Properties().FirstOrDefault(p => string.Equals(p.Name, name, StringComparison.OrdinalIgnoreCase));

        private static string StringValue(JObject obj, string name)
            => Property(obj, name)?.Value is JValue { Type: JTokenType.String } v ? (string)v : null;
    }
}
