using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using SQLExtended.Cache;
using SQLExtended.Cache.Models;
using Microsoft.VisualStudio.Language.Intellisense;
using Microsoft.VisualStudio.Shell;
using Microsoft.VisualStudio.Text;

namespace SQLExtended.IntelliSense;

/// <summary>
/// Provides parameter signature hints when the cursor is inside a stored procedure
/// or function call. Shows parameter names, types, and highlights the current parameter.
/// </summary>
internal sealed class SignatureHelpSource : ISignatureHelpSource
{
    private readonly ITextBuffer _textBuffer;
    private bool _disposed;

    public SignatureHelpSource(ITextBuffer textBuffer)
    {
        _textBuffer = textBuffer;
    }

    public void AugmentSignatureHelpSession(ISignatureHelpSession session, IList<ISignature> signatures)
    {
        if (_disposed)
            return;

        try
        {
            var snapshot = _textBuffer.CurrentSnapshot;
            int position = session.GetTriggerPoint(_textBuffer).GetPosition(snapshot);
            string fullText = snapshot.GetText();

            var callInfo = SignatureHelpParser.ParseCallAtCursor(fullText, position);
            if (callInfo == null)
                return;

            // Built-in T-SQL functions (GETDATE, DATEADD, STRING_SPLIT, …) are intrinsic
            // to the language — resolve them from the catalog with no connection required.
            // They can't be schema-qualified, so only match unqualified calls.
            if (callInfo.Schema == null)
            {
                var builtIn = SqlBuiltInFunctions.Find(callInfo.ObjectName);
                if (builtIn != null && builtIn.RequiresParentheses && builtIn.Parameters.Count > 0)
                {
                    var span = snapshot.CreateTrackingSpan(
                        new Span(callInfo.ParametersStart, position - callInfo.ParametersStart),
                        SpanTrackingMode.EdgeInclusive);
                    signatures.Add(new BuiltInFunctionSignature(builtIn, span, callInfo.CurrentParameterIndex));
                    return;
                }
            }

            string connectionString = null;
            string currentDb = null;

            ThreadHelper.JoinableTaskFactory.Run(async () =>
            {
                await ThreadHelper.JoinableTaskFactory.SwitchToMainThreadAsync();
                connectionString = ConnectionHelper.GetActiveConnectionString();
                currentDb = ConnectionHelper.GetCurrentDatabaseName();
            });

            if (string.IsNullOrEmpty(connectionString) || string.IsNullOrEmpty(currentDb))
                return;

            var cache = SchemaCache.Instance;
            string connKey = cache.GetConnectionKey(connectionString);

            var obj = cache.FindObject(connKey, currentDb, callInfo.Schema, callInfo.ObjectName);
            if (obj == null)
                return;

            string type = obj.ObjectType?.Trim();
            if (type != "P" && type != "FN" && type != "IF" && type != "TF")
                return;

            var parameters = cache.GetParameters(connKey, currentDb, obj.SchemaName, obj.ObjectName);
            if (parameters == null || parameters.Count == 0)
                return;

            var applicableTo = snapshot.CreateTrackingSpan(
                new Span(callInfo.ParametersStart, position - callInfo.ParametersStart),
                SpanTrackingMode.EdgeInclusive);

            var signature = new SqlSignature(
                obj.SchemaName, obj.ObjectName, obj.ObjectTypeDisplay,
                parameters, applicableTo, callInfo.CurrentParameterIndex);

            signatures.Add(signature);
        }
        catch
        {
            // Never crash SSMS
        }
    }

    public ISignature GetBestMatch(ISignatureHelpSession session)
    {
        if (session.Signatures.Count > 0)
            return session.Signatures[0];
        return null;
    }

    public void Dispose()
    {
        _disposed = true;
    }
}
