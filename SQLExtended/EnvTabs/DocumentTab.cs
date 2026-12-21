using Microsoft.VisualStudio.Shell.Interop;
using System;

namespace SQLExtended.EnvTabs
{

    /// <summary>One open document tab, as much of it as this subsystem needs.</summary>
    internal sealed class DocumentTab
    {
        public IVsWindowFrame Frame { get; set; }

        /// <summary>Full path of the document. This is what the shell matches colour regexes against.</summary>
        public string Path { get; set; }

        /// <summary>The caption as it stands, which may already carry a prefix we added.</summary>
        public string Caption { get; set; }

        public IVsHierarchy Hierarchy { get; set; }
        public uint ItemId { get; set; }
        public bool IsActive { get; set; }
    }
}
