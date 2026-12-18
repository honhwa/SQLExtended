using System.Collections.Generic;
using Microsoft.SqlServer.TransactSql.ScriptDom;

namespace SQLExtended.EditorDiagnostics;

/// <summary>
/// Base for a lint rule: a ScriptDom visitor that reports each finding at the first token of the offending
/// node. Rules are stateful (they collect into <see cref="Diagnostics"/>) and single-use — <c>LintRuleCatalog</c>
/// creates a fresh instance per analysis, so two taggers never share one.
/// </summary>
public abstract class LintRuleVisitor : TSqlFragmentVisitor, ISqlLintRule
{
    private readonly List<SqlDiagnostic> _diagnostics = new();

    public abstract string Id { get; }

    protected IReadOnlyList<SqlDiagnostic> Diagnostics => _diagnostics;

    public IEnumerable<SqlDiagnostic> Inspect(TSqlFragment fragment)
    {
        _diagnostics.Clear();
        if (fragment != null)
            fragment.Accept(this);
        return _diagnostics.ToArray();
    }

    /// <summary>
    /// Reports <paramref name="message"/> at the first token of <paramref name="node"/>. Nodes whose token
    /// stream is missing (synthetic fragments) are skipped rather than reported at line 0.
    /// </summary>
    protected void Report(TSqlFragment node, string message)
    {
        var tokens = node?.ScriptTokenStream;
        int index = node?.FirstTokenIndex ?? -1;
        if (tokens == null || index < 0 || index >= tokens.Count)
            return;

        var token = tokens[index];
        _diagnostics.Add(new SqlDiagnostic(Id, message, token.Line, token.Column, token.Text != null && token.Text.Length > 0 ? token.Text.Length : 1));
    }
}
