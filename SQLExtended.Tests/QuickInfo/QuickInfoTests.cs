using System;
using System.Collections.Generic;
using System.Linq;
using SQLExtended.Cache.Models;
using SQLExtended.IntelliSense;
using SQLExtended.QuickInfo;
using Xunit;

namespace SQLExtended.Tests.QuickInfo;

public class QuickInfoTests
{
    private const string Db = "TestDb";
    private const string Conn = "Server=.;Database=TestDb;";

    // ---- Fixture ----------------------------------------------------------------------------------------------

    private sealed class FakeMetadata : IQuickInfoMetadata
    {
        public List<CachedObject> Objects { get; } = new();
        public Dictionary<string, List<CachedColumn>> Columns { get; } = new(StringComparer.OrdinalIgnoreCase);
        public Dictionary<string, List<CachedIndex>> Indexes { get; } = new(StringComparer.OrdinalIgnoreCase);
        public Dictionary<string, List<CachedParameter>> Parameters { get; } = new(StringComparer.OrdinalIgnoreCase);

        public CachedObject FindObject(string schema, string name)
        {
            if (!string.IsNullOrEmpty(schema))
                return Objects.FirstOrDefault(o => Eq(o.SchemaName, schema) && Eq(o.ObjectName, name));
            return Objects.FirstOrDefault(o => Eq(o.ObjectName, name) && Eq(o.SchemaName, "dbo"))
                ?? Objects.FirstOrDefault(o => Eq(o.ObjectName, name));
        }

        public IReadOnlyList<CachedColumn> GetColumns(string schema, string tableName) =>
            Columns.TryGetValue(schema + "." + tableName, out var cols) ? cols : Array.Empty<CachedColumn>();

        public IReadOnlyList<CachedIndex> GetIndexes(string schema, string tableName) =>
            Indexes.TryGetValue(schema + "." + tableName, out var idx) ? idx : Array.Empty<CachedIndex>();

        public IReadOnlyList<CachedParameter> GetParameters(string schema, string objectName) =>
            Parameters.TryGetValue(schema + "." + objectName, out var prms) ? prms : Array.Empty<CachedParameter>();

        private static bool Eq(string a, string b) => string.Equals(a, b, StringComparison.OrdinalIgnoreCase);
    }

    private static FakeMetadata Metadata()
    {
        var md = new FakeMetadata();

        md.Objects.Add(new CachedObject { SchemaName = "dbo", ObjectName = "Orders", ObjectType = "U", RowCount = 1500 });
        md.Columns["dbo.Orders"] = new List<CachedColumn>
        {
            new() { SchemaName = "dbo", TableName = "Orders", ColumnName = "OrderId", Ordinal = 1, DataType = "int", IsNullable = false, IsIdentity = true },
            new() { SchemaName = "dbo", TableName = "Orders", ColumnName = "CustomerId", Ordinal = 2, DataType = "int", IsNullable = false },
            new() { SchemaName = "dbo", TableName = "Orders", ColumnName = "Total", Ordinal = 3, DataType = "decimal(18,2)", IsNullable = true },
        };
        md.Indexes["dbo.Orders"] = new List<CachedIndex>
        {
            new() { SchemaName = "dbo", TableName = "Orders", IndexName = "PK_Orders", IsPrimaryKey = true, IsUnique = true, KeyColumns = "OrderId" },
        };

        md.Objects.Add(new CachedObject { SchemaName = "dbo", ObjectName = "Customers", ObjectType = "U", RowCount = 10 });
        md.Columns["dbo.Customers"] = new List<CachedColumn>
        {
            new() { SchemaName = "dbo", TableName = "Customers", ColumnName = "CustomerId", Ordinal = 1, DataType = "int", IsNullable = false },
            new() { SchemaName = "dbo", TableName = "Customers", ColumnName = "Name", Ordinal = 2, DataType = "nvarchar(100)", IsNullable = true },
        };

        md.Objects.Add(new CachedObject { SchemaName = "dbo", ObjectName = "usp_GetOrders", ObjectType = "P" });
        md.Parameters["dbo.usp_GetOrders"] = new List<CachedParameter>
        {
            new() { SchemaName = "dbo", ObjectName = "usp_GetOrders", ParameterName = "@CustomerId", Ordinal = 1, DataType = "int" },
            new() { SchemaName = "dbo", ObjectName = "usp_GetOrders", ParameterName = "@Name", Ordinal = 2, DataType = "nvarchar", MaxLength = 200, IsOutput = true, HasDefault = true },
        };

        md.Objects.Add(new CachedObject { SchemaName = "sales", ObjectName = "Orders", ObjectType = "V", RowCount = 0 });
        md.Columns["sales.Orders"] = new List<CachedColumn>
        {
            new() { SchemaName = "sales", TableName = "Orders", ColumnName = "OrderId", Ordinal = 1, DataType = "int", IsNullable = false },
        };

        return md;
    }

