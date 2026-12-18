using Microsoft.SqlServer.TransactSql.ScriptDom;
using SQLExtended.Formatting;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Xunit;

namespace SQLExtended.Tests.Formatting;

public class StyleLearnerTests
{



    // A start profile deliberately unlike the samples, so "no evidence" and
    // "inferred" are distinguishable.
    private static FormatterOptions Start() => new FormatterOptions
    {
        KeywordCase = CasingOption.Lower,
        BuiltInFunctionCase = CasingOption.Upper,
        IdentifierCase = CasingOption.Upper,
        IndentStyle = IndentStyleOption.Spaces,
        IndentSize = 4,
        CommaPosition = CommaPositionOption.TrailingComma,
        TrailingSemicolon = SemicolonOption.Never,
        BlankLineAfterGO = 0
    };

    private static IReadOnlyList<string> SignificantTokens(string sql)
    {
        var fragment = new TSql170Parser(true).Parse(new StringReader(sql), out var errors);
        Assert.Empty(errors);
        return fragment.ScriptTokenStream
            .Where(t => t.TokenType != TSqlTokenType.WhiteSpace &&
                        t.TokenType != TSqlTokenType.SingleLineComment &&
                        t.TokenType != TSqlTokenType.MultilineComment &&
                        t.TokenType != TSqlTokenType.EndOfFile)
            .Select(t => t.Text).ToList();
    }

    [Fact]
    public void Learn_UppercaseKeywords_SetsKeywordCaseUpper()
    {
        var result = StyleLearner.Learn("SELECT [Id], [Name] FROM dbo.Customers WHERE [Id] > 0;", Start());
        Assert.True(result.Parsed);
        Assert.Equal(CasingOption.Upper, result.Options.KeywordCase);
        Assert.Contains(result.Changes, c => c.Option == nameof(FormatterOptions.KeywordCase) &&
                                             c.To == "Upper" && c.ForCount >= 2);
    }

    [Fact]
    public void Learn_LowercaseKeywords_SetsKeywordCaseLower()
    {
        var result = StyleLearner.Learn("select [Id], [Name] from dbo.Customers where [Id] > 0;", Start());
        Assert.Equal(CasingOption.Lower, result.Options.KeywordCase);
    }

    [Fact]
    public void Learn_MixedKeywords_KeepsStartingValue()
    {
        var result = StyleLearner.Learn("SELECT [Id] from dbo.Customers WHERE [Id] > 0;", Start());
        Assert.Equal(CasingOption.Lower, result.Options.KeywordCase);
        Assert.DoesNotContain(result.Changes, c => c.Option == nameof(FormatterOptions.KeywordCase));
    }

    [Fact]
    public void Learn_TabsIndent_SetsTabsAndLeadingComma()
    {
        var result = StyleLearner.Learn("SELECT [Id]\n\t, [Name]\n\t, [Qty]\nFROM dbo.Customers;", Start());
        Assert.Equal(IndentStyleOption.Tabs, result.Options.IndentStyle);
        Assert.Equal(CommaPositionOption.LeadingComma, result.Options.CommaPosition);
    }

    [Fact]
    public void Learn_SpacesIndent_InfersIndentSize()
    {
        var result = StyleLearner.Learn("SELECT [Id]\n  , [Name]\n  , [Qty]\nFROM dbo.Customers;", Start());
        Assert.Equal(IndentStyleOption.Spaces, result.Options.IndentStyle);
        Assert.Equal(2, result.Options.IndentSize);
    }

    [Fact]
    public void Learn_LeadingCommaRows_SetsLeadingComma()
    {
        var result = StyleLearner.Learn("SELECT a\n    , b\n    , c\nFROM dbo.T;", Start());
        Assert.Equal(CommaPositionOption.LeadingComma, result.Options.CommaPosition);
    }

