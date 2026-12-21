using System;
using System.Linq;

namespace SQLExtended.Export
{

    /// <summary>One row of sys.database_permissions, with its target and grantee resolved to names.</summary>
    internal sealed class PermissionRow
    {
        /// <summary>sys.database_permissions.class: 0 database, 1 object or column, 3 schema, 4 principal, 5 assembly, 6 type.</summary>
        public int Class { get; set; }

        /// <summary>sys.database_permissions.state: G grant, W grant with grant option, D deny, R revoke.</summary>
        public string State { get; set; }

        public string Permission { get; set; }
        public string Schema { get; set; }
        public string Name { get; set; }
        public string Column { get; set; }

        /// <summary>For class 4, what the target principal is: USER, ROLE or APPLICATION ROLE.</summary>
        public string PrincipalKind { get; set; }

        public string Grantee { get; set; }
    }
}
