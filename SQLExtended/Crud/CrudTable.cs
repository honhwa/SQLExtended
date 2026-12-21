using System;
using System.Collections.Generic;
using System.Linq;

namespace SQLExtended.Crud
{

    /// <summary>A table and its key. Primary-key column names are unbracketed.</summary>
    public sealed class CrudTable
    {
        public string Schema { get; set; }
        public string Name { get; set; }
        public List<CrudColumn> Columns { get; set; } = new();
        public List<string> PrimaryKey { get; set; } = new();
    }
}
