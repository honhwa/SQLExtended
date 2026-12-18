using Microsoft.SqlServer.TransactSql.ScriptDom;

namespace SQLExtended.EditorDiagnostics.LintRules;

/// <summary>Detects VARCHAR / NVARCHAR / CHAR / NCHAR with no length — id "varchar-no-length".</summary>
public sealed class VarcharNoLengthRule : LintRuleVisitor
{
    public override string Id => "varchar-no-length";

    public override void Visit(SqlDataTypeReference node)
    {
        if (node.SqlDataTypeOption != SqlDataTypeOption.VarChar &&
            node.SqlDataTypeOption != SqlDataTypeOption.NVarChar &&
            node.SqlDataTypeOption != SqlDataTypeOption.Char &&
            node.SqlDataTypeOption != SqlDataTypeOption.NChar)
            return;

        if (node.Parameters != null && node.Parameters.Count > 0)
            return;

        Report(node, "Specify a length for VARCHAR/CHAR (the default differs by context).");
    }
}
