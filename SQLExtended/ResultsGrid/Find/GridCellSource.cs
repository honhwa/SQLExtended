using System;

namespace SQLExtended.ResultsGrid.Find;

/// <summary>A cell, addressed the way the rest of this namespace addresses cells.</summary>
internal readonly struct GridCellPosition : IEquatable<GridCellPosition>
{
    public GridCellPosition(long row, int column)
    {
        Row = row;
        Column = column;
    }

    public long Row { get; }

    /// <summary>
    /// <b>0-based data column.</b> Storage indexes — where column 0 is the grid's row-number column and data
    /// starts at 1 — are converted at the two edges that touch the grid (<see cref="GridStorageCellSource"/>
    /// on the way in, <see cref="GridFindHighlighter"/> and the controller's selection call on the way out).
    /// Nothing between them knows the offset exists, which is what keeps it from being applied twice or not
    /// at all — a mistake that reads as the search quietly matching the neighbouring column.
    /// </summary>
    public int Column { get; }

    public bool Equals(GridCellPosition other) => Row == other.Row && Column == other.Column;

    public override bool Equals(object obj) => obj is GridCellPosition other && Equals(other);

    public override int GetHashCode() => unchecked((Row.GetHashCode() * 397) ^ Column);

    public override string ToString() => $"r{Row}c{Column}";
}
