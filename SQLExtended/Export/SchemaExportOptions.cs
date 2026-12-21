using System;
using System.Linq;

namespace SQLExtended.Export
{

    /// <summary>
    /// What the SQLExtended layout adds to SMO's scripts (issue #21). All on by default; the MSSQLDump layout ignores them,
    /// because its every rule copies MSSQLDump.
    /// </summary>
    public sealed class SchemaExportOptions
    {
        /// <summary>GRANT / DENY statements, in the file of the object they are on (database-wide ones in the grantee's file).</summary>
        public bool Permissions { get; set; } = true;

        /// <summary>Views, procedures, functions and triggers as CREATE OR ALTER rather than CREATE.</summary>
        public bool CreateOrAlter { get; set; } = true;

        /// <summary>The Security\Users, Security\Roles and Assemblies folders, with each principal's role memberships.</summary>
        public bool UsersRolesAssemblies { get; set; } = true;

        public static SchemaExportOptions Default => new();

        /// <summary>Plain SMO output, as the MSSQLDump layout needs.</summary>
        public static SchemaExportOptions None => new() { Permissions = false, CreateOrAlter = false, UsersRolesAssemblies = false };
    }
}
