using Microsoft.VisualStudio.Language.Intellisense.AsyncCompletion;
using Microsoft.VisualStudio.Text.Editor;
using Microsoft.VisualStudio.Utilities;
using System;
using System.ComponentModel.Composition;

namespace SQLExtended.IntelliSense
{

    /// <summary>
    /// MEF-exported provider that attaches <see cref="SqlCompletionKeyProcessor"/> to SQL editor views.
    /// The key processor handles Ctrl+Space to manually trigger the async completion session,
    /// since SSMS's legacy IntelliSense can intercept the standard binding before it reaches the broker.
    /// </summary>
    [Export(typeof(IKeyProcessorProvider))]
    [Name("SQLExtended SQL Completion KeyProcessor")]
    [ContentType("SQL")]
    [Order(Before = "default")]
    [TextViewRole(PredefinedTextViewRoles.Editable)]
    internal sealed class SqlCompletionKeyProcessorProvider : IKeyProcessorProvider
    {
        [Import]
        internal IAsyncCompletionBroker CompletionBroker { get; set; }

        public KeyProcessor GetAssociatedProcessor(IWpfTextView wpfTextView)
        {
            return wpfTextView.Properties.GetOrCreateSingletonProperty(
                () => new SqlCompletionKeyProcessor(wpfTextView, CompletionBroker));
        }
    }
}
