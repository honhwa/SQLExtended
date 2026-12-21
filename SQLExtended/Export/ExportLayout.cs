using System;
using System.Linq;

namespace SQLExtended.Export
{

    /// <summary>How the folder export lays its files out.</summary>
    public enum ExportLayout
    {
        /// <summary>A folder per type ("Stored Procedures"), "schema.name.sql", UTF-8 with a BOM, CRLF. The default.</summary>
        SQLExtended = 0,

        /// <summary>
        /// The layout MSSQLDump (github.com/magicprinc/mssqldump) writes, so an export from either tool lines up
        /// file-for-file against the other in a folder compare (issue #21).
        /// </summary>
        MssqlDump = 1,
    }
}
