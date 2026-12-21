using System;
using System.Collections.Generic;
using System.Linq;

namespace SQLExtended.EditorDiagnostics
{

    /// <summary>The result of parsing a script once: syntax errors, and lint warnings when there are none.</summary>
    public sealed class ScriptDiagnosticAnalysis
    {
        public IReadOnlyList<SqlDiagnostic> SyntaxErrors { get; }
        public IReadOnlyList<SqlDiagnostic> LintDiagnostics { get; }

        public bool HasSyntaxErrors => SyntaxErrors.Count > 0;

        public ScriptDiagnosticAnalysis(IReadOnlyList<SqlDiagnostic> syntaxErrors, IReadOnlyList<SqlDiagnostic> lintDiagnostics)
        {
            SyntaxErrors = syntaxErrors ?? Array.Empty<SqlDiagnostic>();
            LintDiagnostics = lintDiagnostics ?? Array.Empty<SqlDiagnostic>();
        }
    }
}
