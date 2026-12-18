using SQLExtended.Cache;
using SQLExtended.Cache.Models;
using Xunit;

namespace SQLExtended.Tests.Search;

/// <summary>
/// Pins the two rules that let SQL Search script a result it has already found.
///
/// <para>The result carries the database separately, so the name handed to SchemaQueryService must stay
/// two-part: a database name can contain dots (an attached .MDF file), and ParseObjectName splits on dots.
/// The cached object, once found, must stay usable whatever the database's refresh state says — a click
/// that is pushed to a live query while a refresh is in flight can hang or fail, which on screen is the
/// same blank preview as no script at all.</para>
/// </summary>
public class SqlSearchSchemaTests
{
    [Fact]
    public void ScriptName_IsTwoPartAndNeverCarriesTheDatabase()
    {
        var result = new SearchResult { SchemaName = "dbo", ObjectName = "LvInfo" };

        Assert.Equal("dbo.LvInfo", result.SchemaQualifiedObjectName);
    }

    [Fact]
    public void ScriptName_UsesTheParentObjectOnAColumnMatch()
    {
        var result = new SearchResult
        {
            SchemaName = "dbo",
            ObjectName = "LvInfo",
            ObjectType = "Column",
            MatchLocation = "ColumnName",
            MatchDetail = "ItemNo"
        };

        Assert.Equal("dbo.LvInfo", result.SchemaQualifiedObjectName);
    }

    [Fact]
    public void CachedObject_CanBeScriptedRegardlessOfDatabaseState()
    {
        // Each state is asserted inside the method because CacheState is internal, and a public test
        // method cannot take it as a theory parameter.
        Assert.True(SchemaScriptCachePolicy.CanScript(CacheState.NotLoaded, objectFound: true));
        Assert.True(SchemaScriptCachePolicy.CanScript(CacheState.Loading, objectFound: true));
        Assert.True(SchemaScriptCachePolicy.CanScript(CacheState.Ready, objectFound: true));
        Assert.True(SchemaScriptCachePolicy.CanScript(CacheState.Stale, objectFound: true));
        Assert.True(SchemaScriptCachePolicy.CanScript(CacheState.Error, objectFound: true));
    }

    [Fact]
    public void MissingObject_CannotBeScriptedFromCache()
    {
        Assert.False(SchemaScriptCachePolicy.CanScript(CacheState.Ready, objectFound: false));
    }
}
