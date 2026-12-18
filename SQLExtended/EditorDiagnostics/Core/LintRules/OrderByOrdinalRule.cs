using Microsoft.SqlServer.TransactSql.ScriptDom;

namespace SQLExtended.EditorDiagnostics.LintRules;

/// <summary>Detects ORDER BY by ordinal position (1, 2, …) — id "order-by-ordinal".</summary>
public sealed class OrderByOrdinalRule : LintRuleVisitor
{
    public override string Id => "order-by-ordinal";

    public override void Visit(OrderByClause node)
    {
        if (node.OrderByElements == null)
            return;

        foreach (ExpressionWithSortOrder element in node.OrderByElements)
        {
            if (!(element.Expression is IntegerLiteral))
                continue;

            Report(node, "ORDER BY by ordinal (1, 2, …) is fragile; use column names.");
            return;
        }
    }
}
