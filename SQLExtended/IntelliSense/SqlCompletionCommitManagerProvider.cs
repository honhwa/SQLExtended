using Microsoft.VisualStudio.Language.Intellisense.AsyncCompletion;
using Microsoft.VisualStudio.Language.Intellisense.AsyncCompletion.Data;
using Microsoft.VisualStudio.Shell;
using Microsoft.VisualStudio.Text;
using Microsoft.VisualStudio.Text.Editor;
using Microsoft.VisualStudio.Utilities;
using SQLExtended.Snippets;
using System;
using System.Collections.Generic;
using System.ComponentModel.Composition;
using System.Threading;

namespace SQLExtended.IntelliSense;

/// <summary>
/// MEF-exported provider that creates <see cref="SqlCompletionCommitManager"/> instances.
/// The commit manager intercepts snippet completion commits and starts a custom
/// tab-stop session for interactive placeholder editing.
/// </summary>
[Export(typeof(IAsyncCompletionCommitManagerProvider))]
[Name("SQLExtended SQL Completion Commit")]
[ContentType("SQL")]
internal sealed class SqlCompletionCommitManagerProvider : IAsyncCompletionCommitManagerProvider
{
    public IAsyncCompletionCommitManager GetOrCreate(ITextView textView)
    {
        SqlCompletionSource.DebugLog("[CommitManager] GetOrCreate called");
        return textView.Properties.GetOrCreateSingletonProperty(
            () => new SqlCompletionCommitManager(textView));
    }
}
