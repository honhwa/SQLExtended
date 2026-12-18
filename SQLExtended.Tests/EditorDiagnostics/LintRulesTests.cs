using System;
using System.Collections.Generic;
using System.Linq;
using SQLExtended.EditorDiagnostics;
using Xunit;

namespace SQLExtended.Tests.EditorDiagnostics;

public class LintRulesTests
{
    private static IReadOnlyList<SqlDiagnostic> Analyze(string sql, params string[] disabled) =>
        ScriptDiagnosticAnalyzer.Analyze(sql, disabled).LintDiagnostics;

    private static void AssertRuleFires(string ruleId, string sql)
    {
        var diagnostics = Analyze(sql);
        Assert.Contains(diagnostics, d => d.RuleId == ruleId);
        var hit = diagnostics.First(d => d.RuleId == ruleId);
        Assert.True(hit.Line >= 1, $"{ruleId}: line {hit.Line}");
        Assert.True(hit.Column >= 1, $"{ruleId}: column {hit.Column}");
        Assert.True(hit.Length >= 1, $"{ruleId}: length {hit.Length}");
        Assert.False(string.IsNullOrWhiteSpace(hit.Message), $"{ruleId}: message");
    }

    [Fact]
    public void Catalog_ContainsTheTwentyExpectedRuleIds()
    {
        string[] expected =
        {
            "select-star", "missing-schema", "nolock", "insert-no-columns", "join-no-on",
            "deprecated-types", "varchar-no-length", "null-comparison", "order-by-ordinal",
            "top-without-order-by", "distinct-with-group-by", "sp-prefix", "nocount-missing",
            "non-sargable", "like-leading-wildcard", "exec-string", "goto", "cursor",
            "float-for-money", "waitfor-delay",
        };

        Assert.Equal(expected, LintRuleCatalog.Rules.Select(r => r.Id).ToArray());
        Assert.All(LintRuleCatalog.Rules, r =>
        {
            Assert.False(string.IsNullOrWhiteSpace(r.Title));
            Assert.False(string.IsNullOrWhiteSpace(r.Description));
            Assert.Equal(r.Id, r.Create().Id);
        });
    }

    [Fact]
    public void SelectStar_FiresOnSelectStar()
    {
        AssertRuleFires("select-star", "SELECT * FROM dbo.T");
    }

    [Fact]
    public void MissingSchema_FiresOnUnqualifiedTable_AndIgnoresTempTablesAndVariables()
    {
        AssertRuleFires("missing-schema", "SELECT a FROM T");
        Assert.DoesNotContain(Analyze("SELECT a FROM #T"), d => d.RuleId == "missing-schema");
        Assert.DoesNotContain(Analyze("SELECT a FROM @T"), d => d.RuleId == "missing-schema");
    }

    [Fact]
    public void NoLock_FiresOnNoLockAndReadUncommitted()
    {
        AssertRuleFires("nolock", "SELECT a FROM dbo.T WITH (NOLOCK)");
        AssertRuleFires("nolock", "SELECT a FROM dbo.T WITH (READUNCOMMITTED)");
    }

    [Fact]
    public void InsertWithoutColumns_FiresOnlyWhenAColumnListIsMissing()
    {
        AssertRuleFires("insert-no-columns", "INSERT INTO dbo.T VALUES (1)");
        Assert.DoesNotContain(Analyze("INSERT INTO dbo.T (a) VALUES (1)"), d => d.RuleId == "insert-no-columns");
    }

    [Fact]
    public void JoinWithoutOn_FiresOnQualifiedJoinWithNoSearchCondition()
    {
        // A JOIN without ON is itself a parse error, so the live analyzer suppresses lint for it; the rule is
        // checked directly against a valid JOIN whose search condition has been removed.
        const string sql = "SELECT a FROM dbo.T t INNER JOIN dbo.U u ON t.Id = u.Id";
        var parser = new Microsoft.SqlServer.TransactSql.ScriptDom.TSql170Parser(initialQuotedIdentifiers: true);
        Microsoft.SqlServer.TransactSql.ScriptDom.TSqlFragment fragment;
        using (var reader = new System.IO.StringReader(sql))
        {
            fragment = parser.Parse(reader, out _);
        }

        var collector = new JoinCollector();
        fragment.Accept(collector);
        Assert.NotNull(collector.Join);
        collector.Join.SearchCondition = null;

        var diagnostics = new SQLExtended.EditorDiagnostics.LintRules.JoinWithoutOnRule().Inspect(fragment).ToList();

        var hit = Assert.Single(diagnostics, d => d.RuleId == "join-no-on");
        Assert.True(hit.Line >= 1 && hit.Column >= 1 && hit.Length >= 1);
    }

