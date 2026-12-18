using Microsoft.VisualStudio.Text;
using Microsoft.VisualStudio.Text.Adornments;
using Microsoft.VisualStudio.Text.Editor;
using Microsoft.VisualStudio.Text.Tagging;
using Microsoft.VisualStudio.Utilities;
using SQLExtended.Diagnostics;
using System;
using System.ComponentModel.Composition;

namespace SQLExtended.EditorDiagnostics;

/// <summary>
/// Attaches a <see cref="SqlSyntaxErrorTagger"/> to every SQL view.
/// A view tagger rather than a buffer tagger, for the reasons the rainbow provider gives.
/// </summary>
[Export(typeof(IViewTaggerProvider))]
[ContentType("SQL")]
[TagType(typeof(IErrorTag))]
[TextViewRole(PredefinedTextViewRoles.Document)]
[Name("SQLExtended Syntax Errors")]
internal sealed class SqlSyntaxErrorTaggerProvider : IViewTaggerProvider
{
    public ITagger<T> CreateTagger<T>(ITextView textView, ITextBuffer buffer) where T : ITag
    {
        if (textView?.TextBuffer == null || buffer == null || textView.TextBuffer != buffer)
            return null;

        try
        {
            return textView.Properties.GetOrCreateSingletonProperty(() => new SqlSyntaxErrorTagger(textView, buffer)) as ITagger<T>;
        }
        catch (Exception ex)
        {
            SQLExtendedLog.Error("Syntax", "Failed to create the syntax error tagger.", ex);
            return null;
        }
    }
}
