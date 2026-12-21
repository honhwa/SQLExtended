using System;
using System.Collections.Generic;

namespace SQLExtended.Decryption
{

    /// <summary>What a decryption run produced, and what it could not.</summary>
    internal sealed class ModuleDecryptionResult
    {
        /// <summary>Decrypted text by "schema.name". Only entries that passed validation appear.</summary>
        public Dictionary<string, string> Definitions { get; } = new(StringComparer.OrdinalIgnoreCase);

        /// <summary>Per-object failures. One unreadable module costs that module, not the run.</summary>
        public List<string> Warnings { get; } = new();

        /// <summary>Set when no DAC could be opened, in which case nothing was decrypted at all.</summary>
        public string DacError { get; set; }

        public bool Cancelled { get; set; }
    }
}