    private static QuickInfoModel HoverAt(string sql, int position, FakeMetadata metadata = null)
    {
        Assert.True(QuickInfoIdentifierFinder.TryFind(sql, position, out var found), "no identifier at position");
        var scope = QuickInfoScope.Analyze(sql, position);
        return QuickInfoResolver.Resolve(found.Identifier, found.QualifierParts, scope, metadata ?? Metadata(), Db, Conn);
    }

    private static QuickInfoModel Hover(string sql, string anchor, int offsetInAnchor = 0)
    {
        int pos = sql.IndexOf(anchor, StringComparison.Ordinal);
        Assert.True(pos >= 0, $"anchor not found: {anchor}");
        return HoverAt(sql, pos + offsetInAnchor);
    }

    // ---- Alias / columns --------------------------------------------------------------------------------------

    [Fact]
    public void Alias_Hover_ShowsTargetTableRowCountAndColumns()
    {
        const string sql = "SELECT o.OrderId FROM dbo.Orders o";
        var m = Hover(sql, "o.");

        Assert.NotNull(m);
        Assert.Equal(QuickInfoKind.Alias, m.Kind);
        Assert.Equal("o → dbo.Orders", m.Title);
        Assert.Contains("Table", m.Subtitle);
        Assert.Contains("1,500 rows", m.Subtitle);
        Assert.Contains(Db, m.Subtitle);
        Assert.Equal(new[] { "OrderId", "CustomerId", "Total" }, m.Columns.Select(c => c.Name).ToArray());
        Assert.True(m.Columns[0].IsPrimaryKey);
        Assert.True(m.Columns[0].IsIdentity);
        Assert.False(m.Columns[2].IsPrimaryKey);
        Assert.NotNull(m.Object);
        Assert.Equal("Orders", m.Object.Name);
    }

    [Fact]
    public void QualifiedColumn_ResolvesTypeNullabilityPkAndIdentity()
    {
        const string sql = "SELECT o.OrderId FROM dbo.Orders o";
        var m = Hover(sql, "OrderId");

        Assert.NotNull(m);
        Assert.Equal(QuickInfoKind.Column, m.Kind);
        Assert.Equal("o.OrderId", m.Title);
        Assert.Equal("int · NOT NULL · PK · IDENTITY", m.Subtitle);
        Assert.Null(m.Object);
    }

    [Fact]
    public void UnqualifiedColumn_InScope_ResolvesAgainstTheOnlyTable()
    {
        const string sql = "SELECT Total FROM dbo.Orders o";
        var m = Hover(sql, "Total");

        Assert.NotNull(m);
        Assert.Equal(QuickInfoKind.Column, m.Kind);
        Assert.Equal("o.Total", m.Title);
        Assert.Equal("decimal(18,2) · NULL", m.Subtitle);
    }

    [Fact]
    public void ColumnInTwoTables_ListsEveryMatchInsteadOfPickingOne()
    {
        const string sql = "SELECT CustomerId FROM dbo.Orders o JOIN dbo.Customers c ON c.CustomerId = o.CustomerId";
        var m = Hover(sql, "CustomerId");

        Assert.NotNull(m);
        Assert.Equal(QuickInfoKind.Column, m.Kind);
        Assert.Equal("CustomerId", m.Title);
        Assert.Equal("2 columns match", m.Subtitle);
        Assert.Equal(2, m.Columns.Count);
        Assert.Contains(m.Columns, c => c.Name == "o.CustomerId");
        Assert.Contains(m.Columns, c => c.Name == "c.CustomerId");
    }

