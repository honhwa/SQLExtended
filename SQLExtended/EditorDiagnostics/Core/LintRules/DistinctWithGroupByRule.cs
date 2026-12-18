using Microsoft.SqlServer.TransactSql.ScriptDom;

namespace SQLExtended.EditorDiagnostics.LintRules;

/// <summary>Detects DISTINCT that is redundant alongside GROUP BY — id "distinct-with-group-by".</summary>
public sealed class DistinctWithGroupByRule : LintRuleVisitor
{
    public override string Id => "distinct-with-group-by";

    public override void Visit(QuerySpecification node)
    {
        if (node.UniqueRowFilter != UniqueRowFilter.Distinct || node.GroupByClause == null)
            return;

        Report(node, "DISTINCT is redundant with GROUP BY.");
    }
}
