using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace SQLExtended.SchemaCompare.Engine;

public static class SchemaComparer
{
    /// <summary>
    /// Matches the two sides by object type and name (case-insensitive) and compares each pair's normalised text.
    /// Normalisation runs in parallel; it is the expensive part on a big database.
    /// </summary>
    public static List<CompareItem> Compare(SchemaSet left, SchemaSet right, CompareOptions options, CancellationToken ct = default)
    {
        var keys = left.Objects.Keys.Union(right.Objects.Keys).ToList();
        var items = new CompareItem[keys.Count];

        Parallel.For(0, keys.Count, new ParallelOptions { CancellationToken = ct }, i =>
        {
            left.Objects.TryGetValue(keys[i], out var l);
            right.Objects.TryGetValue(keys[i], out var r);
            if ((l != null && options.Excludes(l)) || (r != null && options.Excludes(r))) return;

            var any = l ?? r;
            var item = new CompareItem { Type = any.Type, Schema = any.Schema, Name = any.Name, Left = l, Right = r };
            item.LeftText = l == null ? "" : Normalizer.Normalize(l, options);
            item.RightText = r == null ? "" : options.MapRightNames(Normalizer.Normalize(r, options));

            if (l == null) item.Status = CompareStatus.RightOnly;
            else if (r == null) item.Status = CompareStatus.LeftOnly;
            else item.Status = LineDiff.AreEqual(item.LeftText, item.RightText, options.IgnoreCase, options.IgnoreWhitespace) ? CompareStatus.Identical : CompareStatus.Different;

            items[i] = item;
        });

        return items.Where(i => i != null).OrderBy(i => i.Type).ThenBy(i => i.Schema, StringComparer.OrdinalIgnoreCase).ThenBy(i => i.Name, StringComparer.OrdinalIgnoreCase).ToList();
    }
}
