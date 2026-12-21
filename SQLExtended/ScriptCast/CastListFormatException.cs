using System;
using System.Linq;

namespace SQLExtended.ScriptCast
{

    /// <summary>A file that isn't a Cast List at all (bad JSON, or no <c>servers</c> array). Per-entry problems are <see cref="CastList.Issues"/> instead.</summary>
    internal sealed class CastListFormatException(string message) : Exception(message);
}
