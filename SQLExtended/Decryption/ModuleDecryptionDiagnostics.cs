using System;
using System.Collections.Generic;

namespace SQLExtended.Decryption
{

    /// <summary>
    /// A plain-English account of the last decryption run, for the callers that have no other way to report
    /// one — chiefly the schema cache load, which runs on a timer with no UI attached. Without this, a run that
    /// decrypted nothing and a run that was never attempted look identical from the outside, which is exactly
    /// the state "the decrypt isn't working" leaves you in.
    /// </summary>
    internal sealed class ModuleDecryptionDiagnostics
    {
        public ModuleDecryptionDiagnostics(string server, string database, int requested, ModuleDecryptionResult result)
        {
            Server = server;
            Database = database;
            Requested = requested;
            Succeeded = result.Definitions.Count;
            DacError = result.DacError;
            Warnings = new List<string>(result.Warnings);
            WhenUtc = DateTime.UtcNow;
        }

        public string Server { get; }
        public string Database { get; }
        public int Requested { get; }
        public int Succeeded { get; }
        public string DacError { get; }
        public IReadOnlyList<string> Warnings { get; }
        public DateTime WhenUtc { get; }

        /// <summary>Set once the message has been put in front of the user, so it is not re-stuck every rebuild.</summary>
        public bool Reported { get; set; }

        public bool HasProblem => Succeeded < Requested;

        /// <summary>
        /// One line, leading with the count so a partial success is not mistaken for a total one, and carrying
        /// the first actual reason — a count with no cause is not diagnosable.
        /// </summary>
        public string Summary
        {
            get
            {
                string scope = string.IsNullOrEmpty(Database) ? Server : $"{Server}/{Database}";
                string head = $"Encrypted modules on {scope}: {Succeeded} of {Requested} decrypted";

                if (!string.IsNullOrEmpty(DacError)) return $"{head} — {DacError}";
                if (Warnings.Count > 0) return $"{head} — {Warnings[0]}" + (Warnings.Count > 1 ? $" (+{Warnings.Count - 1} more)" : "");
                return head + ".";
            }
        }
    }
}
