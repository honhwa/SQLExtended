using Microsoft.SqlServer.TransactSql.ScriptDom;

namespace SQLExtended.EditorDiagnostics.LintRules;

/// <summary>Detects INSERT statements with no explicit column list — id "insert-no-columns".</summary>
public sealed class InsertWithoutColumnsRule : LintRuleVisitor
{
    public override string Id => "insert-no-columns";

    public override void Visit(InsertStatement node)
    {
        InsertSpecification spec = node.InsertSpecification;
        if (spec?.InsertSource == null)
            return;
        if (spec.Columns != null && spec.Columns.Count > 0)
            return;

        Report(node, "List the target columns in INSERT so it does not depend on column order.");
    }
}
