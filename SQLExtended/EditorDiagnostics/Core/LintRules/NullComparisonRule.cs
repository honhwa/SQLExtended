using Microsoft.SqlServer.TransactSql.ScriptDom;

namespace SQLExtended.EditorDiagnostics.LintRules;

/// <summary>Detects <c>= NULL</c> / <c>&lt;&gt; NULL</c> comparisons — id "null-comparison".</summary>
public sealed class NullComparisonRule : LintRuleVisitor
{
    public override string Id => "null-comparison";

    public override void Visit(BooleanComparisonExpression node)
    {
        if (node.ComparisonType != BooleanComparisonType.Equals &&
            node.ComparisonType != BooleanComparisonType.NotEqualToBrackets &&
            node.ComparisonType != BooleanComparisonType.NotEqualToExclamation)
            return;

        if (!(node.FirstExpression is NullLiteral) && !(node.SecondExpression is NullLiteral))
            return;

        Report(node, "Use IS NULL / IS NOT NULL instead of = NULL.");
    }
}