    [Fact]
    public void ColumnOfAnotherStatement_DoesNotResolve()
    {
        const string sql = "SELECT o.Total FROM dbo.Orders o;\nSELECT Total FROM dbo.Customers c";
        int pos = sql.LastIndexOf("Total", StringComparison.Ordinal);
        var m = HoverAt(sql, pos);

        Assert.Null(m);
    }

    [Fact]
    public void UnknownIdentifier_ReturnsNull()
    {
        Assert.Null(Hover("SELECT UnknownCol FROM dbo.Orders o", "UnknownCol"));
    }

    // ---- Objects: tables and procedures -----------------------------------------------------------------------

    [Fact]
    public void TableByQualifiedName_ShowsColumnsAndClickTarget()
    {
        const string sql = "SELECT * FROM dbo.Orders";
        var m = Hover(sql, "Orders");

        Assert.NotNull(m);
        Assert.Equal(QuickInfoKind.Object, m.Kind);
        Assert.Equal("dbo.Orders", m.Title);
        Assert.Contains("Table", m.Subtitle);
        Assert.Contains("1,500 rows", m.Subtitle);
        Assert.Equal(3, m.Columns.Count);
        Assert.NotNull(m.Object);
        Assert.Equal("dbo", m.Object.Schema);
        Assert.Equal("Orders", m.Object.Name);
        Assert.Equal(Conn, m.Object.ConnectionString);
    }

    [Fact]
    public void TableByBareName_ResolvesWithDboPreference()
    {
        var m = Hover("SELECT * FROM Orders", "Orders");
        Assert.NotNull(m);
        Assert.Equal("dbo.Orders", m.Title);
    }

    [Fact]
    public void Procedure_Hover_ShowsParameterSignature()
    {
        const string sql = "EXEC dbo.usp_GetOrders @CustomerId = 1";
        var m = Hover(sql, "usp_GetOrders");

        Assert.NotNull(m);
        Assert.Equal(QuickInfoKind.Object, m.Kind);
        Assert.Equal("dbo.usp_GetOrders", m.Title);
        Assert.Contains("Stored Procedure", m.Subtitle);
        Assert.Equal(2, m.Parameters.Count);
        Assert.Equal("@CustomerId", m.Parameters[0].Name);
        Assert.Equal("int", m.Parameters[0].DataType);
        Assert.False(m.Parameters[0].IsOutput);
        Assert.Equal("@Name", m.Parameters[1].Name);
        Assert.Equal("nvarchar(100)", m.Parameters[1].DataType);
        Assert.True(m.Parameters[1].IsOutput);
        Assert.True(m.Parameters[1].HasDefault);
        Assert.NotNull(m.Object);
    }

    [Fact]
    public void SchemaQualifiedName_PicksTheRequestedSchemaNotDbo()
    {
        var m = Hover("SELECT * FROM sales.Orders", "Orders");
        Assert.NotNull(m);
        Assert.Equal("sales.Orders", m.Title);
        Assert.Contains("View", m.Subtitle);
        Assert.Single(m.Columns);
        Assert.Equal("sales", m.Object.Schema);
    }

    // ---- Local tables and CTEs --------------------------------------------------------------------------------

    [Fact]
    public void TempTable_Hover_ShowsColumns()
    {
        const string sql = "CREATE TABLE #T (Id int NOT NULL, Name nvarchar(20) NULL);\nSELECT * FROM #T";
        var m = Hover(sql, "#T");

        Assert.NotNull(m);
        Assert.Equal(QuickInfoKind.LocalTable, m.Kind);
        Assert.Equal("#T", m.Title);
        Assert.Equal("temp table", m.Subtitle);
        Assert.Equal(new[] { "Id", "Name" }, m.Columns.Select(c => c.Name).ToArray());
        Assert.False(m.Columns[0].IsNullable);
        Assert.Equal("nvarchar(20)", m.Columns[1].DataType);
        Assert.Null(m.Object);
    }

