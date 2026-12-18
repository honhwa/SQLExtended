using Microsoft.SqlServer.TransactSql.ScriptDom;
using SQLExtended.Crud;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Xunit;

namespace SQLExtended.Tests.Crud;

public class CrudGeneratorTests
{
    private static CrudTable Table(params CrudColumn[] columns) => new()
    {
        Schema = "dbo",
        Name = "Orders",
        Columns = columns.ToList()
    };

    private static CrudColumn Col(string name, bool identity = false, bool computed = false, bool rowversion = false, bool nullable = false) =>
        new() { Name = name, Identity = identity, Computed = computed, RowVersion = rowversion, Nullable = nullable };

    [Fact]
    public void Generate_FourProcedures()
    {
        var table = Table(Col("Id", identity: true), Col("CustomerId"), Col("Total", nullable: true));
        table.PrimaryKey.Add("Id");

        var result = CrudGenerator.Generate(table, new CrudOptions());

        Assert.Equal(4, result.Procedures.Count);
        Assert.Equal(new[] { CrudKind.Select, CrudKind.Insert, CrudKind.Update, CrudKind.Delete },
            result.Procedures.Select(p => p.Kind));
    }

    [Fact]
    public void Select_WhereOnPrimaryKey()
    {
        var table = Table(Col("Id", identity: true), Col("CustomerId"));
        table.PrimaryKey.Add("Id");

        var select = CrudGenerator.Generate(table, new CrudOptions()).Procedures[0].Sql;

        Assert.Contains("WHERE", select, StringComparison.OrdinalIgnoreCase);
        Assert.Contains("[Id]", select);
        AssertReparses(select);
    }

    [Fact]
    public void CompositePrimaryKey_AllKeyColumnsInWhere()
    {
        var table = Table(Col("OrderId"), Col("ProductId"), Col("Qty"));
        table.PrimaryKey.Add("OrderId");
        table.PrimaryKey.Add("ProductId");

        var update = CrudGenerator.Generate(table, new CrudOptions()).Procedures[2].Sql;

        Assert.Contains("[OrderId]", update);
        Assert.Contains("[ProductId]", update);
        AssertReparses(update);
    }

    [Fact]
    public void NoPrimaryKey_UpdateAndDeleteUseOneEqualsZero()
    {
        var table = Table(Col("Id"), Col("Name"));

        var result = CrudGenerator.Generate(table, new CrudOptions());

        Assert.Contains("1 = 0", result.Procedures[2].Sql);
        Assert.Contains("1 = 0", result.Procedures[3].Sql);
        AssertReparses(result.Procedures[2].Sql);
        AssertReparses(result.Procedures[3].Sql);
    }

    [Fact]
    public void Insert_SkipsIdentityComputedAndRowversion()
    {
        var table = Table(
            Col("Id", identity: true),
            Col("Code", computed: true),
            Col("Version", rowversion: true),
            Col("Name"));

        var insert = CrudGenerator.Generate(table, new CrudOptions()).Procedures[1].Sql;

        Assert.Contains("[Name]", insert);
        Assert.DoesNotContain("[Id]", insert);
        Assert.DoesNotContain("[Code]", insert);
        Assert.DoesNotContain("[Version]", insert);
        AssertReparses(insert);
    }

    [Fact]
    public void Update_SkipsIdentityComputedRowversionAndPrimaryKey()
    {
        var table = Table(Col("Id", identity: true), Col("Computed", computed: true), Col("Version", rowversion: true), Col("Name"));
        table.PrimaryKey.Add("Id");

        var update = CrudGenerator.Generate(table, new CrudOptions()).Procedures[2].Sql;

        var setClause = update.Substring(update.IndexOf("SET", StringComparison.OrdinalIgnoreCase));
        Assert.Contains("[Name]", setClause);
        Assert.DoesNotContain("[Computed]", setClause);
        Assert.DoesNotContain("[Version]", setClause);
        AssertReparses(update);
    }

    [Fact]
    public void BracketedName_WithSpace_IsQuoted()
    {
        var table = new CrudTable { Schema = "dbo", Name = "Order Details", Columns = new List<CrudColumn> { Col("Id"), Col("Qty") } };
        table.PrimaryKey.Add("Id");

        var result = CrudGenerator.Generate(table, new CrudOptions());

        Assert.Contains("[Order Details]", result.CombinedScript);
        AssertReparses(result.CombinedScript);
    }

    [Fact]
    public void CreateOrAlterOption_UsedWhenSet()
    {
        var table = Table(Col("Id"));
        table.PrimaryKey.Add("Id");

        var normal = CrudGenerator.Generate(table, new CrudOptions()).Procedures[0].Sql;
        var alter = CrudGenerator.Generate(table, new CrudOptions { CreateOrAlter = true }).Procedures[0].Sql;

        Assert.Contains("CREATE PROCEDURE", normal, StringComparison.OrdinalIgnoreCase);
        Assert.Contains("CREATE OR ALTER PROCEDURE", alter, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public void CustomTemplate_OverridesDefault()
    {
        var table = Table(Col("Id"));
        table.PrimaryKey.Add("Id");
        var options = new CrudOptions();
        options.Templates[CrudKind.Select] = "-- custom {Table}\r\nSELECT 1 AS X;";

        var select = CrudGenerator.Generate(table, options).Procedures[0].Sql;

        Assert.Contains("-- custom", select);
        Assert.Contains("[Orders]", select);
    }

    [Fact]
    public void CombinedScript_AllProceduresReparse()
    {
        var table = Table(Col("Id", identity: true), Col("Name"), Col("Total", nullable: true));
        table.PrimaryKey.Add("Id");

        var script = CrudGenerator.Generate(table, new CrudOptions()).CombinedScript;

        AssertReparses(script);
    }

    private static void AssertReparses(string sql)
    {
        IList<ParseError> errors;
        new TSql170Parser(true).Parse(new StringReader(sql), out errors);
        Assert.True(errors.Count == 0, string.Join("; ", errors.Select(e => $"L{e.Line}:{e.Column} {e.Message}")));
    }
}
