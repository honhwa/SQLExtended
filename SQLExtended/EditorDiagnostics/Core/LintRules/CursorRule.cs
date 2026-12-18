using Microsoft.SqlServer.TransactSql.ScriptDom;

namespace SQLExtended.EditorDiagnostics.LintRules;

/// <summary>Detects DECLARE CURSOR — id "cursor".</summary>
public sealed class CursorRule : LintRuleVisitor
{
    public override string Id => "cursor";

    public override void Visit(DeclareCursorStatement node) =>
        Report(node, "Cursor detected: consider a set-based approach.");
}
