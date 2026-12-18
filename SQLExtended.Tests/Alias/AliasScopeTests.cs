using Microsoft.SqlServer.TransactSql.ScriptDom;
using SQLExtended.Alias;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Xunit;

namespace SQLExtended.Tests.Alias;

public class AliasScopeTests
{
    // Locates the single-character alias declared just before " WHERE" / " ON" / ")".
    private static int CaretOnDeclaration(string sql, string marker)
    {
        int i = sql.IndexOf(marker, StringComparison.Ordinal);
        Assert.True(i >= 0, $"marker '{marker}' not found");
        return i + 1; // marker begins with a space, so +1 lands on the alias character
    }

    [Fact]
    public void Analyze_CaretOnDeclaration_ReturnsAllReferences()
    {
        string sql = "SELECT c.Id, c.Name FROM dbo.Customers c WHERE c.Id > 0";
        int caret = CaretOnDeclaration(sql, " c WHERE");

        var binding = AliasScopeAnalyzer.Analyze(sql, caret);

        Assert.NotNull(binding);
        Assert.Equal("c", binding.Name);
        Assert.Equal(3, binding.References.Count);
        Assert.All(binding.References, r => Assert.Equal("c", sql.Substring(r.Start, r.Length)));
    }

    [Fact]
    public void Analyze_CaretOnReference_ResolvesToDeclaration()
    {
        string sql = "SELECT c.Id, c.Name FROM dbo.Customers c WHERE c.Id > 0";
        int caret = sql.IndexOf("c.Name", StringComparison.Ordinal);

        var binding = AliasScopeAnalyzer.Analyze(sql, caret);

        Assert.NotNull(binding);
        Assert.Equal("c", binding.Name);
        Assert.Equal(3, binding.References.Count);
    }

    [Fact]
    public void Analyze_CaseInsensitive_BindsAllReferenceSpellings()
    {
        string sql = "SELECT C.Id, c.Name FROM dbo.Customers c WHERE C.Id > 0";
        int caret = CaretOnDeclaration(sql, " c WHERE");

        var binding = AliasScopeAnalyzer.Analyze(sql, caret);

        Assert.NotNull(binding);
        Assert.Equal(3, binding.References.Count);
    }

    [Fact]
    public void Analyze_InnerScopeShadowing_ExcludesOuterReferences()
    {
        string sql = "SELECT c.Id FROM dbo.Customers c WHERE EXISTS (SELECT c.Id FROM dbo.Orders c WHERE c.Id > 0)";
        int caret = CaretOnDeclaration(sql, " c WHERE EXISTS");

        var binding = AliasScopeAnalyzer.Analyze(sql, caret);

        Assert.NotNull(binding);
        Assert.Single(binding.References); // only the outer SELECT's c.Id; the subquery has its own c
    }

    [Fact]
    public void Analyze_CorrelatedSubquery_FollowsOuterAlias()
    {
        string sql = "SELECT c.Id FROM dbo.Customers c WHERE EXISTS (SELECT 1 FROM dbo.Orders o WHERE o.CustomerId = c.Id)";
        int caret = CaretOnDeclaration(sql, " c WHERE EXISTS");

        var binding = AliasScopeAnalyzer.Analyze(sql, caret);

        Assert.NotNull(binding);
        Assert.Equal(2, binding.References.Count); // outer SELECT + correlated predicate inside subquery
    }

    [Fact]
    public void Analyze_UnionMembers_AreIsolated()
    {
        string sql = "SELECT c.Id FROM dbo.Customers c UNION ALL SELECT c.Id FROM dbo.Orders c";
        int caret = CaretOnDeclaration(sql, " c UNION");

        var binding = AliasScopeAnalyzer.Analyze(sql, caret);

        Assert.NotNull(binding);
        Assert.Single(binding.References); // the second member's c is a different binding
    }

    [Fact]
    public void Analyze_CteBody_BindsCteAlias()
    {
        string sql = "WITH x AS (SELECT c.Id FROM dbo.Customers c) SELECT c.Id FROM x c";
        int caret = CaretOnDeclaration(sql, " c) SELECT");

        var binding = AliasScopeAnalyzer.Analyze(sql, caret);

        Assert.NotNull(binding);
        Assert.Single(binding.References);
    }

    [Fact]
    public void Analyze_NoAliasAtCaret_ReturnsNull()
    {
        string sql = "SELECT c.Id FROM dbo.Customers c";
        Assert.Null(AliasScopeAnalyzer.Analyze(sql, 0));
        Assert.Null(AliasScopeAnalyzer.Analyze(null, 0));
        Assert.Null(AliasScopeAnalyzer.Analyze(sql, 9999));
    }

