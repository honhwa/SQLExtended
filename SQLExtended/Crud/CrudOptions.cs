using System;
using System.Collections.Generic;
using System.Linq;

namespace SQLExtended.Crud
{

    /// <summary>Generation options. Templates are raw procedure bodies with placeholders.</summary>
    public sealed class CrudOptions
    {
        public bool CreateOrAlter { get; set; }

        /// <summary>
        /// Placeholders: {Table}, {Columns}, {KeyWhere}, {SetList}, {Values}, {ParamList}. A custom template
        /// replaces the default body for that kind; {Table} is always substituted.
        /// </summary>
        public Dictionary<CrudKind, string> Templates { get; } = new();
    }
}
