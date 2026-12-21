using System;

namespace SQLExtended.Cache.Models
{

    /// <summary>What the Schema Cache window shows for one database on a linked server.</summary>
    internal sealed class LinkedDatabaseSnapshot
    {
        public string Name { get; set; }
        public LinkedLoadState ObjectsState { get; set; }
        public string ObjectsError { get; set; }
        public int TableCount { get; set; }
        public int ViewCount { get; set; }
        public int OtherCount { get; set; }

        /// <summary>Tables whose columns have been read so far — those are loaded one table at a time, as they are used.</summary>
        public int TablesWithColumns { get; set; }
    }
}
