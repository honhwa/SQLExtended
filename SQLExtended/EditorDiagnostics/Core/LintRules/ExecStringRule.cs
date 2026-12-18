using Microsoft.SqlServer.TransactSql.ScriptDom;

namespace SQLExtended.EditorDiagnostics.LintRules;

/// <summary>Detects dynamic SQL executed from a string or variable — id "exec-string".</summary>
public sealed class ExecStringRule : LintRuleVisitor
{
    public override string Id => "exec-string";

    public override void Visit(ExecuteStatement node)
    {
        if (!(node.ExecuteSpecification?.ExecutableEntity is ExecutableStringList))
            return;

        Report(node, "EXEC of dynamic SQL: injection risk; prefer parameterised sp_executesql.");
    }
}
