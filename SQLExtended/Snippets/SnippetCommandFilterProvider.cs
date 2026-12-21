using Microsoft.VisualStudio.Editor;
using Microsoft.VisualStudio.Text.Editor;
using Microsoft.VisualStudio.Utilities;
using SQLExtended.IntelliSense;
using System;
using System.ComponentModel.Composition;

namespace SQLExtended.Snippets
{

    /// <summary>
    /// MEF-exported listener that installs a <see cref="SnippetCommandFilter"/> on each SQL text view.
    /// The command filter intercepts Tab/Backtab/Return/Escape via the VS IOleCommandTarget chain,
    /// which is how SSMS routes keyboard commands (WPF KeyProcessor doesn't work in SSMS SQL editors).
    /// </summary>
    [Export(typeof(IWpfTextViewCreationListener))]
    [Name("SQLExtended Snippet Command Filter")]
    [ContentType("SQL")]
    [TextViewRole(PredefinedTextViewRoles.Editable)]
    internal sealed class SnippetCommandFilterProvider : IWpfTextViewCreationListener
    {
        [Import]
        internal IVsEditorAdaptersFactoryService AdapterFactory { get; set; }

        public void TextViewCreated(IWpfTextView textView)
        {
            var vsTextView = AdapterFactory.GetViewAdapter(textView);
            if (vsTextView == null)
            {
                SqlCompletionSource.DebugLog("[CommandFilter] GetViewAdapter returned null, skipping");
                return;
            }

            var filter = new SnippetCommandFilter(textView);
            textView.Properties.AddProperty(typeof(SnippetCommandFilter), filter);

            vsTextView.AddCommandFilter(filter, out var nextTarget);
            filter.NextTarget = nextTarget;

            SqlCompletionSource.DebugLog("[CommandFilter] Installed on SQL text view");
        }
    }
}
