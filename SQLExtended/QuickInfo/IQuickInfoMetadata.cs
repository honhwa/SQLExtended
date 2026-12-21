using System.Collections.Generic;
using SQLExtended.Cache.Models;

namespace SQLExtended.QuickInfo;

/// <summary>
/// The read-only metadata surface QuickInfo needs. Production implements it over the shared
/// <see cref="Cache.SchemaCache"/> (<see cref="CacheQuickInfoMetadata"/>); tests supply a fake.
/// All lookups must be in-memory — QuickInfo never queries the server.
/// </summary>
internal interface IQuickInfoMetadata
{
    /// <summary>Finds an object by name; a null/empty schema prefers dbo then the first match.</summary>
    CachedObject FindObject(string schema, string name);

    IReadOnlyList<CachedColumn> GetColumns(string schema, string tableName);

    IReadOnlyList<CachedIndex> GetIndexes(string schema, string tableName);

    IReadOnlyList<CachedParameter> GetParameters(string schema, string objectName);
}
