using Microsoft.SqlServer.TransactSql.ScriptDom;

namespace SQLExtended.EditorDiagnostics.LintRules;

/// <summary>Detects LIKE with a leading <c>%</c> in the pattern — id "like-leading-wildcard".</summary>
public sealed class LikeLeadingWildcardRule : LintRuleVisitor
{
    public override string Id => "like-leading-wildcard";

    public override void Visit(LikePredicate node)
    {
        if (!(node.SecondExpression is StringLiteral pattern))
            return;

        string value = pattern.Value ?? string.Empty;
        if (!value.StartsWith("%"))
            return;

        Report(node, "LIKE with a leading '%' prevents an index seek.");
    }
}
