using Microsoft.VisualStudio.Text.Editor;
using Microsoft.VisualStudio.Utilities;
using System.ComponentModel.Composition;

namespace SQLExtended.Snippets
{

    /// <summary>
    /// MEF-exported provider that attaches a <see cref="SnippetKeyProcessor"/> to SQL editor views.
    /// The key processor intercepts Tab, Shift+Tab, Enter, and Escape during active snippet sessions.
    /// </summary>
    [Export(typeof(IKeyProcessorProvider))]
    [Name("SQLExtended Snippet KeyProcessor")]
    [ContentType("SQL")]
    [Order(Before = "default")]
    [TextViewRole(PredefinedTextViewRoles.Editable)]
    internal sealed class SnippetKeyProcessorProvider : IKeyProcessorProvider
    {
        public KeyProcessor GetAssociatedProcessor(IWpfTextView wpfTextView)
        {
            return wpfTextView.Properties.GetOrCreateSingletonProperty(
                () => new SnippetKeyProcessor(wpfTextView));
        }
    }
}
