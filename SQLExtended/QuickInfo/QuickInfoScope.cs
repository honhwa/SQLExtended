using System;
using System.Collections.Generic;
using SQLExtended.Execution;
using SQLExtended.IntelliSense;

namespace SQLExtended.QuickInfo;

/// <summary>
/// What the hover at a caret can see: the tables (with aliases) of the statement the caret is in, and the
/// local tables — #temp, @table variables and CTEs — defined around it.
///
/// <para><b>Pure and tolerant.</b> The statement bounds come from a small scanner that survives half-written
/// SQL (a hover must work mid-edit, where a strict ScriptDom parse of the batch would fail), then
/// <see cref="AliasResolver.Resolve"/> extracts the tables from that statement. Locals are scanned from a
/// bounded window of the caret's batch, and a CTE is only kept when its definition falls inside the current
/// statement — a CTE belongs to one statement, while a temp table lives for the whole batch.</para>
/// </summary>
internal sealed class QuickInfoScope
{
    private const int LocalScanWindow = 64 * 1024;

    public IReadOnlyList<AliasResolver.TableReference> Tables { get; private set; } = Array.Empty<AliasResolver.TableReference>();
    public IReadOnlyList<LocalTableScanner.LocalTable> Locals { get; private set; } = Array.Empty<LocalTableScanner.LocalTable>();
    public int StatementStart { get; private set; }
    public int StatementEnd { get; private set; }

    public static QuickInfoScope Analyze(string document, int caret)
    {
        var scope = new QuickInfoScope();
        if (string.IsNullOrEmpty(document))
            return scope;

        caret = Math.Max(0, Math.Min(caret, document.Length));
        FindStatementBounds(document, caret, out int statementStart, out int statementEnd);
        scope.StatementStart = statementStart;
        scope.StatementEnd = statementEnd;

        string statementText = document.Substring(statementStart, statementEnd - statementStart);
        scope.Tables = AliasResolver.Resolve(statementText);

        var (batchStart, batchEnd) = CurrentStatementFinder.BatchAt(document, caret);
        int windowStart = Math.Max(batchStart, Math.Min(statementStart, caret - LocalScanWindow));
        int windowEnd = Math.Min(batchEnd, Math.Max(statementEnd, caret + LocalScanWindow));
        if (windowEnd > windowStart)
        {
            string windowText = document.Substring(windowStart, windowEnd - windowStart);
            var all = LocalTableScanner.Scan(windowText, includeCtes: true);
            var locals = new List<LocalTableScanner.LocalTable>(all.Count);
            foreach (var local in all)
            {
                if (local.IsCte)
                {
                    int absolute = windowStart + local.StartOffset;
                    if (absolute < statementStart || absolute >= statementEnd)
                        continue; // CTE of another statement in the same batch
                }
                locals.Add(local);
            }
            scope.Locals = locals;
        }

        return scope;
    }

    // ---- Tolerant statement bounds -------------------------------------------------------------------------------

    private static readonly HashSet<string> StatementStarters = new(StringComparer.OrdinalIgnoreCase)
    {
        "SELECT", "INSERT", "UPDATE", "DELETE", "MERGE", "WITH", "DECLARE", "EXEC", "EXECUTE",
        "CREATE", "ALTER", "DROP", "TRUNCATE", "RETURN", "PRINT", "USE",
    };

    /// <summary>DMLs that may be absorbed by a preceding INSERT or WITH (INSERT…SELECT; WITH cte AS (…) DML).</summary>
    private static readonly HashSet<string> DmlStarters = new(StringComparer.OrdinalIgnoreCase)
    {
        "SELECT", "UPDATE", "INSERT", "DELETE", "MERGE",
    };

    private static readonly HashSet<string> AbsorbingStarters = new(StringComparer.OrdinalIgnoreCase)
    {
        "INSERT", "WITH",
    };

    /// <summary>The word before a SELECT that marks a compound query rather than a new statement.</summary>
    private static readonly HashSet<string> CompoundConnectors = new(StringComparer.OrdinalIgnoreCase)
    {
        "UNION", "ALL", "EXCEPT", "INTERSECT",
    };

