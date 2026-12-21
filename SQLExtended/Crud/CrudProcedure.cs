using System;
using System.Linq;

namespace SQLExtended.Crud
{
    public sealed class CrudProcedure
    {
        public CrudKind Kind { get; set; }
        public string Name { get; set; }
        public string Sql { get; set; }
    }
}