    [Fact]
    public void Learn_TrailingCommaRows_SetsTrailingComma()
    {
        var start = Start();
        start.CommaPosition = CommaPositionOption.LeadingComma;
        var result = StyleLearner.Learn("SELECT a,\n       b,\n       c\nFROM dbo.T;", start);
        Assert.Equal(CommaPositionOption.TrailingComma, result.Options.CommaPosition);
    }

    [Fact]
    public void Learn_TerminatingSemicolon_SetsAlways()
    {
        var result = StyleLearner.Learn("SELECT 1;", Start());
        Assert.Equal(SemicolonOption.Always, result.Options.TrailingSemicolon);
    }

    [Fact]
    public void Learn_BlankLineAfterGo_InfersCount()
    {
        var result = StyleLearner.Learn("SELECT 1;\nGO\n\nSELECT 2;\nGO", Start());
        Assert.Equal(1, result.Options.BlankLineAfterGO);
    }

    [Fact]
    public void Learn_LowercaseBuiltInFunction_SetsBuiltInFunctionCaseLower()
    {
        var result = StyleLearner.Learn("select row_number() over(order by [Id]) from dbo.Customers;", Start());
        Assert.Equal(CasingOption.Lower, result.Options.BuiltInFunctionCase);
    }

    [Fact]
    public void Learn_LowercaseBracketedIdentifiers_SetsIdentifierCaseLower()
    {
        var result = StyleLearner.Learn("SELECT [id], [name] FROM dbo.Customers;", Start());
        Assert.Equal(CasingOption.Lower, result.Options.IdentifierCase);
    }

    [Fact]
    public void Learn_UnparseableSql_ReturnsParsedFalseWithoutChanges()
    {
        var start = Start();
        var result = StyleLearner.Learn("SELECT FROM WHERE (", start);
        Assert.False(result.Parsed);
        Assert.Empty(result.Changes);
        Assert.Equal(start.KeywordCase, result.Options.KeywordCase);
    }

    [Fact]
    public void Learn_NoEvidence_KeepsEveryStartingValue()
    {
        var start = Start();
        var result = StyleLearner.Learn("SELECT 1", start);
        Assert.True(result.Parsed);
        Assert.Empty(result.Changes);
        Assert.Equal(start.KeywordCase, result.Options.KeywordCase);
        Assert.Equal(start.IndentStyle, result.Options.IndentStyle);
        Assert.Equal(start.IndentSize, result.Options.IndentSize);
        Assert.Equal(start.CommaPosition, result.Options.CommaPosition);
        Assert.Equal(start.TrailingSemicolon, result.Options.TrailingSemicolon);
    }

    [Fact]
    public void Learn_DoesNotMutateStartingProfile()
    {
        var start = Start();
        StyleLearner.Learn("SELECT [id], [name] FROM dbo.T;", start);
        Assert.Equal(CasingOption.Lower, start.KeywordCase);
        Assert.Equal(CasingOption.Upper, start.IdentifierCase);
    }

    [Fact]
    public void Learn_ReproducibleSample_HasNoUnreproducedLines()
    {
        var sample = "SELECT [id], [name] FROM dbo.T;";
        var result = StyleLearner.Learn(sample, Start());
        Assert.True(result.Parsed);
        Assert.Empty(result.UnreproducedLines);
        var formatted = new SqlFormatterService(result.Options).Format(sample);
        Assert.True(formatted.Success);
        Assert.Equal(SignificantTokens(sample), SignificantTokens(formatted.FormattedSql));
    }

    [Fact]
    public void Learn_TokenChangingOption_ReportsUnreproducedLines()
    {
        var start = Start();
        start.NormalizeJoinKeywords = true;
        var result = StyleLearner.Learn("SELECT a FROM dbo.A AS a LEFT OUTER JOIN dbo.B AS b ON a.Id = b.Id;", start);
        Assert.NotEmpty(result.UnreproducedLines);
        Assert.Contains(1, result.UnreproducedLines);
    }
}
