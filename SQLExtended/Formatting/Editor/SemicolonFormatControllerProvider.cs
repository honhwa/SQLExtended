using Microsoft.VisualStudio.Text.Editor;
using Microsoft.VisualStudio.Text.Operations;
using Microsoft.VisualStudio.Utilities;
using System;
using System.ComponentModel.Composition;

namespace SQLExtended.Formatting.Editor
{

    /// <summary>MEF listener that attaches a <see cref="SemicolonFormatController"/> to every editable SQL view.</summary>
    [Export(typeof(IWpfTextViewCreationListener))]
    [Name("SQLExtended Semicolon Format Controller")]
    [ContentType("SQL")]
    [TextViewRole(PredefinedTextViewRoles.Editable)]
    internal sealed class SemicolonFormatControllerProvider : IWpfTextViewCreationListener
    {
        [Import]
        internal ITextBufferUndoManagerProvider UndoManagerProvider { get; set; }

        public void TextViewCreated(IWpfTextView textView) =>
            textView.Properties.GetOrCreateSingletonProperty(() => new SemicolonFormatController(textView, UndoManagerProvider));
    }
}
