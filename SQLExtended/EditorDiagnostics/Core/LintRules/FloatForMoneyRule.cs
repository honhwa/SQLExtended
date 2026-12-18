using System;
using Microsoft.SqlServer.TransactSql.ScriptDom;

namespace SQLExtended.EditorDiagnostics.LintRules;

/// <summary>
/// Detects FLOAT/REAL columns or variables whose name looks monetary — id "float-for-money".
/// Name heuristic: contains valor / preco / price / amount / total (case-insensitive).
/// </summary>
public sealed class FloatForMoneyRule : LintRuleVisitor
{
    private static readonly string[] MoneyTokens = { "valor", "preco", "price", "amount", "total" };

    public override string Id => "float-for-money";

    public override void Visit(ColumnDefinition node) =>
        Flag(node.ColumnIdentifier?.Value, node.DataType, node);

    public override void Visit(DeclareVariableElement node) =>
        Flag(node.VariableName?.Value, node.DataType, node);

    private void Flag(string name, DataTypeReference dataType, TSqlFragment node)
    {
        if (string.IsNullOrEmpty(name) || !IsMoneyName(name) || !IsFloatOrReal(dataType))
            return;

        Report(node, "FLOAT/REAL for a monetary value loses precision; use DECIMAL.");
    }

    private static bool IsMoneyName(string name)
    {
        string lower = name.ToLowerInvariant();
        foreach (string token in MoneyTokens)
        {
            if (lower.Contains(token))
                return true;
        }
        return false;
    }

    private static bool IsFloatOrReal(DataTypeReference dataType)
    {
        return dataType is SqlDataTypeReference sql &&
               (sql.SqlDataTypeOption == SqlDataTypeOption.Float ||
                sql.SqlDataTypeOption == SqlDataTypeOption.Real);
    }
}