    /// <summary>
    /// Finds the statement containing (or ending at) <paramref name="caret"/>: boundaries are <c>;</c> at paren
    /// depth 0, a <c>GO</c> line, and the implicit statement starters T-SQL allows without a semicolon.
    /// </summary>
    internal static void FindStatementBounds(string text, int caret, out int start, out int end)
    {
        int clampedCaret = Math.Max(0, Math.Min(caret, text.Length));
        int statementStart = 0;
        int parenDepth = 0;
        string statementStarter = null;
        bool absorbedDml = false;
        string lastWord = null;
        bool inLineComment = false, inString = false, inQuotedIdent = false;
        int blockCommentDepth = 0;

        int i = 0;
        while (i < text.Length)
        {
            char c = text[i];

            if (inLineComment) { if (c == '\n') inLineComment = false; i++; continue; }
            if (blockCommentDepth > 0)
            {
                if (c == '*' && i + 1 < text.Length && text[i + 1] == '/') { blockCommentDepth--; i += 2; continue; }
                if (c == '/' && i + 1 < text.Length && text[i + 1] == '*') { blockCommentDepth++; i += 2; continue; }
                i++; continue;
            }
            if (inString) { if (c == '\'') inString = false; i++; continue; }
            if (inQuotedIdent) { if (c == '"') inQuotedIdent = false; i++; continue; }

            if (c == '-' && i + 1 < text.Length && text[i + 1] == '-') { inLineComment = true; i += 2; continue; }
            if (c == '/' && i + 1 < text.Length && text[i + 1] == '*') { blockCommentDepth = 1; i += 2; continue; }
            if (c == '\'') { inString = true; i++; continue; }
            if (c == '"') { inQuotedIdent = true; i++; continue; }
            if (c == '(') { parenDepth++; i++; continue; }
            if (c == ')') { if (parenDepth > 0) parenDepth--; i++; continue; }

            if (c == ';' && parenDepth == 0)
            {
                if (clampedCaret >= statementStart && clampedCaret <= i)
                {
                    TrimmedBounds(text, statementStart, i, out start, out end);
                    return;
                }
                statementStart = i + 1;
                parenDepth = 0; statementStarter = null; absorbedDml = false; lastWord = null;
                i++; continue;
            }

            if (c == '[' || IsIdentifierStart(c))
            {
                int tokenStart = i;
                string token = ReadIdentifier(text, ref i);

                if (parenDepth == 0 && string.Equals(token, "GO", StringComparison.OrdinalIgnoreCase) && IsGoLine(text, tokenStart, i))
                {
                    if (clampedCaret >= statementStart && clampedCaret <= tokenStart)
                    {
                        TrimmedBounds(text, statementStart, tokenStart, out start, out end);
                        return;
                    }
                    statementStart = i;
                    statementStarter = null; absorbedDml = false; lastWord = null;
                    continue;
                }

                // WITH followed by '(' is a table hint or options clause (FROM dbo.T WITH (NOLOCK)), not a CTE.
                bool isTableHint = string.Equals(token, "WITH", StringComparison.OrdinalIgnoreCase) && NextNonWhitespaceChar(text, i) == '(';
                if (parenDepth == 0 && !isTableHint && StatementStarters.Contains(token))
                {
                    if (statementStarter == null)
                    {
                        statementStarter = token;
                    }
                    else if (string.Equals(token, "SELECT", StringComparison.OrdinalIgnoreCase) &&
                             lastWord != null && CompoundConnectors.Contains(lastWord))
                    {
                        // compound query (UNION/EXCEPT/INTERSECT): same statement
                    }
                    else if (DmlStarters.Contains(token) && AbsorbingStarters.Contains(statementStarter) && !absorbedDml)
                    {
                        absorbedDml = true;
                    }
                    else
                    {
                        // new implicit statement: caret AT tokenStart belongs to the new statement
                        if (clampedCaret >= statementStart && clampedCaret < tokenStart)
                        {
                            TrimmedBounds(text, statementStart, tokenStart, out start, out end);
                            return;
                        }
                        statementStart = tokenStart;
                        statementStarter = token;
                        absorbedDml = false;
                    }
                }

                if (parenDepth == 0)
                    lastWord = token;

                continue;
            }

            i++;
        }

        TrimmedBounds(text, statementStart, text.Length, out start, out end);
    }

    private static void TrimmedBounds(string text, int rawStart, int rawEnd, out int start, out int end)
    {
        start = rawStart;
        while (start < rawEnd && char.IsWhiteSpace(text[start]))
            start++;
        end = rawEnd;
        while (end > start && char.IsWhiteSpace(text[end - 1]))
            end--;
    }

    /// <summary>True when the token [start, end) is a GO batch separator: alone on its line (trailing count/comment allowed).</summary>
    private static bool IsGoLine(string text, int start, int end)
    {
        int i = start - 1;
        while (i >= 0 && text[i] != '\n' && text[i] != '\r')
        {
            if (!char.IsWhiteSpace(text[i])) return false;
            i--;
        }

        i = end;
        while (i < text.Length && (text[i] == ' ' || text[i] == '\t')) i++;
        if (i >= text.Length || text[i] == '\r' || text[i] == '\n') return true;
        if (text[i] == '-' && i + 1 < text.Length && text[i + 1] == '-') return true;
        if (char.IsDigit(text[i]))
        {
            while (i < text.Length && char.IsDigit(text[i])) i++;
            while (i < text.Length && (text[i] == ' ' || text[i] == '\t')) i++;
            return i >= text.Length || text[i] == '\r' || text[i] == '\n' ||
                   (text[i] == '-' && i + 1 < text.Length && text[i + 1] == '-');
        }
        return false;
    }

    private static char NextNonWhitespaceChar(string text, int i)
    {
        while (i < text.Length && char.IsWhiteSpace(text[i])) i++;
        return i < text.Length ? text[i] : '\0';
    }

    private static string ReadIdentifier(string text, ref int i)
    {
        if (text[i] == '[')
        {
            int close = text.IndexOf(']', i + 1);
            if (close < 0) { string rest = text.Substring(i + 1); i = text.Length; return rest; }
            string name = text.Substring(i + 1, close - i - 1);
            i = close + 1;
            return name;
        }

        if (text[i] == '"')
        {
            int close = text.IndexOf('"', i + 1);
            if (close < 0) { string rest = text.Substring(i + 1); i = text.Length; return rest; }
            string name = text.Substring(i + 1, close - i - 1);
            i = close + 1;
            return name;
        }

        int start = i;
        while (i < text.Length && IsIdentifierChar(text[i]))
            i++;
        return text.Substring(start, i - start);
    }

    private static bool IsIdentifierStart(char c) => char.IsLetter(c) || c == '_';
    private static bool IsIdentifierChar(char c) => char.IsLetterOrDigit(c) || c == '_' || c == '$';
}
