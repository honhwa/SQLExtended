using System;
using System.Linq;

namespace SQLExtended.Qualify
{

    /// <summary>
    /// The object a FROM item names, as the column lookup is asked for it. Server, Database and Schema are null where the
    /// reference left them out; Name keeps its sigil for a temp table or table variable ("#t", "@t").
    /// </summary>
    internal sealed class QualifierTableName(string server, string database, string schema, string name)
    {
        public string Server { get; } = server;
        public string Database { get; } = database;
        public string Schema { get; } = schema;
        public string Name { get; } = name;

        public override string ToString() => string.Join(".", new[] { Server, Database, Schema, Name }.Where(p => p != null));
    }
}
