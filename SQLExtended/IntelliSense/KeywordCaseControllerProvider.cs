using Microsoft.VisualStudio.Text.Editor;
using Microsoft.VisualStudio.Utilities;
using System;
using System.ComponentModel.Composition;

namespace SQLExtended.IntelliSense
{

    /// <summary>
    /// MEF listener that attaches a <see cref="KeywordCaseController"/> to every editable SQL view.
    /// </summary>
    [Export(typeof(IWpfTextViewCreationListener))]
    [Name("SQLExtended Keyword Case Controller")]
    [ContentType("SQL")]
    [TextViewRole(PredefinedTextViewRoles.Editable)]
    internal sealed class KeywordCaseControllerProvider : IWpfTextViewCreationListener
    {
        public void TextViewCreated(IWpfTextView textView)
        {
            textView.Properties.GetOrCreateSingletonProperty(() => new KeywordCaseController(textView));
        }
    }
}
