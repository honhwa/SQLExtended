using Microsoft.SqlServer.TransactSql.ScriptDom;

namespace SQLExtended.EditorDiagnostics.LintRules;

/// <summary>Detects the deprecated TEXT / NTEXT / IMAGE types — id "deprecated-types".</summary>
public sealed class DeprecatedTypesRule : LintRuleVisitor
{
    public override string Id => "deprecated-types";

    public override void Visit(SqlDataTypeReference node)
    {
        if (node.SqlDataTypeOption != SqlDataTypeOption.Text &&
            node.SqlDataTypeOption != SqlDataTypeOption.NText &&
            node.SqlDataTypeOption != SqlDataTypeOption.Image)
            return;

        Report(node, "Deprecated type: use VARCHAR(MAX)/NVARCHAR(MAX)/VARBINARY(MAX).");
    }
}
