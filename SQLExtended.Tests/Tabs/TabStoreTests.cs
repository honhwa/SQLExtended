using SQLExtended.Tabs;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Xunit;

namespace SQLExtended.Tests.Tabs;

public class TabStoreTests : IDisposable
{
    private readonly string _dir;

    public TabStoreTests()
    {
        _dir = Path.Combine(Path.GetTempPath(), "sqlx-tabtests-" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(_dir);
    }

    public void Dispose()
    {
        try { Directory.Delete(_dir, recursive: true); } catch { }
    }

    private static TabRecord Rec(string title, bool isOpen = true, long session = 1, string sql = null, string server = null, string database = null) => new()
    {
        Key = "T:" + title,
        Name = title,
        Server = server,
        Database = database,
        TextPreview = sql ?? "SELECT * FROM " + title,
        IsOpen = isOpen,
        SessionId = session,
        CreatedUtc = DateTime.UtcNow,
        LastEditedUtc = DateTime.UtcNow
    };

    [Fact]
    public void RoundTrip_PreservesAllFields()
    {
        var store = new TabStore(_dir);
        var record = Rec("Query1", server: "PROD", database: "Sales");
        store.Upsert(record);

        var reloaded = new TabStore(_dir);
        var found = reloaded.All.Single();

        Assert.Equal("Query1", found.Name);
        Assert.Equal("PROD", found.Server);
        Assert.Equal("Sales", found.Database);
        Assert.Equal(record.Key, found.Key);
    }

    [Fact]
    public void Upsert_SameKey_Replaces()
    {
        var store = new TabStore(_dir);
        store.Upsert(Rec("Query1", sql: "SELECT 1"));
        store.Upsert(Rec("Query1", sql: "SELECT 2"));

        Assert.Single(store.All);
        Assert.Equal("SELECT 2", store.All[0].TextPreview);
    }

    [Fact]
    public void MarkEnded_SessionWithoutLock_MarksOpenRecordsEnded()
    {
        var store = new TabStore(_dir);
        long deadSession = store.CreateSession();
        store.Upsert(Rec("Query1", isOpen: true, session: deadSession));
        store.EndSession(deadSession); // releases the lock, as a crashed SSMS would

        // A fresh store at startup sees the dead session's open records with no lock.
        var startup = new TabStore(_dir);
        var ended = startup.MarkEndedForSessionsWithoutLock();

        Assert.Single(ended);
        Assert.Equal("Query1", ended[0].Name);
        Assert.False(startup.All.Single().IsOpen);
    }

    [Fact]
    public void MarkEnded_LiveSession_LeftAlone()
    {
        var store = new TabStore(_dir);
        long live = store.CreateSession();
        store.Upsert(Rec("Query1", isOpen: true, session: live));

        var ended = store.MarkEndedForSessionsWithoutLock();

        Assert.Empty(ended);
        Assert.True(store.All.Single().IsOpen);
    }

    [Fact]
    public void ReapOldClosed_RemovesOnlyExpired()
    {
        var store = new TabStore(_dir);
        var old = Rec("Old", isOpen: false, session: 1);
        old.ClosedUtc = DateTime.UtcNow.AddDays(-30);
        store.Upsert(old);
        var recent = Rec("Recent", isOpen: false, session: 1);
        recent.ClosedUtc = DateTime.UtcNow.AddDays(-2);
        store.Upsert(recent);
        var open = Rec("Open", isOpen: true, session: 1);
        store.Upsert(open);

        int removed = store.ReapOldClosed(TimeSpan.FromDays(7));

        Assert.Equal(1, removed);
        Assert.DoesNotContain(store.All, r => r.Name == "Old");
        Assert.Contains(store.All, r => r.Name == "Recent");
        Assert.Contains(store.All, r => r.Name == "Open");
    }

    [Fact]
    public void Upsert_TextOverCap_TruncatesPreview()
    {
        var store = new TabStore(_dir);
        var record = Rec("Big", sql: new string('x', 5000));

        store.Upsert(record, maxTextChars: 100);

        Assert.True(store.All.Single().TextPreview.Length <= 100);
    }
}
