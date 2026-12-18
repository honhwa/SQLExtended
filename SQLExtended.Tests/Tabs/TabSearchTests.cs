using SQLExtended.Tabs;
using System;
using System.Collections.Generic;
using System.Linq;
using Xunit;

namespace SQLExtended.Tests.Tabs;

public class TabSearchTests
{
    private static TabRecord Rec(string name, string server = null, string database = null, string sql = "") => new()
    {
        Key = "T:" + name,
        Name = name,
        Server = server,
        Database = database,
        TextPreview = sql
    };

    [Fact]
    public void Match_EmptyQuery_ReturnsAllByLastEdited()
    {
        var a = Rec("A", sql: "x");
        var b = Rec("B", sql: "y");
        b.LastEditedUtc = a.LastEditedUtc.AddMinutes(1);

        var results = TabSearch.Match(new[] { a, b }, "");

        Assert.Equal(2, results.Count);
        Assert.Equal("B", results[0].Record.Name);
    }

    [Fact]
    public void Match_NameExact_RanksAbovePrefix()
    {
        var exact = Rec("Orders");
        var prefix = Rec("OrdersArchive");

        var results = TabSearch.Match(new[] { prefix, exact }, "Orders");

        Assert.Equal("Orders", results[0].Record.Name);
    }

    [Fact]
    public void Match_ServerAndDatabase_AreSearchable()
    {
        var byServer = Rec("Query1", server: "PROD-SQL");
        var byDb = Rec("Query2", database: "SalesDb");

        var serverResults = TabSearch.Match(new[] { byServer, byDb }, "PROD");
        var dbResults = TabSearch.Match(new[] { byServer, byDb }, "Sales");

        Assert.Contains(serverResults, r => r.Record.Name == "Query1");
        Assert.Contains(dbResults, r => r.Record.Name == "Query2");
    }

    [Fact]
    public void Match_SqlText_IsSearchable()
    {
        var hit = Rec("Q", sql: "SELECT * FROM dbo.Customers WHERE Active = 1");
        var miss = Rec("R", sql: "SELECT 1");

        var results = TabSearch.Match(new[] { hit, miss }, "Customers");

        Assert.Single(results);
        Assert.Equal("Q", results[0].Record.Name);
    }

    [Fact]
    public void Match_CaseInsensitive()
    {
        var rec = Rec("Orders", sql: "SELECT 1");
        Assert.Single(TabSearch.Match(new[] { rec }, "orders"));
        Assert.Single(TabSearch.Match(new[] { rec }, "ORDERS"));
    }

    [Fact]
    public void Match_PreviewHasSpan_ForTextHit()
    {
        var rec = Rec("Q", sql: "SELECT * FROM dbo.Customers WHERE Active = 1");

        var result = TabSearch.Match(new[] { rec }, "Customers").Single();

        Assert.NotNull(result.MatchSpans);
        var span = Assert.Single(result.MatchSpans);
        Assert.Equal("Customers", rec.TextPreview.Substring(span.Start, span.Length));
    }

    [Fact]
    public void Match_NoMatch_ReturnsEmpty()
    {
        Assert.Empty(TabSearch.Match(new[] { Rec("A", sql: "x") }, "zzzznotfound"));
    }
}
