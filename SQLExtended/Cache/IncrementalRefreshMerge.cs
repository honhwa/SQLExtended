using SQLExtended.Cache.Models;

namespace SQLExtended.Cache;

/// <summary>
/// Applies a DDL-tick refresh to a cached object without throwing away the script text.
///
/// <para><c>LoadModifiedSince</c> reads <c>sys.objects</c> metadata; it does not read
/// <c>sys.sql_modules</c>. Replacing the cached object wholesale therefore left every proc,
/// function and view the tick touched with a NULL <see cref="CachedObject.Definition"/>.
/// <c>SchemaQueryService.TryBuildFromCache</c> then had to fall back to a live query, which is
/// the path that hangs or fails and leaves a search result's preview blank. Fresh metadata is
/// applied here; script data is kept when the refresh carries none.</para>
/// </summary>
internal static class IncrementalRefreshMerge
{
    public static CachedObject Apply(CachedObject existing, CachedObject refreshed)
    {
        if (existing == null) return refreshed;

        // LoadModifiedSince does not read sys.sql_modules. Keep the cached text (and the
        // encrypted flag it was derived with) rather than blanking the object.
        bool hasFreshDefinition = !string.IsNullOrEmpty(refreshed.Definition);
        if (!hasFreshDefinition)
        {
            refreshed.Definition = existing.Definition;
            refreshed.IsEncrypted = existing.IsEncrypted;
        }
        else
        {
            refreshed.IsEncrypted = false;
        }

        return refreshed;
    }
}
