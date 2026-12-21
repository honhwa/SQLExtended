using System.Collections.Generic;
using SQLExtended.Cache;
using SQLExtended.Cache.Models;

namespace SQLExtended.QuickInfo;

/// <summary>Adapts the shared schema cache for one server + database to <see cref="IQuickInfoMetadata"/>.</summary>
internal sealed class CacheQuickInfoMetadata : IQuickInfoMetadata
{
    private readonly ISchemaCache _cache;
    private readonly string _connectionKey;
    private readonly string _database;

    public CacheQuickInfoMetadata(ISchemaCache cache, string connectionKey, string database)
    {
        _cache = cache;
        _connectionKey = connectionKey;
        _database = database;
    }

    public CachedObject FindObject(string schema, string name) =>
        _cache.FindObject(_connectionKey, _database, schema, name);

    public IReadOnlyList<CachedColumn> GetColumns(string schema, string tableName) =>
        _cache.GetColumns(_connectionKey, _database, schema, tableName);

    public IReadOnlyList<CachedIndex> GetIndexes(string schema, string tableName) =>
        _cache.GetIndexes(_connectionKey, _database, schema, tableName);

    public IReadOnlyList<CachedParameter> GetParameters(string schema, string objectName) =>
        _cache.GetParameters(_connectionKey, _database, schema, objectName);
}
