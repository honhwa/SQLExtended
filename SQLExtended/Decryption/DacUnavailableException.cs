using System;

namespace SQLExtended.Decryption
{

    /// <summary>
    /// A DAC could not be opened. Separate from the per-object failures because it stops the whole run rather
    /// than one object, and the caller reports it once instead of once per module.
    /// </summary>
    internal sealed class DacUnavailableException : Exception
    {
        /// <summary>
        /// True when the answer cannot change while the session lasts — a login that is not sysadmin, or a
        /// platform that has no DAC to offer. Those are worth remembering for the session; a port that could
        /// not be resolved is not, because starting SQL Browser or turning on remote admin connections fixes it
        /// without restarting anything.
        /// </summary>
        public bool Permanent { get; }

        public DacUnavailableException(string message, Exception inner = null, bool permanent = false) : base(message, inner)
        {
            Permanent = permanent;
        }
    }
}
