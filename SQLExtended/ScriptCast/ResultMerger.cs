using System;
using System.Collections.Generic;
using System.Linq;

namespace SQLExtended.ScriptCast;

/// <summary>
/// Merges per-database result sets into one grid per result set (issue #13): result set N of every database goes
/// together, in target order, as long as its columns match. The shape most databases returned is the main grid
/// (ties go to the one listed first); each other shape gets its own grid, flagged. Pure; linked into the tests.
/// </summary>
internal static class ResultMerger
{
    public static List<MergedResultSet> Merge(IReadOnlyList<DatabaseResults> databases)
    {
        var merged = new List<MergedResultSet>();
        int maxOrdinal = databases.Count == 0 ? 0 : databases.Max(d => d.ResultSets.Count);

        for (int ordinal = 0; ordinal < maxOrdinal; ordinal++)
        {
            // Shapes in first-seen order, each with the databases that returned it.
            var groups = new List<(string Shape, List<(DatabaseResults Db, ResultSetCapture Set)> Members)>();
            foreach (var db in databases)
            {
                var set = db.ResultSets.FirstOrDefault(s => s.Ordinal == ordinal);
                if (set == null) continue;

                string shape = set.Shape;
                int index = groups.FindIndex(g => g.Shape == shape);
                if (index < 0) groups.Add((shape, new List<(DatabaseResults, ResultSetCapture)> { (db, set) }));
                else groups[index].Members.Add((db, set));
            }

            if (groups.Count == 0) continue;

            int main = 0;
            for (int g = 1; g < groups.Count; g++)
                if (groups[g].Members.Count > groups[main].Members.Count) main = g;

            merged.Add(Build(ordinal, groups[main].Members, mismatched: false));
            for (int g = 0; g < groups.Count; g++)
                if (g != main) merged.Add(Build(ordinal, groups[g].Members, mismatched: true));
        }

        return merged;
    }

    private static MergedResultSet Build(int ordinal, List<(DatabaseResults Db, ResultSetCapture Set)> members, bool mismatched)
    {
        var result = new MergedResultSet { Ordinal = ordinal, Columns = members[0].Set.Columns, Mismatched = mismatched };
        foreach (var (db, set) in members)
        {
            result.Sources.Add($"{db.Server} / {db.Database}");
            foreach (var row in set.Rows) result.Rows.Add(new MergedRow(db.Server, db.Database, row));
        }
        return result;
    }
}
