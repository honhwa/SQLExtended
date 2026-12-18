using System;
using System.Collections.Generic;
using System.Linq;

namespace SQLExtended.Tabs;

public sealed class TabMatch
{
    public TabRecord Record { get; set; }
    public IReadOnlyList<TabMatchSpan> MatchSpans { get; set; } = Array.Empty<TabMatchSpan>();
}

public sealed class TabMatchSpan
{
    public int Start { get; set; }
    public int Length { get; set; }
}

/// <summary>
/// Ranks tab records against a query across name, server, database and SQL preview. A wrong order is never an
/// error — Enter just lands on a window the user did not mean — so the ranking is pinned by tests.
/// </summary>
public static class TabSearch
{
    public static IReadOnlyList<TabMatch> Match(IReadOnlyList<TabRecord> records, string query)
    {
        if (records == null || records.Count == 0) return Array.Empty<TabMatch>();

        bool empty = string.IsNullOrWhiteSpace(query);
        string q = empty ? null : query.Trim();
        var matches = new List<(int Rank, DateTime Edited, TabMatch Match)>();

        foreach (var record in records)
        {
            if (empty)
            {
                matches.Add((99, record.LastEditedUtc, new TabMatch { Record = record }));
                continue;
            }

            int rank = RankName(record.Name, q);
            // Server/database and SQL text are weaker than any name match.
            if (rank < 0 && Contains(record.Server, q)) rank = 40;
            if (rank < 0 && Contains(record.Database, q)) rank = 41;

            IReadOnlyList<TabMatchSpan> spans = Array.Empty<TabMatchSpan>();
            if (rank < 0 && Contains(record.TextPreview, q))
            {
                rank = 50;
                spans = Spans(record.TextPreview, q);
            }
            if (rank < 0) continue;

            matches.Add((rank, record.LastEditedUtc, new TabMatch { Record = record, MatchSpans = spans }));
        }

        return matches
            .OrderBy(m => m.Rank)
            .ThenByDescending(m => m.Edited)
            .Select(m => m.Match)
            .ToList();
    }

    private static int RankName(string name, string q)
    {
        if (string.IsNullOrEmpty(name)) return -1;
        if (string.Equals(name, q, StringComparison.OrdinalIgnoreCase)) return 0;
        if (name.StartsWith(q, StringComparison.OrdinalIgnoreCase)) return 10;
        if (name.IndexOf(q, StringComparison.OrdinalIgnoreCase) >= 0) return 20;
        return -1;
    }

    private static bool Contains(string text, string q) =>
        !string.IsNullOrEmpty(text) && text.IndexOf(q, StringComparison.OrdinalIgnoreCase) >= 0;

    private static IReadOnlyList<TabMatchSpan> Spans(string text, string q)
    {
        var result = new List<TabMatchSpan>();
        if (string.IsNullOrEmpty(text) || string.IsNullOrEmpty(q)) return result;
        int from = 0;
        while (true)
        {
            int at = text.IndexOf(q, from, StringComparison.OrdinalIgnoreCase);
            if (at < 0) break;
            result.Add(new TabMatchSpan { Start = at, Length = q.Length });
            from = at + q.Length;
        }
        return result;
    }
}
