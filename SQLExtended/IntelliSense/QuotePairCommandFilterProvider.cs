using Microsoft.VisualStudio.Editor;
using Microsoft.VisualStudio.Language.Intellisense.AsyncCompletion;
using Microsoft.VisualStudio.Text.Editor;
using Microsoft.VisualStudio.TextManager.Interop;
using Microsoft.VisualStudio.Utilities;
using System;
using System.ComponentModel.Composition;

namespace SQLExtended.IntelliSense
{
    [Export(typeof(IVsTextViewCreationListener))]
    [ContentType("SQL")]
    [TextViewRole(PredefinedTextViewRoles.Editable)]
    [Name("SQLExtended Quote Pair Command Filter")]
    internal sealed class QuotePairCommandFilterProvider : IVsTextViewCreationListener
    {
        [Import]
        internal IVsEditorAdaptersFactoryService AdapterFactory { get; set; }

        [Import]
        internal IAsyncCompletionBroker CompletionBroker { get; set; }

        public void VsTextViewCreated(IVsTextView textViewAdapter)
        {
            var wpfView = AdapterFactory?.GetWpfTextView(textViewAdapter);
            if (wpfView == null)
                return;

            wpfView.Properties.GetOrCreateSingletonProperty(() => new QuotePairCommandFilter(textViewAdapter, wpfView, CompletionBroker));
        }
    }
}
