using Microsoft.SqlServer.TransactSql.ScriptDom;

namespace SQLExtended.EditorDiagnostics.LintRules;

/// <summary>
/// Detects table references with no schema qualifier — id "missing-schema".
/// Temp tables (<c>#</c>) and table variables (<c>@</c>) are ignored.
/// </summary>
public sealed class MissingSchemaRule : LintRuleVisitor
{
    public override string Id => "missing-schema";

    public override void Visit(NamedTableReference node)
    {
        SchemaObjectName obj = node.SchemaObject;
        if (obj == null || obj.SchemaIdentifier != null)
            return;

        string name = obj.BaseIdentifier?.Value ?? string.Empty;
        if (name.StartsWith("#") || name.StartsWith("@"))
            return;

        Report(node, "Qualify the table with its schema (e.g. dbo.Table).");
    }
}
