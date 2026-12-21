using System;
using System.Collections.Generic;

namespace SQLExtended.QuickInfo;

/// <summary>The identifier under a caret and the dotted qualifier in front of it.</summary>
internal sealed class QuickInfoIdentifier
{
    /// <summary>The word under the caret, brackets removed (an escaped <c>]]</c> is a literal <c>]</c>).</summary>
    public string Identifier { get; set; }

    /// <summary>Qualifier segments in order: <c>o</c> for <c>o.Col</c>, <c>[db, dbo, Orders]</c> for <c>db.dbo.Orders.Col</c>.</summary>
    public IReadOnlyList<string> QualifierParts { get; set; } = Array.Empty<string>();

    /// <summary>Span of the word in the document (brackets included when the identifier is bracketed).</summary>
    public int SpanStart { get; set; }
    public int SpanLength { get; set; }
}

/// <summary>
/// Finds the SQL identifier under a caret for QuickInfo. Pure string scanning, free of the editor so the
/// tests link it. Understands <c>[bracketed names]</c> (including spaces and escaped <c>]]</c>) and the
/// dotted chain in front of the word.
/// </summary>
internal static class QuickInfoIdentifierFinder
{
    public static bool TryFind(string text, int position, out QuickInfoIdentifier result)
    {
        result = null;
        if (string.IsNullOrEmpty(text)) return false;

        position = Math.Max(0, Math.Min(position, text.Length));

        string identifier;
        int spanStart;
        int spanLength;

        // A bracketed name wins over plain identifier scanning: [Order Total] contains a space, so the
        // character scan would stop at the space and return half the name.
        if (TryGetBracketedAt(text, position, out identifier, out int bracketStart, out int bracketEnd))
        {
            spanStart = bracketStart;
            spanLength = bracketEnd - bracketStart;
        }
        else
        {
            int start = position;
            int end = position;
            while (start > 0 && IsIdentifierChar(text[start - 1])) start--;
            while (end < text.Length && IsIdentifierChar(text[end])) end++;
            if (start == end)
                return false;

            identifier = text.Substring(start, end - start);
            spanStart = start;
            spanLength = end - start;
        }

        if (string.IsNullOrEmpty(identifier))
            return false;

        // Walk back over ".segment" chains: a.b.c.<word>
        var parts = new List<string>();
        int probe = spanStart;
        while (probe > 0)
        {
            int p = probe - 1;
            while (p >= 0 && char.IsWhiteSpace(text[p])) p--;
            if (p < 0 || text[p] != '.') break;
            p--;
            while (p >= 0 && char.IsWhiteSpace(text[p])) p--;
            if (p < 0) break;

            if (text[p] == ']')
            {
                int open = text.LastIndexOf('[', p);
                if (open < 0) break;
                parts.Insert(0, text.Substring(open + 1, p - open - 1).Replace("]]", "]"));
                probe = open;
            }
            else if (IsIdentifierChar(text[p]))
            {
                int segEnd = p + 1;
                while (p >= 0 && IsIdentifierChar(text[p])) p--;
                parts.Insert(0, text.Substring(p + 1, segEnd - (p + 1)));
                probe = p + 1;
            }
            else
            {
                break;
            }
        }

        result = new QuickInfoIdentifier
        {
            Identifier = identifier,
            QualifierParts = parts,
            SpanStart = spanStart,
            SpanLength = spanLength,
        };
        return true;
    }

    private static bool TryGetBracketedAt(string text, int position, out string identifier, out int start, out int end)
    {
        identifier = null;
        start = end = 0;

        int open = -1;
        if (position < text.Length && text[position] == '[')
        {
            open = position;
        }
        else
        {
            for (int i = Math.Min(position, text.Length) - 1; i >= 0; i--)
            {
                if (text[i] == '\n' || text[i] == '\r') break;
                if (text[i] == '[') { open = i; break; }
                if (text[i] == ']') return false;
            }
        }
        if (open < 0) return false;

        int close = open + 1;
        while (true)
        {
            int idx = text.IndexOf(']', close);
            if (idx < 0) return false;
            if (idx + 1 < text.Length && text[idx + 1] == ']') { close = idx + 2; continue; }
            close = idx;
            break;
        }
        if (close < 0 || position > close) return false;

        string inner = text.Substring(open + 1, close - open - 1).Replace("]]", "]");
        if (inner.Length == 0) return false;

        identifier = inner;
        start = open;
        end = close + 1;
        return true;
    }

    private static bool IsIdentifierChar(char c) =>
        char.IsLetterOrDigit(c) || c == '_' || c == '@' || c == '#' || c == '$';
}
