using System;
using System.Collections.Generic;
using Microsoft.VisualStudio.Text;
using Microsoft.VisualStudio.Text.Adornments;
using Microsoft.VisualStudio.Text.Editor;
using SQLExtended.Settings;

namespace SQLExtended.EditorDiagnostics;

/// <summary>
/// Underlines syntax errors in a SQL view with ScriptDom, 750 ms after typing pauses.
/// Document generation is identical to the lint tagger's, with the error type
/// <see cref="PredefinedErrorTypeNames.SyntaxError"/>; lint is suppressed while syntax errors exist.
/// </summary>
internal sealed class SqlSyntaxErrorTagger : EditorDiagnosticTaggerBase
{
    public SqlSyntaxErrorTagger(ITextView view, ITextBuffer buffer)
        : base(view, buffer, "Syntax", PredefinedErrorTypeNames.SyntaxError)
    {
    }

    protected override bool IsEnabled(SQLExtendedSettings settings) => settings.SyntaxDiagnosticsEnabled;

    protected override Func<string, IReadOnlyList<SqlDiagnostic>> CaptureAnalyzer(SQLExtendedSettings settings) =>
        ScriptDiagnosticAnalyzer.SyntaxErrors;
}
