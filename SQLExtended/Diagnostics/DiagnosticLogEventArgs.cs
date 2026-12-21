using System;
using System.Linq;

namespace SQLExtended.Diagnostics
{
    internal sealed class DiagnosticLogEventArgs : EventArgs
    {
        public DiagnosticLogEventArgs(DiagnosticLogEntry entry, bool isNew, DiagnosticLogEntry evicted)
        {
            Entry = entry;
            IsNew = isNew;
            Evicted = evicted;
        }

        public DiagnosticLogEntry Entry { get; }

        /// <summary>False when the entry was already in the buffer and only its repeat count moved.</summary>
        public bool IsNew { get; }

        /// <summary>The entry pushed off the end to make room, or null. The view removes it rather than rebuilding.</summary>
        public DiagnosticLogEntry Evicted { get; }
    }
}
