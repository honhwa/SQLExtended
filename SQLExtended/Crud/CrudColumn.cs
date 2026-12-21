using System;
using System.Linq;

namespace SQLExtended.Crud
{

    /// <summary>A column as the generator needs it, adapted from the schema cache by the command layer.</summary>
    public sealed class CrudColumn
    {
        public string Name { get; set; }
        public string DataType { get; set; }
        public bool Identity { get; set; }
        public bool Computed { get; set; }
        public bool RowVersion { get; set; }
        public bool Nullable { get; set; }
    }
}
