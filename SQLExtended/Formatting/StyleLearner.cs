using Microsoft.SqlServer.TransactSql.ScriptDom;
using SQLExtended.IntelliSense;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace SQLExtended.Formatting;

/// <summary>One option the learner would change, with the evidence it found in the sample.</summary>
public sealed class StyleChange
{
    public string Option { get; set; }
    public string From { get; set; }
    public string To { get; set; }
    public int ForCount { get; set; }
    public int AgainstCount { get; set; }
    public string Example { get; set; }
}

/// <summary>The profile inferred from a pasted sample, plus what changed and what could not be reproduced.</summary>
public sealed class StyleMatchResult
{
    public bool Parsed { get; set; }
    public string Error { get; set; }
    public FormatterOptions Options { get; set; }
    public List<StyleChange> Changes { get; } = new List<StyleChange>();
    public List<int> UnreproducedLines { get; } = new List<int>();
}

/// <summary>
/// "Match my style": observes an already-formatted SQL sample and returns a profile that lays SQL out
/// the same way. The formatter changes only whitespace and case, so every option here is inferred from
/// an observable trace in the sample (token case, leading whitespace, comma position ...). No evidence
/// means the starting value is kept — a profile never changes because the sample was silent about it.
/// </summary>
public static class StyleLearner
{
    public static StyleMatchResult Learn(string sampleSql, FormatterOptions starting)
    {
        var start = starting ?? new FormatterOptions();
        var result = new StyleMatchResult { Options = start.Clone() };

        if (string.IsNullOrWhiteSpace(sampleSql))
        {
            result.Error = "Paste a SQL sample first.";
            return result;
        }

        TSqlFragment fragment;
        IList<ParseError> errors;
        using (var reader = new StringReader(sampleSql))
            fragment = new TSql170Parser(true).Parse(reader, out errors);
        if (fragment == null || errors.Count > 0)
        {
            result.Error = "The sample does not parse. Formatting cannot be inferred from it.";
            return result;
        }
        result.Parsed = true;

        var tokens = fragment.ScriptTokenStream
            .Where(t => !IsTrivia(t.TokenType) && t.TokenType != TSqlTokenType.EndOfFile)
            .ToList();
        var lines = sampleSql.Replace("\r\n", "\n").Split('\n');

        InferKeywordCase(tokens, result);
        InferBuiltInFunctionCase(tokens, result);
        InferIdentifierCase(tokens, result);
        InferIndent(lines, result);
        InferCommaPosition(lines, result);
        InferSemicolon(tokens, result);
        InferBlankLineAfterGo(lines, result);
        InferSelectColumnLayout(tokens, lines, result);
        InferJoinLayout(tokens, lines, result);
        InferWhereLayout(tokens, lines, result);

        Verify(sampleSql, result);
        return result;
    }

    private static bool IsTrivia(TSqlTokenType type) =>
        type == TSqlTokenType.WhiteSpace ||
        type == TSqlTokenType.SingleLineComment ||
        type == TSqlTokenType.MultilineComment;

    private static void InferKeywordCase(List<TSqlParserToken> tokens, StyleMatchResult result)
    {
        var words = tokens.Where(IsKeywordLike).ToList();
        var upper = words.Count(t => IsUpper(t.Text));
        var lower = words.Count(t => IsLower(t.Text));
        var choice = Majority(upper, lower, words.Count, out var forCount, out var againstCount);
        if (choice == null) return;
        Apply(result, nameof(FormatterOptions.KeywordCase), result.Options.KeywordCase,
            choice.Value, () => result.Options.KeywordCase = choice.Value,
            forCount, againstCount, words.FirstOrDefault(t => IsUpper(t.Text) == (choice == CasingOption.Upper))?.Text);
    }

