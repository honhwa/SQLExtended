using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;

namespace SQLExtended.Qualify;

/// <summary>
/// What the column picker (GitHub issue #24) knows, free of WPF so the tests link it: the rows, the filter, the order
/// columns were ticked in, and the list handed back to <see cref="ColumnQualifier.ExpandStar"/>.
///
/// <para>Ticks are numbered as they happen, through <see cref="ColumnPickerItem.Ticked"/>, so a checkbox clicked with
/// the mouse and a row ticked with Space go through the same path. Unticking a column and ticking it again moves it to
/// the end, which is what "the order I ticked them" means to someone fixing a choice.</para>
/// </summary>
internal sealed class ColumnPickerModel
{
    public ColumnPickerModel(IReadOnlyList<StarColumn> columns)
    {
        // Two tables can share a name (a self-join) but never an alias, so the heading carries both.
        Items = columns.Select(c => new ColumnPickerItem(c, Heading(c))).ToList();
        foreach (var item in Items)
            item.Ticked += OnTicked;
        Visible = Items;
    }

    public IReadOnlyList<ColumnPickerItem> Items { get; }

    /// <summary>The rows the filter leaves, in list order.</summary>
    public IReadOnlyList<ColumnPickerItem> Visible { get; private set; }

    public int CheckedCount => Items.Count(i => i.IsChecked);

    internal static string Heading(StarColumn c) =>
        string.IsNullOrEmpty(c.Alias) || string.Equals(c.Table, c.Alias, StringComparison.OrdinalIgnoreCase) ? c.Table : $"{c.Table} ({c.Alias})";

    // Renumbered on every change so the badge beside each ticked row reads 1, 2, 3 — its place in the insert — with no
    // gaps left by a column ticked and then unticked.
    private void OnTicked(ColumnPickerItem item)
    {
        item.TickOrder = item.IsChecked ? int.MaxValue : 0;
        int n = 0;
        foreach (var ticked in Items.Where(i => i.IsChecked).OrderBy(i => i.TickOrder).ToList())
            ticked.TickOrder = ++n;
    }

    /// <summary>
    /// Narrows the list to the columns whose name contains every space-separated word of <paramref name="query"/>, or
    /// whose <c>alias.column</c> does — so <c>p.Na</c> finds Person's columns only. Ticked columns stay ticked when
    /// filtered out; the filter only decides what is shown.
    /// </summary>
    public IReadOnlyList<ColumnPickerItem> Filter(string query)
    {
        var words = (query ?? "").Split(new[] { ' ', '\t' }, StringSplitOptions.RemoveEmptyEntries);
        Visible = words.Length == 0 ? Items : Items.Where(i => words.All(w => Matches(i, w))).ToList();
        return Visible;
    }

    private static bool Matches(ColumnPickerItem item, string word)
    {
        if (item.Name.IndexOf(word, StringComparison.OrdinalIgnoreCase) >= 0)
            return true;
        int dot = word.IndexOf('.');
        return dot > 0 && string.Equals(item.Column.Alias, word.Substring(0, dot), StringComparison.OrdinalIgnoreCase)
            && item.Name.IndexOf(word.Substring(dot + 1), StringComparison.OrdinalIgnoreCase) >= 0;
    }

    /// <summary>Ticks every shown column not already ticked, top to bottom — so after Select All the order is the
    /// list's, with anything ticked before it still first.</summary>
    public void SelectAllVisible()
    {
        foreach (var item in Visible)
            item.IsChecked = true;
    }

    /// <summary>Unticks every shown column. A ticked column hidden by the filter stays ticked.</summary>
    public void DeselectAllVisible()
    {
        foreach (var item in Visible)
            item.IsChecked = false;
    }

    /// <summary>
    /// The columns to insert: the ticked ones, in tick order or the tables' own order. With nothing ticked, the
    /// <paramref name="highlighted"/> row alone — Enter on a row means that row, as it does in a completion list.
    /// Empty when there is neither.
    /// </summary>
    public IReadOnlyList<StarColumn> Result(bool tableOrder, ColumnPickerItem highlighted = null)
    {
        var ticked = Items.Where(i => i.IsChecked).ToList();
        if (ticked.Count == 0)
            return highlighted == null ? Array.Empty<StarColumn>() : new[] { highlighted.Column };

        // Items is already in FROM order, then declared order, and OrderBy is stable.
        return (tableOrder ? ticked : ticked.OrderBy(i => i.TickOrder).ToList()).Select(i => i.Column).ToList();
    }
}