    private sealed class JoinCollector : Microsoft.SqlServer.TransactSql.ScriptDom.TSqlFragmentVisitor
    {
        public Microsoft.SqlServer.TransactSql.ScriptDom.QualifiedJoin Join { get; private set; }

        public override void Visit(Microsoft.SqlServer.TransactSql.ScriptDom.QualifiedJoin node) => Join = node;
    }

    [Fact]
    public void DeprecatedTypes_FiresOnTextNtextAndImage()
    {
        AssertRuleFires("deprecated-types", "CREATE TABLE dbo.T (a TEXT)");
        AssertRuleFires("deprecated-types", "CREATE TABLE dbo.T (a NTEXT)");
        AssertRuleFires("deprecated-types", "CREATE TABLE dbo.T (a IMAGE)");
    }

    [Fact]
    public void VarcharWithoutLength_FiresOnOmittedLength()
    {
        AssertRuleFires("varchar-no-length", "CREATE TABLE dbo.T (a VARCHAR)");
        Assert.DoesNotContain(Analyze("CREATE TABLE dbo.T (a VARCHAR(20))"), d => d.RuleId == "varchar-no-length");
    }

    [Fact]
    public void NullComparison_FiresOnEqualsNull()
    {
        AssertRuleFires("null-comparison", "SELECT a FROM dbo.T WHERE a = NULL");
        AssertRuleFires("null-comparison", "SELECT a FROM dbo.T WHERE a <> NULL");
        Assert.DoesNotContain(Analyze("SELECT a FROM dbo.T WHERE a IS NULL"), d => d.RuleId == "null-comparison");
    }

    [Fact]
    public void OrderByOrdinal_FiresOnNumericOrderBy()
    {
        AssertRuleFires("order-by-ordinal", "SELECT a, b FROM dbo.T ORDER BY 1");
        Assert.DoesNotContain(Analyze("SELECT a, b FROM dbo.T ORDER BY a"), d => d.RuleId == "order-by-ordinal");
    }

    [Fact]
    public void TopWithoutOrderBy_FiresWhenOrderByIsMissing()
    {
        AssertRuleFires("top-without-order-by", "SELECT TOP 10 a FROM dbo.T");
        Assert.DoesNotContain(Analyze("SELECT TOP 10 a FROM dbo.T ORDER BY a"), d => d.RuleId == "top-without-order-by");
    }

    [Fact]
    public void DistinctWithGroupBy_FiresOnRedundantDistinct()
    {
        AssertRuleFires("distinct-with-group-by", "SELECT DISTINCT a, COUNT(*) FROM dbo.T GROUP BY a");
        Assert.DoesNotContain(Analyze("SELECT a, COUNT(*) FROM dbo.T GROUP BY a"), d => d.RuleId == "distinct-with-group-by");
    }

    [Fact]
    public void SpPrefix_FiresOnProcedureNamedSpSomething()
    {
        AssertRuleFires("sp-prefix", "CREATE PROCEDURE dbo.sp_Test AS SELECT 1");
        Assert.DoesNotContain(Analyze("CREATE PROCEDURE dbo.GetTest AS SELECT 1"), d => d.RuleId == "sp-prefix");
    }

    [Fact]
    public void NocountMissing_FiresWhenFirstStatementIsNotSetNocountOn()
    {
        AssertRuleFires("nocount-missing", "CREATE PROCEDURE dbo.P AS SELECT 1");
        Assert.DoesNotContain(Analyze("CREATE PROCEDURE dbo.P AS SET NOCOUNT ON; SELECT 1"), d => d.RuleId == "nocount-missing");
    }

