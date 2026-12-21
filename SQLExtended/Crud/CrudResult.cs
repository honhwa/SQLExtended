using System;
using System.Collections.Generic;
using System.Linq;

namespace SQLExtended.Crud
{
    public sealed class CrudResult
    {
        public IReadOnlyList<CrudProcedure> Procedures { get; set; }
        public string CombinedScript { get; set; }
    }
}
