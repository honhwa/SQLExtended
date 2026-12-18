using Microsoft.SqlServer.TransactSql.ScriptDom;

namespace SQLExtended.EditorDiagnostics.LintRules;

/// <summary>Detects NOLOCK / READUNCOMMITTED table hints — id "nolock".</summary>
public sealed class NoLockRule : LintRuleVisitor
{
    public override string Id => "nolock";

    public override void Visit(TableHint node)
    {
        if (node.HintKind != TableHintKind.NoLock &&
            node.HintKind != TableHintKind.ReadUncommitted)
            return;

        Report(node, "NOLOCK/READUNCOMMITTED can read uncommitted data.");
    }
}
