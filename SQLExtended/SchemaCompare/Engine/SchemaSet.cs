using System;
using System.Collections.Generic;
using System.Linq;

namespace SQLExtended.SchemaCompare.Engine
{

    /// <summary>Everything read from one side.</summary>
    public sealed class SchemaSet
    {
        public SchemaSet(string rootPath, SourceKind kind)
        {
            RootPath = rootPath;
            Kind = kind;
        }

        public string RootPath { get; }

        /// <summary>Settable so a live database, read through its export folder, can say it is one.</summary>
        public SourceKind Kind { get; set; }

        public int FileCount { get; set; }

        public Dictionary<string, SchemaObject> Objects { get; } = new(StringComparer.Ordinal);

        /// <summary>Files or batches that didn't parse, and anything else the user should know about this side.</summary>
        public List<string> Warnings { get; } = new();
    }
}
