using System;
using Microsoft.SqlServer.TransactSql.ScriptDom;

namespace SQLExtended.EditorDiagnostics.LintRules;

/// <summary>Detects a CREATE PROCEDURE whose name starts with <c>sp_</c> — id "sp-prefix".</summary>
public sealed class SpPrefixRule : LintRuleVisitor
{
    public override string Id => "sp-prefix";

    public override void Visit(CreateProcedureStatement node)
    {
        string procName = node.ProcedureReference?.Name?.BaseIdentifier?.Value ?? string.Empty;
        if (!procName.StartsWith("sp_", StringComparison.OrdinalIgnoreCase))
            return;

        Report(node, "Avoid the sp_ prefix on procedures (it clashes with system catalog lookups).");
    }
}
