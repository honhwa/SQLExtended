using Microsoft.VisualStudio.Text;
using Microsoft.VisualStudio.Text.Adornments;
using Microsoft.VisualStudio.Text.Editor;
using Microsoft.VisualStudio.Text.Tagging;
using Microsoft.VisualStudio.Utilities;
using SQLExtended.Diagnostics;
using System;
using System.ComponentModel.Composition;

namespace SQLExtended.EditorDiagnostics;

/// <summary>Attaches a <see cref="LintTagger"/> to every SQL view.</summary>
[Export(typeof(IViewTaggerProvider))]
[ContentType("SQL")]
[TagType(typeof(IErrorTag))]
[TextViewRole(PredefinedTextViewRoles.Document)]
[Name("SQLExtended Lint")]
internal sealed class LintTaggerProvider : IViewTaggerProvider
{
    public ITagger<T> CreateTagger<T>(ITextView textView, ITextBuffer buffer) where T : ITag
    {
        if (textView?.TextBuffer == null || buffer == null || textView.TextBuffer != buffer)
            return null;

        try
        {
            return textView.Properties.GetOrCreateSingletonProperty(() => new LintTagger(textView, buffer)) as ITagger<T>;
        }
        catch (Exception ex)
        {
            SQLExtendedLog.Error("Lint", "Failed to create the lint tagger.", ex);
            return null;
        }
    }
}
