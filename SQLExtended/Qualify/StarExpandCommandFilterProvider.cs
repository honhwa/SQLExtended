using Microsoft.VisualStudio.Editor;
using Microsoft.VisualStudio.Language.Intellisense.AsyncCompletion;
using Microsoft.VisualStudio.Text.Editor;
using Microsoft.VisualStudio.TextManager.Interop;
using Microsoft.VisualStudio.Utilities;
using System;
using System.ComponentModel.Composition;
using System.Linq;

namespace SQLExtended.Qualify
{
    [Export(typeof(IVsTextViewCreationListener))]
    [ContentType("SQL")]
    [TextViewRole(PredefinedTextViewRoles.Editable)]
    [Name("SQLExtended Star Expand Command Filter")]
    internal sealed class StarExpandCommandFilterProvider : IVsTextViewCreationListener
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

            wpfView.Properties.GetOrCreateSingletonProperty(() => new StarExpandCommandFilter(textViewAdapter, wpfView, CompletionBroker));
        }
    }
}
