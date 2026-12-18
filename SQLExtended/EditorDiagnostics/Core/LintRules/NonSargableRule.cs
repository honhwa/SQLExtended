using Microsoft.SqlServer.TransactSql.ScriptDom;

namespace SQLExtended.EditorDiagnostics.LintRules;

/// <summary>
/// Detects a function applied to a column on one side of a comparison — id "non-sargable".
/// E.g. <c>UPPER(col) = 'X'</c>, <c>YEAR(d) = 2020</c>, <c>CAST(col AS date) = @d</c>.
/// </summary>
public sealed class NonSargableRule : LintRuleVisitor
{
    public override string Id => "non-sargable";

    public override void Visit(BooleanComparisonExpression node)
    {
        if (!IsFunctionOverColumn(node.FirstExpression) && !IsFunctionOverColumn(node.SecondExpression))
            return;

        Report(node, "A function on a column in the predicate prevents an index seek (non-sargable).");
    }

    private static bool IsFunctionOverColumn(ScalarExpression expr)
    {
        switch (expr)
        {
            case FunctionCall fn:
                return ContainsColumnReference(fn);
            case CastCall cast:
                return ContainsColumnReference(cast.Parameter);
            case ConvertCall convert:
                return ContainsColumnReference(convert.Parameter);
            default:
                return false;
        }
    }

    private static bool ContainsColumnReference(TSqlFragment fragment)
    {
        if (fragment == null)
            return false;
        var finder = new ColumnRefFinder();
        fragment.Accept(finder);
        return finder.Found;
    }

    private sealed class ColumnRefFinder : TSqlFragmentVisitor
    {
        public bool Found { get; private set; }

        public override void Visit(ColumnReferenceExpression node) => Found = true;
    }
}
