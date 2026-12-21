using System;
using System.Collections.Generic;
using System.Linq;

namespace SQLExtended.SchemaCompare.Engine
{

    /// <summary>
    /// One database object, gathered from every statement that defines it on one side, wherever those statements were
    /// written. An SMO export puts a table's indexes, defaults and FKs in the table's file as separate statements and a
    /// project puts them inline or in other files, so objects are matched by name, never by file path.
    /// </summary>
    public sealed class SchemaObject
    {
        public SchemaObject(SchemaObjectType type, string schema, string name)
        {
            Type = type;
            Schema = schema ?? "";
            Name = name ?? "";
        }

        public SchemaObjectType Type { get; }

        public string Schema { get; }

        public string Name { get; }

        /// <summary>For a DML trigger, the table or view it is on ("schema.name").</summary>
        public string Parent { get; set; }

        public List<SourceStatement> Statements { get; } = new();

        public string DisplayName => Schema.Length == 0 ? Name : Schema + "." + Name;

        public string Key => MakeKey(Type, Schema, Name);

        public bool IsSecurity => Type is SchemaObjectType.User or SchemaObjectType.Role or SchemaObjectType.Login or SchemaObjectType.Permissions;

        public IEnumerable<string> Files => Statements.Select(s => s.File).Distinct(StringComparer.OrdinalIgnoreCase);

        public static string MakeKey(SchemaObjectType type, string schema, string name)
            => type + "|" + (schema ?? "").ToUpperInvariant() + "|" + (name ?? "").ToUpperInvariant();

        public override string ToString() => Type + " " + DisplayName;
    }
}
