using Microsoft.SqlServer.TransactSql.ScriptDom;

namespace SQLExtended.EditorDiagnostics.LintRules;

/// <summary>Detects WAITFOR DELAY — id "waitfor-delay".</summary>
public sealed class WaitForDelayRule : LintRuleVisitor
{
    public override string Id => "waitfor-delay";

    public override void Visit(WaitForStatement node)
    {
        if (node.WaitForOption != WaitForOption.Delay)
            return;

        Report(node, "WAITFOR DELAY holds the connection; avoid it in production.");
    }
}
