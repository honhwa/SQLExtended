using Microsoft.SqlServer.TransactSql.ScriptDom;

namespace SQLExtended.EditorDiagnostics.LintRules;

/// <summary>
/// Detects a QualifiedJoin (INNER/LEFT/RIGHT/FULL JOIN) with no ON clause — id "join-no-on".
/// CROSS JOIN is an UnqualifiedJoin, so it is not flagged.
/// </summary>
public sealed class JoinWithoutOnRule : LintRuleVisitor
{
    public override string Id => "join-no-on";

    public override void Visit(QualifiedJoin node)
    {
        if (node.SearchCondition != null)
            return;

        Report(node, "JOIN without ON.");
    }
}