    private static void InferBuiltInFunctionCase(List<TSqlParserToken> tokens, StyleMatchResult result)
    {
        var calls = new List<TSqlParserToken>();
        for (int i = 0; i < tokens.Count; i++)
        {
            var t = tokens[i];
            if (SqlBuiltInFunctions.Find(t.Text) == null) continue;
            if (i + 1 >= tokens.Count || tokens[i + 1].TokenType != TSqlTokenType.LeftParenthesis) continue;
            if (i > 0 && tokens[i - 1].TokenType == TSqlTokenType.Dot) continue;
            calls.Add(t);
        }
        var upper = calls.Count(t => IsUpper(t.Text));
        var lower = calls.Count(t => IsLower(t.Text));
        var choice = Majority(upper, lower, calls.Count, out var forCount, out var againstCount, minTotal: 1);
        if (choice == null) return;
        Apply(result, nameof(FormatterOptions.BuiltInFunctionCase), result.Options.BuiltInFunctionCase,
            choice.Value, () => result.Options.BuiltInFunctionCase = choice.Value,
            forCount, againstCount, calls.FirstOrDefault(t => IsUpper(t.Text) == (choice == CasingOption.Upper))?.Text);
    }

    private static void InferIdentifierCase(List<TSqlParserToken> tokens, StyleMatchResult result)
    {
        // ScriptDom's IdentifierCase pass only re-cases bracketed names, so unbracketed identifiers
        // are not evidence for it — and re-casing a column changes its result-set heading.
        var names = tokens
            .Where(t => t.TokenType == TSqlTokenType.Identifier || t.TokenType == TSqlTokenType.QuotedIdentifier ||
                        t.TokenType == TSqlTokenType.AsciiStringOrQuotedIdentifier)
            .Select(t => t.Text)
            .Where(s => s.Length >= 3 && s[0] == '[' && s[s.Length - 1] == ']')
            .Select(s => s.Substring(1, s.Length - 2))
            .Where(IsWord).ToList();
        var upper = names.Count(IsUpper);
        var lower = names.Count(IsLower);
        var choice = Majority(upper, lower, names.Count, out var forCount, out var againstCount);
        if (choice == null) return;
        Apply(result, nameof(FormatterOptions.IdentifierCase), result.Options.IdentifierCase,
            choice.Value, () => result.Options.IdentifierCase = choice.Value,
            forCount, againstCount, names.FirstOrDefault(n => IsUpper(n) == (choice == CasingOption.Upper)));
    }

    private static void InferIndent(string[] lines, StyleMatchResult result)
    {
        var indents = lines.Select(LeadingWhitespace).Where(s => s.Length > 0).ToList();
        if (indents.Count < 2) return;
        bool tabs = indents.Any(s => s.IndexOf('\t') >= 0);
        var style = tabs ? IndentStyleOption.Tabs : IndentStyleOption.Spaces;
        if (style != result.Options.IndentStyle)
            Apply(result, nameof(FormatterOptions.IndentStyle), result.Options.IndentStyle, style,
                () => result.Options.IndentStyle = style, indents.Count, 0,
                indents.First(s => tabs ? s.IndexOf('\t') >= 0 : s.Length > 0).Replace("\t", "\\t"));

        if (tabs) return; // tabs carry their own width; do not guess a space count from a mixed line
        var widths = indents.Select(s => s.Length).Distinct().OrderBy(x => x).ToList();
        if (widths.Count == 0) return;
        int size = widths.Count == 1 ? widths[0] : widths.Zip(widths.Skip(1), (a, b) => b - a).Min();
        if (size <= 0 || size == result.Options.IndentSize) return;
        Apply(result, nameof(FormatterOptions.IndentSize), result.Options.IndentSize, size,
            () => result.Options.IndentSize = size, widths.Count, 0, string.Join(",", widths));
    }

    private static void InferCommaPosition(string[] lines, StyleMatchResult result)
    {
        int leading = 0, trailing = 0;
        string example = null;
        foreach (var raw in lines)
        {
            var line = raw.Trim();
            if (line.Length == 0 || line.StartsWith("--", StringComparison.Ordinal)) continue;
            if (line[0] == ',' && line.Length > 1) { leading++; example = line; }
            else if (line[line.Length - 1] == ',') { trailing++; example = line; }
        }
        if (leading + trailing < 2 || leading == trailing) return;
        var choice = leading > trailing ? CommaPositionOption.LeadingComma : CommaPositionOption.TrailingComma;
        if (choice == result.Options.CommaPosition) return;
        Apply(result, nameof(FormatterOptions.CommaPosition), result.Options.CommaPosition, choice,
            () => result.Options.CommaPosition = choice, Math.Max(leading, trailing), Math.Min(leading, trailing), example);
    }