    [Fact]
    public void NonSargable_FiresOnFunctionWrappingAColumn()
    {
        AssertRuleFires("non-sargable", "SELECT a FROM dbo.T WHERE UPPER(a) = 'X'");
        Assert.DoesNotContain(Analyze("SELECT a FROM dbo.T WHERE a = 'X'"), d => d.RuleId == "non-sargable");
    }

    [Fact]
    public void LikeLeadingWildcard_FiresOnlyOnLeadingPercent()
    {
        AssertRuleFires("like-leading-wildcard", "SELECT a FROM dbo.T WHERE a LIKE '%x'");
        Assert.DoesNotContain(Analyze("SELECT a FROM dbo.T WHERE a LIKE 'x%'"), d => d.RuleId == "like-leading-wildcard");
    }

    [Fact]
    public void ExecString_FiresOnDynamicSqlExec()
    {
        AssertRuleFires("exec-string", "EXEC('SELECT 1')");
        Assert.DoesNotContain(Analyze("EXEC dbo.P"), d => d.RuleId == "exec-string");
    }

    [Fact]
    public void Goto_FiresOnGotoStatement()
    {
        AssertRuleFires("goto", "SELECT 1; GOTO done; done: SELECT 2");
    }

    [Fact]
    public void Cursor_FiresOnDeclareCursor()
    {
        AssertRuleFires("cursor", "DECLARE c CURSOR FOR SELECT a FROM dbo.T");
    }

    [Fact]
    public void FloatForMoney_FiresOnMoneyNamedFloatOrReal()
    {
        AssertRuleFires("float-for-money", "CREATE TABLE dbo.T (TotalPrice FLOAT)");
        AssertRuleFires("float-for-money", "DECLARE @valorAmount REAL");
        Assert.DoesNotContain(Analyze("CREATE TABLE dbo.T (TotalPrice DECIMAL(18,2))"), d => d.RuleId == "float-for-money");
    }

    [Fact]
    public void WaitForDelay_FiresOnWaitForDelay()
    {
        AssertRuleFires("waitfor-delay", "WAITFOR DELAY '00:00:01'");
        Assert.DoesNotContain(Analyze("WAITFOR TIME '01:00:00'"), d => d.RuleId == "waitfor-delay");
    }

    [Fact]
    public void CleanScript_ProducesNoDiagnostics()
    {
        const string sql = "SELECT t.a, t.b FROM dbo.T AS t INNER JOIN dbo.U AS u ON u.Id = t.Id WHERE t.a IS NULL ORDER BY t.a";

        Assert.Empty(Analyze(sql));
    }

    [Fact]
    public void DisabledRules_AreSkipped_CaseInsensitively()
    {
        const string sql = "SELECT * FROM T WHERE a = NULL";

        var all = Analyze(sql);
        Assert.Contains(all, d => d.RuleId == "select-star");
        Assert.Contains(all, d => d.RuleId == "missing-schema");
        Assert.Contains(all, d => d.RuleId == "null-comparison");

        var filtered = Analyze(sql, "SELECT-STAR", "Null-Comparison");
        Assert.DoesNotContain(filtered, d => d.RuleId == "select-star");
        Assert.DoesNotContain(filtered, d => d.RuleId == "null-comparison");
        Assert.Contains(filtered, d => d.RuleId == "missing-schema");
    }

    [Fact]
    public void Diagnostics_AreOrderedByLineAndColumn()
    {
        const string sql = "SELECT * FROM T WHERE b = NULL AND c = NULL";
        var diagnostics = Analyze(sql);

        Assert.True(diagnostics.Count >= 3);
        for (int i = 1; i < diagnostics.Count; i++)
        {
            var prev = diagnostics[i - 1];
            var cur = diagnostics[i];
            Assert.True(prev.Line < cur.Line || (prev.Line == cur.Line && prev.Column <= cur.Column),
                $"Diagnostic {i} out of order: {prev.Line}:{prev.Column} then {cur.Line}:{cur.Column}");
        }
    }
}
