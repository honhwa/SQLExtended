using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.VisualStudio.Text;
using Microsoft.VisualStudio.Text.Adornments;
using Microsoft.VisualStudio.Text.Editor;
using SQLExtended.Settings;

namespace SQLExtended.EditorDiagnostics;

/// <summary>
/// Underlines lint rule warnings in a SQL view as <see cref="PredefinedErrorTypeNames.Warning"/> squiggles,
/// 750 ms after typing pauses. The disabled rule ids are copied on the UI thread so the worker never touches
/// the live settings object; lint itself stays silent while the script has syntax errors.
/// </summary>
internal sealed class LintTagger : EditorDiagnosticTaggerBase
{
    public LintTagger(ITextView view, ITextBuffer buffer)
        : base(view, buffer, "Lint", PredefinedErrorTypeNames.Warning)
    {
    }

    protected override bool IsEnabled(SQLExtendedSettings settings) => settings.LintEnabled;

    protected override Func<string, IReadOnlyList<SqlDiagnostic>> CaptureAnalyzer(SQLExtendedSettings settings)
    {
        string[] disabled = (settings.LintDisabledRules ?? new List<string>())
            .Where(id => !string.IsNullOrWhiteSpace(id))
            .ToArray();
        return sql => ScriptDiagnosticAnalyzer.Analyze(sql, disabled).LintDiagnostics;
    }
}