    private static void InferSemicolon(List<TSqlParserToken> tokens, StyleMatchResult result)
    {
        int semicolons = tokens.Count(t => t.TokenType == TSqlTokenType.Semicolon);
        if (semicolons > 0 && result.Options.TrailingSemicolon != SemicolonOption.Always)
            Apply(result, nameof(FormatterOptions.TrailingSemicolon), result.Options.TrailingSemicolon,
                SemicolonOption.Always, () => result.Options.TrailingSemicolon = SemicolonOption.Always,
                semicolons, 0, ";");
    }

    private static void InferBlankLineAfterGo(string[] lines, StyleMatchResult result)
    {
        var counts = new List<int>();
        for (int i = 0; i < lines.Length; i++)
        {
            if (!string.Equals(lines[i].Trim(), "GO", StringComparison.OrdinalIgnoreCase)) continue;
            int blanks = 0, j = i + 1;
            for (; j < lines.Length && lines[j].Trim().Length == 0; j++) blanks++;
            if (j >= lines.Length) continue; // trailing GO — no statement after it, no evidence
            counts.Add(blanks);
        }
        if (counts.Count == 0) return;
        int value = counts.GroupBy(x => x).OrderByDescending(g => g.Count()).ThenBy(g => g.Key).First().Key;
        if (value == result.Options.BlankLineAfterGO) return;
        Apply(result, nameof(FormatterOptions.BlankLineAfterGO), result.Options.BlankLineAfterGO, value,
            () => result.Options.BlankLineAfterGO = value, counts.Count, 0, "GO");
    }

    private static void InferSelectColumnLayout(List<TSqlParserToken> tokens, string[] lines, StyleMatchResult result)
    {
        var selects = tokens.Where(t => IsKeywordLike(t) &&
                                        string.Equals(t.Text, "SELECT", StringComparison.OrdinalIgnoreCase)).ToList();
        if (selects.Count == 0) return;
        int alone = selects.Count(t => Line(lines, t.Line).Trim().Equals("SELECT", StringComparison.OrdinalIgnoreCase));
        if (alone < 2 || alone * 2 < selects.Count) return;
        var choice = SelectColumnLayoutOption.StackedFirstOnNewLine;
        if (choice == result.Options.SelectColumnLayout) return;
        Apply(result, nameof(FormatterOptions.SelectColumnLayout), result.Options.SelectColumnLayout, choice,
            () => result.Options.SelectColumnLayout = choice, alone, selects.Count - alone, "SELECT");
    }

    private static void InferJoinLayout(List<TSqlParserToken> tokens, string[] lines, StyleMatchResult result)
    {
        var joinWords = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
            { "JOIN", "INNER", "LEFT", "RIGHT", "FULL", "CROSS", "OUTER", "APPLY" };
        var joins = tokens.Where(t => string.Equals(t.Text, "JOIN", StringComparison.OrdinalIgnoreCase)).ToList();
        int newLine = 0, inline = 0;
        foreach (var join in joins)
        {
            var first = tokens.Where(t => t.Line == join.Line).OrderBy(t => t.Column).FirstOrDefault();
            if (first != null && joinWords.Contains(first.Text)) newLine++; else inline++;
        }
        if (joins.Count < 2 || newLine == inline) return;
        var choice = newLine > inline ? JoinLayoutOption.NewLine : JoinLayoutOption.SameLine;
        if (choice == result.Options.JoinLayout) return;
        Apply(result, nameof(FormatterOptions.JoinLayout), result.Options.JoinLayout, choice,
            () => result.Options.JoinLayout = choice, Math.Max(newLine, inline), Math.Min(newLine, inline), "JOIN");
    }

    private static void InferWhereLayout(List<TSqlParserToken> tokens, string[] lines, StyleMatchResult result)
    {
        var predicates = tokens.Where(t => IsKeywordLike(t) &&
            (string.Equals(t.Text, "AND", StringComparison.OrdinalIgnoreCase) ||
             string.Equals(t.Text, "OR", StringComparison.OrdinalIgnoreCase))).ToList();
        int newLine = 0, inline = 0;
        foreach (var p in predicates)
        {
            var first = tokens.Where(t => t.Line == p.Line).OrderBy(t => t.Column).FirstOrDefault();
            if (first != null && string.Equals(first.Text, p.Text, StringComparison.OrdinalIgnoreCase)) newLine++;
            else inline++;
        }
        if (predicates.Count < 2 || newLine == inline) return;
        var choice = newLine > inline ? WhereConditionLayoutOption.NewLinePerCondition : WhereConditionLayoutOption.Inline;
        if (choice == result.Options.WhereConditionLayout) return;
        Apply(result, nameof(FormatterOptions.WhereConditionLayout), result.Options.WhereConditionLayout, choice,
            () => result.Options.WhereConditionLayout = choice, Math.Max(newLine, inline), Math.Min(newLine, inline), pExample(predicates));
    }

