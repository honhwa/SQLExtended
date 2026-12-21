using System;
using System.Collections.Generic;

namespace SQLExtended.Cache.Models
{

    /// <summary>What the Schema Cache window shows for one linked server.</summary>
    internal sealed class LinkedServerSnapshot
    {
        public LinkedServerInfo Server { get; set; }
        public LinkedLoadState DatabasesState { get; set; }
        public string DatabasesError { get; set; }
        public DateTime? DatabasesLoadedUtc { get; set; }
        public IReadOnlyList<LinkedDatabaseSnapshot> Databases { get; set; } = Array.Empty<LinkedDatabaseSnapshot>();
    }
}