    [Fact]
    public void Rename_Valid_EditsOnlyDeclarationAndReferences()
    {
        string sql = "SELECT c.Id, c.Name FROM dbo.Customers c WHERE c.Id > 0";
        var binding = AliasScopeAnalyzer.Analyze(sql, CaretOnDeclaration(sql, " c WHERE"));

        var result = AliasRename.Plan(sql, binding, AliasScopeAnalyzer.AnalyzeAll(sql), "cu");

        Assert.True(result.Ok, $"unexpected rejection: {result.Reason}");
        Assert.Equal(4, result.Edits.Count); // declaration + 3 references
        string renamed = Apply(sql, result.Edits);
        Assert.Equal("SELECT cu.Id, cu.Name FROM dbo.Customers cu WHERE cu.Id > 0", renamed);
        AssertReparses(renamed);
    }

    [Fact]
    public void Rename_CaseOnlyChange_PreservesReferenceCase()
    {
        string sql = "SELECT c.Id FROM dbo.Customers c WHERE c.Id > 0";
        var binding = AliasScopeAnalyzer.Analyze(sql, CaretOnDeclaration(sql, " c WHERE"));

        var result = AliasRename.Plan(sql, binding, AliasScopeAnalyzer.AnalyzeAll(sql), "C");

        Assert.True(result.Ok);
        string renamed = Apply(sql, result.Edits);
        Assert.Equal("SELECT C.Id FROM dbo.Customers C WHERE C.Id > 0", renamed);
    }

    [Fact]
    public void Rename_TakenName_Rejects()
    {
        string sql = "SELECT c.Id, o.Id FROM dbo.Customers c JOIN dbo.Orders o ON o.CustomerId = c.Id";
        var binding = AliasScopeAnalyzer.Analyze(sql, CaretOnDeclaration(sql, " c JOIN"));

        var result = AliasRename.Plan(sql, binding, AliasScopeAnalyzer.AnalyzeAll(sql), "o");

        Assert.False(result.Ok);
        Assert.Equal(AliasRenameReject.Taken, result.Reason);
    }

    [Fact]
    public void Rename_MalformedName_Rejects()
    {
        string sql = "SELECT c.Id FROM dbo.Customers c";
        var binding = AliasScopeAnalyzer.Analyze(sql, CaretOnDeclaration(sql, " c"));

        Assert.Equal(AliasRenameReject.Malformed,
            AliasRename.Plan(sql, binding, AliasScopeAnalyzer.AnalyzeAll(sql), "").Reason);
        Assert.Equal(AliasRenameReject.Malformed,
            AliasRename.Plan(sql, binding, AliasScopeAnalyzer.AnalyzeAll(sql), "1bad").Reason);
        Assert.Equal(AliasRenameReject.Malformed,
            AliasRename.Plan(sql, binding, AliasScopeAnalyzer.AnalyzeAll(sql), "SELECT").Reason);
    }

    [Fact]
    public void Rename_NameUsedInInnerScope_RejectsAsCapture()
    {
        // "o" is declared only inside a nested scope, so it is not "Taken" in the outer scope —
        // but renaming the outer alias to it creates a shadowing trap for readers.
        string sql = "SELECT c.Id FROM dbo.Customers c WHERE EXISTS (SELECT 1 FROM dbo.Orders o WHERE o.CustomerId = c.Id)";
        var binding = AliasScopeAnalyzer.Analyze(sql, CaretOnDeclaration(sql, " c WHERE EXISTS"));

        var result = AliasRename.Plan(sql, binding, AliasScopeAnalyzer.AnalyzeAll(sql), "o");

        Assert.False(result.Ok);
        Assert.Equal(AliasRenameReject.WouldCapture, result.Reason);
    }

    [Fact]
    public void Rename_NullBinding_RejectsNotAnAlias()
    {
        var result = AliasRename.Plan("SELECT 1", null, Array.Empty<AliasBinding>(), "x");
        Assert.False(result.Ok);
        Assert.Equal(AliasRenameReject.NotAnAlias, result.Reason);
    }

    private static string Apply(string sql, IReadOnlyList<AliasTextEdit> edits)
    {
        foreach (var edit in edits.OrderByDescending(e => e.Start))
            sql = sql.Substring(0, edit.Start) + edit.NewText + sql.Substring(edit.Start + edit.Length);
        return sql;
    }

    private static void AssertReparses(string sql)
    {
        IList<ParseError> errors;
        new TSql170Parser(true).Parse(new StringReader(sql), out errors);
        Assert.Empty(errors);
    }
}
