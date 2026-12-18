using System;
using System.Collections.Generic;

namespace SQLExtended.EditorDiagnostics;

/// <summary>
/// Turns a diagnostic's 1-based (line, column) into a span inside the analyzed text. Pure, so the clamping
/// rules — which exist because a parse error can land on an empty line or past the end of its line — are
/// testable without an editor.
///
/// <para>The span never crosses the end of its line (unless the line is empty) and never past the end of the
/// document. A diagnostic with <see cref="SqlDiagnostic.Length"/> 0 (ScriptDom parse errors carry no extent)
/// underlines up to 30 characters, matching the syntax squiggle's width.</para>
/// </summary>
public static class DiagnosticSpanMapper
{
    private const int DefaultSyntaxLength = 30;

    public static bool TryMap(string text, SqlDiagnostic diagnostic, out int start, out int length)
    {
        start = 0;
        length = 0;
        if (string.IsNullOrEmpty(text) || diagnostic == null)
            return false;

        // 1-based line -> [lineStart, lineEnd) excluding the line break (\n, and \r before it in CRLF).
        int requestedLine = Math.Max(1, diagnostic.Line);
        int lineStart = 0;
        int currentLine = 1;
        while (currentLine < requestedLine)
        {
            int newline = text.IndexOf('\n', lineStart);
            if (newline < 0)
                break; // line number past the document: clamp to its last line
            lineStart = newline + 1;
            currentLine++;
        }

        int nextNewline = lineStart < text.Length ? text.IndexOf('\n', lineStart) : -1;
        int lineEnd = nextNewline >= 0 ? nextNewline : text.Length;
        if (lineEnd > lineStart && text[lineEnd - 1] == '\r')
            lineEnd--;

        int requestedStart = lineStart + Math.Max(0, diagnostic.Column - 1);
        start = Math.Min(requestedStart, Math.Max(lineStart, lineEnd - 1));

        // An error at EOF can point past the trailing newline; keep the squiggle on a real character.
        if (start >= text.Length)
            start = text.Length - 1;
        if (start < 0)
            return false;

        int remainingOnLine = lineEnd - start;
        int maxAvailable = remainingOnLine > 0 ? remainingOnLine : text.Length - start;
        int wanted = diagnostic.Length > 0 ? diagnostic.Length : DefaultSyntaxLength;
        length = Math.Max(1, Math.Min(wanted, maxAvailable));
        if (start + length > text.Length)
            length = Math.Max(1, text.Length - start);

        return true;
    }
}
