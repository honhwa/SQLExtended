using SQLExtended.Cache;
using SQLExtended.Cache.Models;
using Xunit;

namespace SQLExtended.Tests.Cache;

/// <summary>
/// A DDL-tick refresh reads sys.objects only. Replacing a cached proc/function/view with that
/// definition-less row used to blank its script, which sent the search preview to a live query
/// and left the pane empty. The refreshed metadata must be applied without losing script data.
/// </summary>
public class IncrementalRefreshMergeTests
{
    [Fact]
    public void RefreshWithoutDefinition_KeepsCachedScript()
    {
        var existing = new CachedObject
        {
            SchemaName = "dbo", ObjectName = "wsp_ClearCarton", ObjectType = "P",
            Definition = "CREATE PROCEDURE dbo.wsp_ClearCarton AS ...", RowCount = 1
        };
        var refreshed = new CachedObject
        {
            SchemaName = "dbo", ObjectName = "wsp_ClearCarton", ObjectType = "P",
            Definition = null, RowCount = 42
        };

        var merged = IncrementalRefreshMerge.Apply(existing, refreshed);

        Assert.Equal("CREATE PROCEDURE dbo.wsp_ClearCarton AS ...", merged.Definition);
        Assert.Equal(42, merged.RowCount);
    }

    [Fact]
    public void RefreshWithFreshDefinition_UsesIt()
    {
        var existing = new CachedObject
        {
            SchemaName = "dbo", ObjectName = "p", ObjectType = "P", Definition = "old body"
        };
        var refreshed = new CachedObject
        {
            SchemaName = "dbo", ObjectName = "p", ObjectType = "P", Definition = "new body"
        };

        var merged = IncrementalRefreshMerge.Apply(existing, refreshed);

        Assert.Equal("new body", merged.Definition);
    }

    [Fact]
    public void RefreshWithoutDefinition_KeepsEncryptedFlag()
    {
        var existing = new CachedObject
        {
            SchemaName = "dbo", ObjectName = "p", ObjectType = "P",
            Definition = "decrypted body", IsEncrypted = true
        };
        var refreshed = new CachedObject
        {
            SchemaName = "dbo", ObjectName = "p", ObjectType = "P", Definition = null
        };

        var merged = IncrementalRefreshMerge.Apply(existing, refreshed);

        Assert.True(merged.IsEncrypted);
        Assert.Equal("decrypted body", merged.Definition);
    }

    [Fact]
    public void RefreshWithDefinition_ClearsStaleEncryptedFlag()
    {
        var existing = new CachedObject
        {
            SchemaName = "dbo", ObjectName = "p", ObjectType = "P",
            Definition = "old encrypted body", IsEncrypted = true
        };
        var refreshed = new CachedObject
        {
            SchemaName = "dbo", ObjectName = "p", ObjectType = "P", Definition = "new plain body"
        };

        var merged = IncrementalRefreshMerge.Apply(existing, refreshed);

        Assert.False(merged.IsEncrypted);
    }

    [Fact]
    public void NewObject_IsUsedVerbatim()
    {
        var refreshed = new CachedObject
        {
            SchemaName = "dbo", ObjectName = "new_p", ObjectType = "P", Definition = "body"
        };

        Assert.Same(refreshed, IncrementalRefreshMerge.Apply(null, refreshed));
    }
}
