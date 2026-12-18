using System.Collections.Generic;
using Microsoft.SqlServer.TransactSql.ScriptDom;

namespace SQLExtended.EditorDiagnostics;

/// <summary>A pure lint rule over an already-parsed, error-free ScriptDom fragment.</summary>
public interface ISqlLintRule
{
    string Id { get; }

    IEnumerable<SqlDiagnostic> Inspect(TSqlFragment fragment);
}