    [Fact]
    public void TableVariable_Hover_ShowsColumns()
    {
        const string sql = "DECLARE @items TABLE (Id int NOT NULL, Qty int NULL);\nSELECT * FROM @items";
        var m = Hover(sql, "@items");

        Assert.NotNull(m);
        Assert.Equal(QuickInfoKind.LocalTable, m.Kind);
        Assert.Equal("@items", m.Title);
        Assert.Equal("table variable", m.Subtitle);
        Assert.Equal(new[] { "Id", "Qty" }, m.Columns.Select(c => c.Name).ToArray());
    }

    [Fact]
    public void TempTableAlias_Hover_ShowsAliasToTempAndColumns()
    {
        const string sql = "CREATE TABLE #T (Id int NOT NULL, Name nvarchar(20) NULL);\nSELECT t.Id FROM #T t";
        var m = Hover(sql, "t.");

        Assert.NotNull(m);
        Assert.Equal(QuickInfoKind.LocalTable, m.Kind);
        Assert.Equal("t → #T", m.Title);
        Assert.Equal(2, m.Columns.Count);
    }

    [Fact]
    public void Cte_Hover_ShowsInferredColumns()
    {
        const string sql = "WITH recent AS (SELECT o.OrderId, o.Total FROM dbo.Orders o)\nSELECT * FROM recent";
        var m = Hover(sql, "recent");

        Assert.NotNull(m);
        Assert.Equal(QuickInfoKind.Cte, m.Kind);
        Assert.Equal("recent", m.Title);
        Assert.Equal("CTE", m.Subtitle);
        Assert.Equal(new[] { "OrderId", "Total" }, m.Columns.Select(c => c.Name).ToArray());
        Assert.Null(m.Object);
    }

    [Fact]
    public void Cte_WithExplicitColumnList_UsesThatList()
    {
        const string sql = "WITH cte (Id, Label) AS (SELECT 1, 'x')\nSELECT * FROM cte";
        var m = Hover(sql, "cte");

        Assert.NotNull(m);
        Assert.Equal(QuickInfoKind.Cte, m.Kind);
        Assert.Equal(new[] { "Id", "Label" }, m.Columns.Select(c => c.Name).ToArray());
    }

    [Fact]
    public void CteAlias_AndQualifiedColumn_ResolveThroughTheCte()
    {
        const string sql = "WITH recent AS (SELECT o.OrderId, o.Total FROM dbo.Orders o)\nSELECT r.OrderId FROM recent r";

        var alias = Hover(sql, "r.", 0);
        Assert.NotNull(alias);
        Assert.Equal("r → recent", alias.Title);
        Assert.Equal(2, alias.Columns.Count);

        int colPos = sql.IndexOf("OrderId", StringComparison.OrdinalIgnoreCase);
        // last occurrence is in r.OrderId
        colPos = sql.LastIndexOf("OrderId", StringComparison.OrdinalIgnoreCase);
        var column = HoverAt(sql, colPos);
        Assert.NotNull(column);
        Assert.Equal(QuickInfoKind.Column, column.Kind);
        Assert.Equal("r.OrderId", column.Title);
        Assert.Equal("NULL", column.Subtitle); // derived column: no type, no PK
    }

    [Fact]
    public void Cte_DoesNotLeakIntoTheNextStatement()
    {
        const string sql = "WITH cte AS (SELECT 1 AS Id)\nSELECT * FROM cte;\nSELECT * FROM cte;";
        int pos = sql.LastIndexOf("cte", StringComparison.OrdinalIgnoreCase);

        var scope = QuickInfoScope.Analyze(sql, pos);
        Assert.DoesNotContain(scope.Locals, l => l.IsCte && string.Equals(l.Name, "cte", StringComparison.OrdinalIgnoreCase));

        Assert.Null(HoverAt(sql, pos));
    }

