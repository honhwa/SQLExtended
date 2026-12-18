using SQLExtended.ResultsGrid;
using System;
using System.Collections.Generic;
using Xunit;

namespace SQLExtended.Tests.ResultsGrid;

public class CsvBuilderTests
{
    private static readonly CsvOptions Default = new();

    [Fact]
    public void Build_TwoRows_TwoColumns_ProducesCommaSeparatedLines()
    {
        var rows = new List<IReadOnlyList<string>>
        {
            new[] { "1", "Alice" },
            new[] { "2", "Bob" }
        };

        string csv = CsvBuilder.Build(rows, Default);

        Assert.Equal("1,Alice" + Environment.NewLine + "2,Bob", csv);
    }

    [Fact]
    public void Build_ValueWithComma_QuotesIt()
    {
        var rows = new[] { new[] { "Smith, John" } };
        Assert.Equal("\"Smith, John\"", CsvBuilder.Build(rows, Default));
    }

    [Fact]
    public void Build_ValueWithQuote_DoublesTheQuote()
    {
        var rows = new[] { new[] { "He said \"hi\"" } };
        Assert.Equal("\"He said \"\"hi\"\"\"", CsvBuilder.Build(rows, Default));
    }

    [Fact]
    public void Build_ValueWithNewline_QuotesIt()
    {
        var rows = new[] { new[] { "line1\r\nline2" } };
        string csv = CsvBuilder.Build(rows, Default);
        Assert.StartsWith("\"", csv);
        Assert.EndsWith("\"", csv);
        Assert.Contains("\r\n", csv);
    }

    [Fact]
    public void Build_HeaderOption_PrependsHeaderRow()
    {
        var rows = new[] { new[] { "1", "Alice" } };
        var options = new CsvOptions { IncludeHeader = true };
        options.Header.Add("Id");
        options.Header.Add("Name");

        string csv = CsvBuilder.Build(rows, options);

        Assert.Equal("Id,Name" + Environment.NewLine + "1,Alice", csv);
    }

    [Fact]
    public void Build_NullCell_IsEmptyField()
    {
        var rows = new[] { new[] { "1", null, "3" } };
        Assert.Equal("1,,3", CsvBuilder.Build(rows, Default));
    }

    [Fact]
    public void Build_NullTokenOption_WritesConfiguredToken()
    {
        var rows = new[] { new[] { "1", null } };
        var options = new CsvOptions { NullToken = "NULL" };
        Assert.Equal("1,NULL", CsvBuilder.Build(rows, options));
    }

    [Fact]
    public void Build_FormulaValue_GuardedByDefault()
    {
        var rows = new[] { new[] { "=1+1" }, new[] { "@SUM(A1)" }, new[] { "+42" }, new[] { "normal" } };
        string csv = CsvBuilder.Build(rows, Default);
        var lines = csv.Split(new[] { Environment.NewLine }, StringSplitOptions.None);
        Assert.Equal("'=1+1", lines[0]);
        Assert.Equal("'@SUM(A1)", lines[1]);
        Assert.Equal("'+42", lines[2]);
        Assert.Equal("normal", lines[3]);
    }

    [Fact]
    public void Build_FormulaGuardDisabled_LeavesValueAsIs()
    {
        var rows = new[] { new[] { "=1+1" } };
        var options = new CsvOptions { GuardFormula = false };
        Assert.Equal("=1+1", CsvBuilder.Build(rows, options));
    }

    [Fact]
    public void Build_QuoteAllOption_QuotesEveryField()
    {
        var rows = new[] { new[] { "1", "Alice" } };
        var options = new CsvOptions { QuoteAll = true };
        Assert.Equal("\"1\",\"Alice\"", CsvBuilder.Build(rows, options));
    }

    [Fact]
    public void Build_CustomDelimiter_Used()
    {
        var rows = new[] { new[] { "1", "Alice" } };
        var options = new CsvOptions { Delimiter = '\t' };
        Assert.Equal("1\tAlice", CsvBuilder.Build(rows, options));
    }

    [Fact]
    public void Build_Utf8BomOption_PrependsBom()
    {
        var rows = new[] { new[] { "café" } };
        var options = new CsvOptions { Utf8Bom = true };
        string csv = CsvBuilder.Build(rows, options);
        Assert.Equal('\uFEFF', csv[0]);
    }

    [Fact]
    public void Build_RaggedRows_DoesNotThrow_UsesEachRowsOwnColumns()
    {
        var rows = new List<IReadOnlyList<string>>
        {
            new[] { "1", "2", "3" },
            new[] { "4" }
        };
        string csv = CsvBuilder.Build(rows, Default);
        var lines = csv.Split(new[] { Environment.NewLine }, StringSplitOptions.None);
        Assert.Equal("1,2,3", lines[0]);
        Assert.Equal("4", lines[1]);
    }

    [Fact]
    public void Build_EmptyRows_ReturnsEmpty()
    {
        Assert.Equal(string.Empty, CsvBuilder.Build(Array.Empty<IReadOnlyList<string>>(), Default));
    }
}
