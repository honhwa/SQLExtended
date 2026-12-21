using System;
using System.Linq;

namespace SQLExtended.SchemaCompare.Engine
{

    /// <summary>One object in the result list: the object on each side (either may be missing) and their compared text.</summary>
    public sealed class CompareItem
    {
        public SchemaObjectType Type { get; set; }
        public string Schema { get; set; }
        public string Name { get; set; }
        public CompareStatus Status { get; set; }
        public SchemaObject Left { get; set; }
        public SchemaObject Right { get; set; }
        public string LeftText { get; set; }
        public string RightText { get; set; }

        public string DisplayName => string.IsNullOrEmpty(Schema) ? Name : Schema + "." + Name;
    }
}
