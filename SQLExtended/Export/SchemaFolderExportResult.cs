using System;
using System.Collections.Generic;
using System.Linq;

namespace SQLExtended.Export
{

    /// <summary>Outcome of a folder export: what was written, what didn't make it, and why.</summary>
    internal sealed class SchemaFolderExportResult
    {
        public string RootFolder { get; set; }
        public int FilesWritten { get; set; }
        public int Failed { get; set; }

        /// <summary>True when the user stopped the export part-way. The files already written are still there.</summary>
        public bool Cancelled { get; set; }

        public List<string> Warnings { get; } = new();

        // What did not make it, in a form a caller can act on rather than only read. The window just shows the
        // warnings; SchemaExporter mirrors the tree into a git history, where a database, a type folder or a file
        // missing from this run would otherwise be committed as dropped. Each of these says "keep what was there".

        /// <summary>Databases that were not exported at all (not found, or failed outright). Raw names, not folder names.</summary>
        public List<string> FailedDatabases { get; } = new();

        /// <summary>Type folders whose objects could not be enumerated, as (raw database name, type folder).</summary>
        public List<(string Database, string Folder)> UnreadFolders { get; } = new();

        /// <summary>Full paths of files an object should have been written to and was not.</summary>
        public List<string> UnwrittenFiles { get; } = new();

        // Encrypted objects whose text was not recovered: modules (no file, and also in Failed and UnwrittenFiles) and DML
        // triggers (a comment in their table's file). SchemaExporter's change detection needs to tell these apart from other
        // failures: with decryption off they are the same every night, so they don't make an export "unclean".

        public int NotDecryptedModules { get; set; }
        public int NotDecryptedTriggers { get; set; }
    }
}
