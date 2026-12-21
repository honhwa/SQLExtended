using Microsoft.VisualStudio.Editor;
using Microsoft.VisualStudio.Language.Intellisense.AsyncCompletion;
using Microsoft.VisualStudio.OLE.Interop;
using Microsoft.VisualStudio.Text.Editor;
using Microsoft.VisualStudio.TextManager.Interop;
using Microsoft.VisualStudio.Utilities;
using System;
using System.ComponentModel.Composition;

namespace SQLExtended.IntelliSense
{

    /// <summary>
    /// Attaches an <see cref="IOleCommandTarget"/> filter to each SQL text view so we can
    /// intercept Ctrl+Space (Edit.CompleteWord / Edit.ListMembers) before SSMS's legacy
    /// T-SQL IntelliSense consumes it, and invoke our async completion broker instead.
    /// </summary>
    [Export(typeof(IVsTextViewCreationListener))]
    [ContentType("SQL")]
    [TextViewRole(PredefinedTextViewRoles.Editable)]
    [Name("SQLExtended SQL Completion Command Filter")]
    internal sealed class SqlCompletionCommandFilterProvider : IVsTextViewCreationListener
    {
        [Import]
        internal IVsEditorAdaptersFactoryService AdapterFactory { get; set; }

        [Import]
        internal IAsyncCompletionBroker CompletionBroker { get; set; }

        public void VsTextViewCreated(IVsTextView textViewAdapter)
        {
            var wpfView = AdapterFactory?.GetWpfTextView(textViewAdapter);
            if (wpfView == null)
            {
                SqlCompletionSource.DebugLog("[CmdFilter] VsTextViewCreated — wpfView null, skipping");
                return;
            }

            SqlCompletionSource.DebugLog($"[CmdFilter] VsTextViewCreated — attaching, contentType={wpfView.TextBuffer.ContentType.TypeName}");

            wpfView.Properties.GetOrCreateSingletonProperty(
                () => new SqlCompletionCommandFilter(textViewAdapter, wpfView, CompletionBroker));
        }
    }
}
