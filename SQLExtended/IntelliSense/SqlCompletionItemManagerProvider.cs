using Microsoft.VisualStudio.Language.Intellisense.AsyncCompletion;
using Microsoft.VisualStudio.Text.Editor;
using Microsoft.VisualStudio.Utilities;
using System;
using System.ComponentModel.Composition;
using System.Linq;

namespace SQLExtended.IntelliSense
{

    /// <summary>
    /// MEF-exported provider for the SQL completion item manager. Runs before the
    /// default so our ranking takes precedence for SQL buffers.
    /// </summary>
    [Export(typeof(IAsyncCompletionItemManagerProvider))]
    [Name("SQLExtended SQL Completion Item Manager")]
    [ContentType("SQL")]
    [Order(Before = "default")]
    internal sealed class SqlCompletionItemManagerProvider : IAsyncCompletionItemManagerProvider
    {
        public IAsyncCompletionItemManager GetOrCreate(ITextView textView)
            => textView.Properties.GetOrCreateSingletonProperty(() => new SqlCompletionItemManager());
    }
}
