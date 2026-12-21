using System;
using System.Collections.Generic;

namespace SQLExtended.QuickInfo;

/// <summary>What a hover tooltip is describing.</summary>
internal enum QuickInfoKind
{
    /// <summary>A real database object (table, view, procedure, function…).</summary>
    Object,
    /// <summary>A table alias in the current statement.</summary>
    Alias,
    /// <summary>A column of a table in scope, or a qualified column reference.</summary>
    Column,
    /// <summary>A #temp table or @table variable defined in the current script.</summary>
    LocalTable,
    /// <summary>A CTE defined in the current statement.</summary>
    Cte,
}

/// <summary>One column line shown under a table/alias/CTE/local-table tooltip, or one match in a multi-column tooltip.</summary>
internal sealed class QuickInfoColumnLine
{
    public string Name { get; set; }
    public string DataType { get; set; }
    public bool IsNullable { get; set; }
    public bool IsPrimaryKey { get; set; }
    public bool IsIdentity { get; set; }
    public bool IsComputed { get; set; }
}

/// <summary>One parameter line shown under a procedure/function tooltip.</summary>
internal sealed class QuickInfoParameterLine
{
    public string Name { get; set; }
    public string DataType { get; set; }
    public bool IsOutput { get; set; }
    public bool HasDefault { get; set; }
}

/// <summary>What "Click for full schema" opens — present only when the hovered name is a real database object.</summary>
internal sealed class QuickInfoObjectTarget
{
    public string ConnectionString { get; set; }
    public string Database { get; set; }
    public string Schema { get; set; }
    public string Name { get; set; }
    public string ObjectType { get; set; }
    public long RowCount { get; set; }
}

/// <summary>
/// The structured content of a QuickInfo tooltip. Built by <see cref="QuickInfoResolver"/> from cached
/// metadata only (never queries the server), rendered into WPF by <c>SchemaQuickInfoSource</c>.
/// </summary>
internal sealed class QuickInfoModel
{
    public QuickInfoKind Kind { get; set; }

    /// <summary>Heading, e.g. "o → dbo.Orders", "dbo.Orders", "o.OrderId", "#temp", "cte".</summary>
    public string Title { get; set; }

    /// <summary>Second line: object type/row count/database, or column type and flags.</summary>
    public string Subtitle { get; set; }

    /// <summary>Columns of a table/alias/CTE/local table (capped), or the matching columns of an ambiguous column.</summary>
    public IReadOnlyList<QuickInfoColumnLine> Columns { get; set; } = Array.Empty<QuickInfoColumnLine>();

    /// <summary>Total columns known before the display cap; greater than <see cref="Columns"/>.Count means "+N more".</summary>
    public int TotalColumnCount { get; set; }

    /// <summary>Parameters of a procedure/function.</summary>
    public IReadOnlyList<QuickInfoParameterLine> Parameters { get; set; } = Array.Empty<QuickInfoParameterLine>();

    /// <summary>Click target for a real database object; null for aliases, columns, CTEs and local tables.</summary>
    public QuickInfoObjectTarget Object { get; set; }
}
