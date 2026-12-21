using System;
using System.Linq;

namespace SQLExtended.SchemaCompare.Engine
{

    /// <summary>Where one side of a compare came from.</summary>
    public enum SourceKind
    {
        /// <summary>A folder of scripts in the SQLExtended export shape (Tables\, Views\, …).</summary>
        Export,

        /// <summary>An SSDT / SDK-style database project (.sqlproj).</summary>
        DatabaseProject,

        /// <summary>Any other folder of .sql files.</summary>
        Folder,

        /// <summary>A live database, scripted into a cache folder in the export shape and read from there.</summary>
        Database,
    }
}
