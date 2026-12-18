using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Microsoft.SqlServer.TransactSql.ScriptDom;

namespace SQLExtended.EditorDiagnostics;

/// <summary>The result of parsing a script once: syntax errors, and lint warnings when there are none.</summary>
public sealed class ScriptDiagnosticAnalysis
{
    public IReadOnlyList<SqlDiagnostic> SyntaxErrors { get; }
    public IReadOnlyList<SqlDiagnostic> LintDiagnostics { get; }

    public bool HasSyntaxErrors => SyntaxErrors.Count > 0;

    public ScriptDiagnosticAnalysis(IReadOnlyList<SqlDiagnostic> syntaxErrors, IReadOnlyList<SqlDiagnostic> lintDiagnostics)
    {
        SyntaxErrors = syntaxErrors ?? Array.Empty<SqlDiagnostic>();
        LintDiagnostics = lintDiagnostics ?? Array.Empty<SqlDiagnostic>();
    }
}

/// <summary>
/// The pure editor diagnostics engine: ScriptDom parse for syntax errors (with TSql170, the same grammar the
/// formatter and statement finder use) and the twenty lint rules when the script parses cleanly.
///
/// <para>Lint is deliberately silent on a document with syntax errors: the AST of a typo is noise, and the
/// syntax squiggles already mark the real problem. Both checks run off the UI thread in the taggers, so this
/// class has no VS dependencies and is linked into the tests.</para>
/// </summary>
public static class ScriptDiagnosticAnalyzer
{
    /// <summary>The RuleId carried by parse errors; keeps syntax and lint diagnostics distinguishable.</summary>
    public const string SyntaxErrorRuleId = "syntax-error";

    public static IReadOnlyList<SqlDiagnostic> SyntaxErrors(string sql)
    {
        if (string.IsNullOrWhiteSpace(sql))
            return Array.Empty<SqlDiagnostic>();

        Parse(sql, out IList<ParseError> errors, out _);
        if (errors == null || errors.Count == 0)
            return Array.Empty<SqlDiagnostic>();

        return errors
            .Select(e => new SqlDiagnostic(SyntaxErrorRuleId, e.Message, e.Line, e.Column, 0))
            .ToArray();
    }

    /// <summary>
    /// Parses <paramref name="sql"/> once. Syntax errors suppress lint entirely. <paramref name="disabledRuleIds"/>
    /// is matched case-insensitively against rule ids; null or empty enables every rule. A rule that throws on an
    /// unusual fragment is skipped so it cannot hide the other nineteen.
    /// </summary>
    public static ScriptDiagnosticAnalysis Analyze(string sql, IReadOnlyCollection<string> disabledRuleIds = null)
    {
        if (string.IsNullOrWhiteSpace(sql))
            return new ScriptDiagnosticAnalysis(Array.Empty<SqlDiagnostic>(), Array.Empty<SqlDiagnostic>());

        Parse(sql, out IList<ParseError> errors, out TSqlFragment fragment);
        if (errors != null && errors.Count > 0)
        {
            var syntax = errors
                .Select(e => new SqlDiagnostic(SyntaxErrorRuleId, e.Message, e.Line, e.Column, 0))
                .ToArray();
            return new ScriptDiagnosticAnalysis(syntax, Array.Empty<SqlDiagnostic>());
        }

        if (fragment == null)
            return new ScriptDiagnosticAnalysis(Array.Empty<SqlDiagnostic>(), Array.Empty<SqlDiagnostic>());

        var disabled = new HashSet<string>(disabledRuleIds ?? Array.Empty<string>(), StringComparer.OrdinalIgnoreCase);
        var results = new List<SqlDiagnostic>();
        foreach (ISqlLintRule rule in LintRuleCatalog.CreateRules())
        {
            if (disabled.Contains(rule.Id))
                continue;

            try
            {
                results.AddRange(rule.Inspect(fragment));
            }
            catch
            {
                // One rule choking on an unusual fragment must not drop every other rule's findings.
            }
        }

        results.Sort((a, b) =>
        {
            int line = a.Line.CompareTo(b.Line);
            if (line != 0) return line;
            int column = a.Column.CompareTo(b.Column);
            if (column != 0) return column;
            return string.CompareOrdinal(a.RuleId, b.RuleId);
        });

        return new ScriptDiagnosticAnalysis(Array.Empty<SqlDiagnostic>(), results);
    }

    private static void Parse(string sql, out IList<ParseError> errors, out TSqlFragment fragment)
    {
        var parser = new TSql170Parser(initialQuotedIdentifiers: true);
        using (var reader = new StringReader(sql))
        {
            fragment = parser.Parse(reader, out errors);
        }
    }
}
