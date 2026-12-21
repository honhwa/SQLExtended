using SQLExtended.Cache.Models;
using System;
using System.Collections.Generic;

namespace SQLExtended.Cache
{

    /// <summary>
    /// Container for all schema data loaded for a single database.
    /// </summary>
    internal sealed class DatabaseCacheData
    {
        public List<CachedObject> Objects { get; set; } = new();
        public List<CachedColumn> Columns { get; set; } = new();
        public List<CachedIndex> Indexes { get; set; } = new();
        public List<CachedForeignKey> ForeignKeys { get; set; } = new();
        public List<CachedParameter> Parameters { get; set; } = new();
    }
}
