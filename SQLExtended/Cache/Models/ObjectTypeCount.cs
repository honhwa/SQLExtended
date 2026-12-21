using System;

namespace SQLExtended.Cache.Models
{

    /// <summary>A count of cached objects of one display category (e.g. "Tables", "Views").</summary>
    internal sealed class ObjectTypeCount
    {
        public string Label { get; set; }
        public int Count { get; set; }
    }
}
