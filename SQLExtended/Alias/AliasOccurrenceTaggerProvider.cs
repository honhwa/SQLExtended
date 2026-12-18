using Microsoft.VisualStudio.Text;
using Microsoft.VisualStudio.Text.Classification;
using Microsoft.VisualStudio.Text.Editor;
using Microsoft.VisualStudio.Text.Tagging;
using Microsoft.VisualStudio.Utilities;
using SQLExtended.Diagnostics;
using System;
using System.ComponentModel.Composition;

namespace SQLExtended.Alias;

[Export(typeof(IViewTaggerProvider))]
[ContentType("SQL")]
[TagType(typeof(ClassificationTag))]
[TextViewRole(PredefinedTextViewRoles.Document)]
[Name("SQLExtended Alias Occurrences")]
internal sealed class AliasOccurrenceTaggerProvider : IViewTaggerProvider
{
    [Import]
    internal IClassificationTypeRegistryService ClassificationRegistry { get; set; }

    public ITagger<T> CreateTagger<T>(ITextView textView, ITextBuffer buffer) where T : ITag
    {
        if (textView?.TextBuffer == null || buffer == null || textView.TextBuffer != buffer || ClassificationRegistry == null)
            return null;
        try
        {
            return textView.Properties.GetOrCreateSingletonProperty(
                () => new AliasOccurrenceTagger(textView, buffer, ClassificationRegistry)) as ITagger<T>;
        }
        catch (Exception ex)
        {
            SQLExtendedLog.Error("Alias", "Failed to create the alias occurrence tagger.", ex);
            return null;
        }
    }
}
