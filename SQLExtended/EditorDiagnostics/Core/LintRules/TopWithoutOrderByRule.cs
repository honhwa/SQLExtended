using Microsoft.SqlServer.TransactSql.ScriptDom;

namespace SQLExtended.EditorDiagnostics.LintRules;

/// <summary>Detects TOP without ORDER BY in the same QuerySpecification — id "top-without-order-by".</summary>
public sealed class TopWithoutOrderByRule : LintRuleVisitor
{
    public override string Id => "top-without-order-by";

    public override void Visit(QuerySpecification node)
    {
        if (node.TopRowFilter == null || node.OrderByClause != null)
            return;

        Report(node, "TOP without ORDER BY: the result is non-deterministic.");
    }
}
