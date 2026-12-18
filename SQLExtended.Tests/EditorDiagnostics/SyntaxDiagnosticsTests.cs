using System.Linq;
using SQLExtended.EditorDiagnostics;
using Xunit;

namespace SQLExtended.Tests.EditorDiagnostics;

public class SyntaxDiagnosticsTests
{
    [Fact]
    public void SyntaxErrors_ReportsParseErrorWithLocationAndMessage()
    {
        var errors = ScriptDiagnosticAnalyzer.SyntaxErrors("SELECT * FROM");

        var error = Assert.Single(errors);
        Assert.Equal(ScriptDiagnosticAnalyzer.SyntaxErrorRuleId, error.RuleId);
        Assert.True(error.Line >= 1);
        Assert.True(error.Column >= 1);
        Assert.False(string.IsNullOrWhiteSpace(error.Message));
    }

    [Fact]
    public void SyntaxErrors_ValidSql_ReturnsEmpty()
    {
        Assert.Empty(ScriptDiagnosticAnalyzer.SyntaxErrors("SELECT a FROM dbo.T"));
    }

    [Fact]
    public void SyntaxErrors_EmptyOrWhitespace_ReturnsEmpty()
    {
        Assert.Empty(ScriptDiagnosticAnalyzer.SyntaxErrors(""));
        Assert.Empty(ScriptDiagnosticAnalyzer.SyntaxErrors("   \r\n\t"));
        Assert.Empty(ScriptDiagnosticAnalyzer.SyntaxErrors(null));
    }

    [Fact]
    public void Analyze_WhenSyntaxErrorsExist_SuppressesLint()
    {
        var analysis = ScriptDiagnosticAnalyzer.Analyze("SELECT * FROM");

        Assert.True(analysis.HasSyntaxErrors);
        Assert.NotEmpty(analysis.SyntaxErrors);
        Assert.Empty(analysis.LintDiagnostics);
    }

    [Fact]
    public void Analyze_WhenNoSyntaxErrors_ReportsLint()
    {
        var analysis = ScriptDiagnosticAnalyzer.Analyze("SELECT * FROM dbo.T");

        Assert.False(analysis.HasSyntaxErrors);
        Assert.Empty(analysis.SyntaxErrors);
        Assert.Contains(analysis.LintDiagnostics, d => d.RuleId == "select-star");
    }

    [Fact]
    public void Analyze_EmptySql_ReturnsEmptyAnalysis()
    {
        var analysis = ScriptDiagnosticAnalyzer.Analyze("");

        Assert.False(analysis.HasSyntaxErrors);
        Assert.Empty(analysis.SyntaxErrors);
        Assert.Empty(analysis.LintDiagnostics);
    }

    // --- Span mapping ---

    [Fact]
    public void SpanMapper_MapsLineColumnToOffsetAndLength()
    {
        const string text = "SELECT a\nFROM dbo.T";
        var diagnostic = new SqlDiagnostic("x", "msg", line: 2, column: 6, length: 5); // "dbo.T"

        bool ok = DiagnosticSpanMapper.TryMap(text, diagnostic, out int start, out int length);

        Assert.True(ok);
        Assert.Equal("dbo.T", text.Substring(start, length));
    }

    [Fact]
    public void SpanMapper_ClampsColumnPastLineEndToLastCharacter()
    {
        const string text = "SELECT a\nFROM dbo.T\nWHERE b = 1";
        var diagnostic = new SqlDiagnostic("x", "msg", line: 2, column: 99, length: 10);

        bool ok = DiagnosticSpanMapper.TryMap(text, diagnostic, out int start, out int length);

        Assert.True(ok);
        Assert.Equal('T', text[start]);
        Assert.Equal(1, length); // clamped to the line's last character
        Assert.True(start + length <= text.Length);
    }

    [Fact]
    public void SpanMapper_SyntaxErrorWithoutLength_CoversUpToThirtyCharactersOnTheLine()
    {
        const string text = "SELECT a FROM (SELECT 1, 2, 3) AS x";
        var diagnostic = new SqlDiagnostic("syntax-error", "msg", line: 1, column: 1, length: 0);

        bool ok = DiagnosticSpanMapper.TryMap(text, diagnostic, out int start, out int length);

        Assert.True(ok);
        Assert.Equal(0, start);
        Assert.Equal(30, length);
    }

    [Fact]
    public void SpanMapper_SyntaxErrorAtEofOnTrailingNewline_StaysInsideTheText()
    {
        const string text = "SELECT 1\n";

        bool ok = DiagnosticSpanMapper.TryMap(text, new SqlDiagnostic("syntax-error", "msg", 2, 1, 0), out int start, out int length);

        Assert.True(ok);
        Assert.InRange(start, 0, text.Length - 1);
        Assert.True(length >= 1);
        Assert.True(start + length <= text.Length);
    }

    [Fact]
    public void SpanMapper_HandlesCrLfLineEndings()
    {
        const string text = "SELECT 1\r\nSELECT * FROM dbo.T";
        var diagnostic = new SqlDiagnostic("select-star", "msg", line: 2, column: 8, length: 1); // '*'

        bool ok = DiagnosticSpanMapper.TryMap(text, diagnostic, out int start, out int length);

        Assert.True(ok);
        Assert.Equal('*', text[start]);
        Assert.Equal(1, length);
    }

    [Fact]
    public void SpanMapper_EmptyTextOrNullDiagnostic_ReturnsFalse()
    {
        Assert.False(DiagnosticSpanMapper.TryMap("", new SqlDiagnostic("x", "m", 1, 1, 1), out _, out _));
        Assert.False(DiagnosticSpanMapper.TryMap("SELECT 1", null, out _, out _));
    }

    [Fact]
    public void SpanMapper_LineBeyondDocument_ClampsToLastLineInsideText()
    {
        const string text = "SELECT 1\nSELECT 2";
        var diagnostic = new SqlDiagnostic("x", "msg", line: 99, column: 99, length: 4);

        bool ok = DiagnosticSpanMapper.TryMap(text, diagnostic, out int start, out int length);

        Assert.True(ok);
        Assert.InRange(start, 0, text.Length - 1);
        Assert.True(length >= 1);
        Assert.True(start + length <= text.Length);
    }

    [Fact]
    public void AnalyzedDiagnostics_AllMapToValidSpans()
    {
        const string sql = "SELECT * FROM T WHERE a = NULL;\nSELECT a FROM dbo.T WHERE UPPER(a) = 'X'";
        var diagnostics = ScriptDiagnosticAnalyzer.Analyze(sql).LintDiagnostics;

        Assert.NotEmpty(diagnostics);
        Assert.All(diagnostics, d =>
        {
            Assert.True(DiagnosticSpanMapper.TryMap(sql, d, out int start, out int length), $"{d.RuleId} did not map");
            Assert.InRange(start, 0, sql.Length - 1);
            Assert.True(length >= 1);
            Assert.True(start + length <= sql.Length);
        });
    }
}
