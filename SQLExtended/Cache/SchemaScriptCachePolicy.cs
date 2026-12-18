using SQLExtended.Cache.Models;

namespace SQLExtended.Cache;

/// <summary>
/// Decides whether a schema script may be built from data the shared cache already holds.
///
/// <para>The database's refresh state is not part of the answer. Search results came from that same cache,
/// so a result that is on screen has an object behind it; refusing to script it while a refresh is in flight
/// sends the click to a live SQL query instead, which can hang or fail and leaves the preview blank with
/// nothing to explain why. Stale data is still a better answer than a blank one, and the next refresh simply
/// replaces it.</para>
/// </summary>
internal static class SchemaScriptCachePolicy
{
    public static bool CanScript(CacheState state, bool objectFound) => objectFound;
}
