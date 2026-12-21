using System;
using System.Collections.Generic;
using System.Globalization;

namespace SQLExtended.ResultsGrid.Aggregates;

/// <summary>
/// What a column's selected values turned out to be. Decided by the values themselves, not by the SQL
/// type — the grid only ever hands us rendered text (see <see cref="GridAggregateAccumulator"/>).
/// </summary>
internal enum GridValueKind
{
    /// <summary>Nothing but NULLs and blanks — no type to infer, so no Sum/Min/Max is offered.</summary>
    Empty,
    Numeric,
    DateTime,
    Text
}