    private static string pExample(List<TSqlParserToken> predicates) => predicates.FirstOrDefault()?.Text;

    private static void Verify(string sampleSql, StyleMatchResult result)
    {
        string formatted;
        try
        {
            var output = new SqlFormatterService(result.Options).Format(sampleSql);
            if (!output.Success) return;
            formatted = output.FormattedSql;
        }
        catch { return; }

        var expected = SignificantTokens(sampleSql);
        var actual = SignificantTokens(formatted);
        for (int i = 0; i < Math.Min(expected.Count, actual.Count); i++)
        {
            if (string.Equals(expected[i].Text, actual[i].Text, StringComparison.OrdinalIgnoreCase)) continue;
            int line = expected[i].Line;
            if (!result.UnreproducedLines.Contains(line)) result.UnreproducedLines.Add(line);
        }
        for (int i = Math.Min(expected.Count, actual.Count); i < Math.Max(expected.Count, actual.Count); i++)
        {
            var t = i < expected.Count ? expected[i] : actual[i];
            if (!result.UnreproducedLines.Contains(t.Line)) result.UnreproducedLines.Add(t.Line);
        }
    }

    private static List<TSqlParserToken> SignificantTokens(string sql)
    {
        using var reader = new StringReader(sql);
        var fragment = new TSql170Parser(true).Parse(reader, out _);
        if (fragment == null) return new List<TSqlParserToken>();
        return fragment.ScriptTokenStream
            .Where(t => !IsTrivia(t.TokenType) && t.TokenType != TSqlTokenType.EndOfFile)
            .ToList();
    }

    private static void Apply<T>(StyleMatchResult result, string option, T from, T to, Action set,
                                 int forCount, int againstCount, string example)
    {
        set();
        result.Changes.Add(new StyleChange
        {
            Option = option,
            From = from?.ToString(),
            To = to?.ToString(),
            ForCount = forCount,
            AgainstCount = againstCount,
            Example = example
        });
    }

    private static CasingOption? Majority(int upper, int lower, int total, out int forCount, out int againstCount, int minTotal = 2)
    {
        forCount = 0; againstCount = 0;
        if (total < minTotal) return null;
        int mixed = total - upper - lower;
        if (upper >= 1 && upper * 5 >= total * 4)
        {
            forCount = upper; againstCount = total - upper; return CasingOption.Upper;
        }
        if (lower >= 1 && lower * 5 >= total * 4)
        {
            forCount = lower; againstCount = total - lower; return CasingOption.Lower;
        }
        return null;
    }

    private static string LeadingWhitespace(string line)
    {
        int i = 0;
        while (i < line.Length && (line[i] == ' ' || line[i] == '\t')) i++;
        return line.Substring(0, i);
    }

    private static string Line(string[] lines, int line) =>
        line >= 1 && line <= lines.Length ? lines[line - 1] : string.Empty;

    // ScriptDom 180 has no generic TSqlTokenType.Keyword: SELECT/FROM/WHERE are distinct enum values.
    // A keyword token is a bare word that is not one of the identifier-like / variable token types.
    private static bool IsKeywordLike(TSqlParserToken t) =>
        IsWord(t.Text) &&
        t.TokenType != TSqlTokenType.Identifier &&
        t.TokenType != TSqlTokenType.QuotedIdentifier &&
        t.TokenType != TSqlTokenType.AsciiStringOrQuotedIdentifier &&
        t.TokenType != TSqlTokenType.Variable;

    private static bool IsWord(string s) => !string.IsNullOrEmpty(s) && s.All(c => char.IsLetter(c) || c == '_');
    private static bool IsUpper(string s) => IsWord(s) && s == s.ToUpperInvariant();
    private static bool IsLower(string s) => IsWord(s) && s == s.ToLowerInvariant();
}
