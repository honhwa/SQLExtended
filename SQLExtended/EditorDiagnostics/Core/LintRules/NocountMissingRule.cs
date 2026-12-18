using Microsoft.SqlServer.TransactSql.ScriptDom;

namespace SQLExtended.EditorDiagnostics.LintRules;

/// <summary>Detects a procedure whose first statement is not SET NOCOUNT ON — id "nocount-missing".</summary>
public sealed class NocountMissingRule : LintRuleVisitor
{
    public override string Id => "nocount-missing";

    public override void Visit(CreateProcedureStatement node)
    {
        var statements = node.StatementList?.Statements;
        if (statements == null || statements.Count == 0)
            return;

        if (statements[0] is PredicateSetStatement set &&
            set.IsOn && (set.Options & SetOptions.NoCount) == SetOptions.NoCount)
            return;

        Report(node, "Consider SET NOCOUNT ON at the start of the procedure.");
    }
}
