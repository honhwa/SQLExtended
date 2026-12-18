using Microsoft.SqlServer.TransactSql.ScriptDom;

namespace SQLExtended.EditorDiagnostics.LintRules;

/// <summary>Detects use of GOTO — id "goto".</summary>
public sealed class GotoRule : LintRuleVisitor
{
    public override string Id => "goto";

    public override void Visit(GoToStatement node) =>
        Report(node, "GOTO makes control flow hard to follow; prefer structured control flow.");
}
