using Microsoft.SqlServer.TransactSql.ScriptDom;

namespace SQLExtended.EditorDiagnostics.LintRules;

/// <summary>Detects <c>SELECT *</c> — id "select-star".</summary>
public sealed class SelectStarRule : LintRuleVisitor
{
    public override string Id => "select-star";

    public override void Visit(SelectStarExpression node) =>
        Report(node, "Avoid SELECT *: list the columns explicitly.");
}