    [Fact]
    public void LocalTableScanner_StillHidesCtesFromCompletionByDefault()
    {
        const string sql = "WITH cte AS (SELECT 1 AS Id) SELECT * FROM cte";
        Assert.DoesNotContain(LocalTableScanner.Scan(sql), l => l.IsCte);
        Assert.Contains(LocalTableScanner.Scan(sql, includeCtes: true), l => l.IsCte && l.Name == "cte");
    }

    // ---- Scope tolerance --------------------------------------------------------------------------------------

    [Fact]
    public void WithNoLockHint_DoesNotSplitTheStatement()
    {
        const string sql = "SELECT o.Total FROM dbo.Orders o WITH (NOLOCK) WHERE o.OrderId = 1";
        var m = Hover(sql, "Total");

        Assert.NotNull(m);
        Assert.Equal("o.Total", m.Title);
    }

    [Fact]
    public void MultipleStatements_ScopeIsLimitedToTheCaretStatement()
    {
        const string sql = "SELECT o.Total FROM dbo.Orders o;\nSELECT c.Name FROM dbo.Customers c";
        int pos = sql.IndexOf("c.Name", StringComparison.Ordinal) + 2; // on Name
        var m = HoverAt(sql, pos);

        Assert.NotNull(m);
        Assert.Equal("c.Name", m.Title);
        Assert.Equal("nvarchar(100) · NULL", m.Subtitle);
    }

    // ---- Identifier finder ------------------------------------------------------------------------------------

    [Fact]
    public void IdentifierFinder_HandlesBracketedNamesWithSpacesAndQualifier()
    {
        const string sql = "SELECT [o].[Order Total] FROM [dbo].[Orders] [o]";
        int pos = sql.IndexOf("Order Total", StringComparison.Ordinal);
        Assert.True(QuickInfoIdentifierFinder.TryFind(sql, pos, out var found));

        Assert.Equal("Order Total", found.Identifier);
        Assert.Equal(new[] { "o" }, found.QualifierParts);
        Assert.Equal("[Order Total]", sql.Substring(found.SpanStart, found.SpanLength));
    }

    [Fact]
    public void IdentifierFinder_ReadsMultiPartQualifier()
    {
        const string sql = "SELECT db.dbo.Orders.OrderId FROM db.dbo.Orders";
        int pos = sql.IndexOf("OrderId", StringComparison.Ordinal);
        Assert.True(QuickInfoIdentifierFinder.TryFind(sql, pos, out var found));

        Assert.Equal("OrderId", found.Identifier);
        Assert.Equal(new[] { "db", "dbo", "Orders" }, found.QualifierParts);
    }

    [Fact]
    public void IdentifierFinder_NoIdentifierOnDotOrWhitespace()
    {
        Assert.False(QuickInfoIdentifierFinder.TryFind("SELECT a . b", 9, out _)); // on '.'
        Assert.False(QuickInfoIdentifierFinder.TryFind("SELECT   FROM", 8, out _)); // on whitespace between tokens
    }

    // ---- Cap --------------------------------------------------------------------------------------------------

    [Fact]
    public void TableColumns_AreCappedAtTwentyWithRemainderCount()
    {
        var md = Metadata();
        var many = new List<CachedColumn>();
        for (int i = 1; i <= 25; i++)
            many.Add(new CachedColumn { SchemaName = "dbo", TableName = "Wide", ColumnName = "C" + i, Ordinal = i, DataType = "int", IsNullable = true });
        md.Objects.Add(new CachedObject { SchemaName = "dbo", ObjectName = "Wide", ObjectType = "U" });
        md.Columns["dbo.Wide"] = many;

        const string sql = "SELECT * FROM dbo.Wide";
        int pos = sql.IndexOf("Wide", StringComparison.Ordinal);
        Assert.True(QuickInfoIdentifierFinder.TryFind(sql, pos, out var found));
        var m = QuickInfoResolver.Resolve(found.Identifier, found.QualifierParts, QuickInfoScope.Analyze(sql, pos), md, Db, Conn);

        Assert.NotNull(m);
        Assert.Equal(QuickInfoResolver.MaxColumnsShown, m.Columns.Count);
        Assert.Equal(25, m.TotalColumnCount);
    }
}
