using System;
using System.Collections.Generic;
using System.Linq;
using SQLExtended.Cache.Models;
using SQLExtended.IntelliSense;

namespace SQLExtended.QuickInfo;

/// <summary>
/// Resolves the identifier under the caret into a <see cref="QuickInfoModel"/> using metadata only — the
/// schema cache in production, a fake in tests. Never queries the server.
///
/// <para>Resolution order, mirroring what a reader expects to see at each position:</para>
/// <list type="number">
///   <item>A qualified reference (<c>alias.col</c>, <c>schema.table.col</c>, <c>db.schema.table.col</c>) →
///     the column of that table; if it does not name a column, <c>[db.][schema.]name</c> → the object.</item>
///   <item>A table alias in the current statement → <c>alias → schema.table</c> plus its columns (or the
///     local table/CTE it points at).</item>
///   <item>A local table or CTE by name (#temp, @tableVar, cte) → its columns.</item>
///   <item>A column of a table in scope → <c>table.column — type · NULL/NOT NULL · PK</c>; several matches
///     list each one instead of picking arbitrarily.</item>
///   <item>A real object by name (table, view, procedure, function, synonym) → type, row count, columns or
///     parameter signature, and the click target for "full schema".</item>
/// </list>
/// </summary>
internal static class QuickInfoResolver
{
    public const int MaxColumnsShown = 20;

    public static QuickInfoModel Resolve(
        string identifier,
        IReadOnlyList<string> qualifierParts,
        QuickInfoScope scope,
        IQuickInfoMetadata metadata,
        string database,
        string connectionString = null,
        Func<string, IQuickInfoMetadata> metadataForDatabase = null)
    {
        if (string.IsNullOrWhiteSpace(identifier) || metadata == null)
            return null;

        identifier = CleanIdentifier(identifier);
        if (identifier.Length == 0)
            return null;

        var tables = scope?.Tables ?? Array.Empty<AliasResolver.TableReference>();
        var locals = scope?.Locals ?? Array.Empty<LocalTableScanner.LocalTable>();

        // 1. Qualified reference: alias.col / table.col / schema.table.col / db.schema.table.col
        if (qualifierParts != null && qualifierParts.Count > 0)
        {
            var columnModel = TryResolveQualifiedColumn(identifier, qualifierParts, tables, locals, metadata, database, metadataForDatabase);
            if (columnModel != null)
                return columnModel;

            // Not a column: [server.][db.][schema.]identifier may name an object.
            if (qualifierParts.Count <= 3)
            {
                string db = qualifierParts.Count >= 2 ? qualifierParts[qualifierParts.Count - 2] : null;
                string schema = qualifierParts[qualifierParts.Count - 1];
                if (qualifierParts.Count == 3)
                {
                    // server.db.schema.name — the server is not part of the cache key
                    db = qualifierParts[1];
                    schema = qualifierParts[2];
                }
                var md = MetadataFor(db, database, metadata, metadataForDatabase);
                if (md != null)
                {
                    var obj = md.FindObject(string.IsNullOrEmpty(schema) ? null : schema, identifier);
                    if (obj != null)
                        return BuildObjectModel(md, obj, null, db ?? database, connectionString);
                }
            }
            return null;
        }

        // 2. Alias of the current statement
        foreach (var tr in tables)
        {
            if (string.IsNullOrEmpty(tr.Alias) || !string.Equals(tr.Alias, identifier, StringComparison.OrdinalIgnoreCase))
                continue;

            var localTarget = LocalTableScanner.Find(locals, tr.Table);
            if (localTarget != null)
                return BuildLocalModel(localTarget, identifier);

            var md = MetadataFor(tr.Database, database, metadata, metadataForDatabase);
            if (md != null)
            {
                var obj = md.FindObject(tr.Schema, tr.Table);
                if (obj != null)
                    return BuildObjectModel(md, obj, identifier, tr.Database ?? database, connectionString);
            }

            // Alias to a table the cache does not know: still say what it points at.
            string label = string.IsNullOrEmpty(tr.Schema) ? tr.Table : tr.Schema + "." + tr.Table;
            return new QuickInfoModel { Kind = QuickInfoKind.Alias, Title = identifier + " → " + label };
        }

        // 3. Local table or CTE by name
        var local = LocalTableScanner.Find(locals, identifier);
        if (local != null)
            return BuildLocalModel(local, null);

        // 4. Column of a table in scope
        var matches = FindColumnsInScope(identifier, tables, locals, metadata, database, metadataForDatabase);
        if (matches.Count == 1)
            return BuildColumnModel(matches[0].TableDisplay, matches[0].Column, matches[0].IsPrimaryKey);
        if (matches.Count > 1)
            return BuildMultiColumnModel(identifier, matches);

        // 5. Real object by name in the current database
        var found = metadata.FindObject(null, identifier);
        if (found != null)
            return BuildObjectModel(metadata, found, null, database, connectionString);

        return null;
    }

    // ---- Qualified column --------------------------------------------------------------------------------------

    private static QuickInfoModel TryResolveQualifiedColumn(
        string identifier,
        IReadOnlyList<string> parts,
        IReadOnlyList<AliasResolver.TableReference> tables,
        IReadOnlyList<LocalTableScanner.LocalTable> locals,
        IQuickInfoMetadata metadata,
        string database,
        Func<string, IQuickInfoMetadata> metadataForDatabase)
    {
        if (parts.Count == 1)
        {
            string prefix = CleanIdentifier(parts[0]);
            if (prefix.Length == 0)
                return null;

            // alias in scope
            var tr = tables.FirstOrDefault(t => !string.IsNullOrEmpty(t.Alias) &&
                                                string.Equals(t.Alias, prefix, StringComparison.OrdinalIgnoreCase));
            if (tr != null)
            {
                var local = LocalTableScanner.Find(locals, tr.Table);
                if (local != null)
                    return FindLocalColumn(local, prefix, identifier);

                var md = MetadataFor(tr.Database, database, metadata, metadataForDatabase);
                if (md == null)
                    return null;
                var obj = md.FindObject(tr.Schema, tr.Table);
                string schema = obj?.SchemaName ?? (string.IsNullOrEmpty(tr.Schema) ? "dbo" : tr.Schema);
                return FindMetadataColumn(md, schema, tr.Table, prefix, identifier);
            }

            // local table / CTE name
            var localByName = LocalTableScanner.Find(locals, prefix);
            if (localByName != null)
                return FindLocalColumn(localByName, prefix, identifier);

            // table/view/function name in the current database
            var tableObj = metadata.FindObject(null, prefix);
            if (tableObj != null && IsColumnBearing(tableObj.ObjectType))
                return FindMetadataColumn(metadata, tableObj.SchemaName, tableObj.ObjectName, prefix, identifier);

            return null;
        }

        if (parts.Count == 2)
        {
            string schema = string.IsNullOrEmpty(parts[0]) ? "dbo" : parts[0];
            string table = parts[1];
            return FindMetadataColumn(metadata, schema, table, schema + "." + table, identifier);
        }

        // [server.]db.schema.table.column — the last three qualifier parts are db, schema, table
        string db = parts[parts.Count - 3];
        string sch = string.IsNullOrEmpty(parts[parts.Count - 2]) ? "dbo" : parts[parts.Count - 2];
        string tbl = parts[parts.Count - 1];
        var targetMetadata = MetadataFor(db, database, metadata, metadataForDatabase);
        if (targetMetadata == null)
            return null;
        return FindMetadataColumn(targetMetadata, sch, tbl, sch + "." + tbl, identifier);
    }

    private static QuickInfoModel FindMetadataColumn(IQuickInfoMetadata metadata, string schema, string table, string tableDisplay, string identifier)
    {
        var columns = metadata.GetColumns(schema, table);
        var column = columns.FirstOrDefault(c => string.Equals(c.ColumnName, identifier, StringComparison.OrdinalIgnoreCase));
        if (column == null)
            return null;

        bool isPk = GetPrimaryKeyColumns(metadata, schema, table).Contains(column.ColumnName);
        return BuildColumnModel(tableDisplay, column, isPk);
    }

    private static QuickInfoModel FindLocalColumn(LocalTableScanner.LocalTable local, string tableDisplay, string identifier)
    {
        var column = local.Columns.FirstOrDefault(c => string.Equals(c.ColumnName, identifier, StringComparison.OrdinalIgnoreCase));
        return column == null ? null : BuildColumnModel(tableDisplay, column, false);
    }

    // ---- Columns in scope --------------------------------------------------------------------------------------

    private readonly struct ColumnMatch
    {
        public ColumnMatch(string tableDisplay, CachedColumn column, bool isPrimaryKey)
        {
            TableDisplay = tableDisplay;
            Column = column;
            IsPrimaryKey = isPrimaryKey;
        }

        public string TableDisplay { get; }
        public CachedColumn Column { get; }
        public bool IsPrimaryKey { get; }
    }

    private static List<ColumnMatch> FindColumnsInScope(
        string identifier,
        IReadOnlyList<AliasResolver.TableReference> tables,
        IReadOnlyList<LocalTableScanner.LocalTable> locals,
        IQuickInfoMetadata metadata,
        string database,
        Func<string, IQuickInfoMetadata> metadataForDatabase)
    {
        var matches = new List<ColumnMatch>();
        var seenTables = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

        foreach (var tr in tables)
        {
            string display = tr.Alias ?? tr.Table;
            var local = LocalTableScanner.Find(locals, tr.Table);
            if (local != null)
            {
                if (!seenTables.Add("L|" + local.Name))
                    continue;
                foreach (var c in local.Columns)
                    if (string.Equals(c.ColumnName, identifier, StringComparison.OrdinalIgnoreCase))
                        matches.Add(new ColumnMatch(display, c, false));
                continue;
            }

            var md = MetadataFor(tr.Database, database, metadata, metadataForDatabase);
            if (md == null)
                continue;
            var obj = md.FindObject(tr.Schema, tr.Table);
            string schema = obj?.SchemaName ?? (string.IsNullOrEmpty(tr.Schema) ? "dbo" : tr.Schema);
            if (!seenTables.Add("M|" + schema + "|" + tr.Table))
                continue;

            var columns = md.GetColumns(schema, tr.Table);
            if (columns.Count == 0)
                continue;
            HashSet<string> pk = null;
            foreach (var c in columns)
            {
                if (!string.Equals(c.ColumnName, identifier, StringComparison.OrdinalIgnoreCase))
                    continue;
                pk ??= GetPrimaryKeyColumns(md, schema, tr.Table);
                matches.Add(new ColumnMatch(display, c, pk.Contains(c.ColumnName)));
            }
        }

        return matches;
    }

    // ---- Model builders ----------------------------------------------------------------------------------------

    private static QuickInfoModel BuildObjectModel(
        IQuickInfoMetadata metadata,
        CachedObject obj,
        string alias,
        string database,
        string connectionString)
    {
        string display = obj.SchemaName + "." + obj.ObjectName;
        string type = (obj.ObjectType ?? "").Trim();

        var model = new QuickInfoModel
        {
            Kind = string.IsNullOrEmpty(alias) ? QuickInfoKind.Object : QuickInfoKind.Alias,
            Title = string.IsNullOrEmpty(alias) ? display : alias + " → " + display,
        };

        var subtitle = new List<string> { obj.ObjectTypeDisplay };
        if ((type == "U" || type == "V") && obj.RowCount > 0)
            subtitle.Add(obj.RowCount.ToString("N0") + " rows");
        if (!string.IsNullOrEmpty(database))
            subtitle.Add(database);
        model.Subtitle = string.Join(" · ", subtitle);

        if (type == "P" || type == "FN" || type == "IF" || type == "TF")
            model.Parameters = BuildParameters(metadata, obj.SchemaName, obj.ObjectName);
        else
            FillColumns(model, metadata, obj.SchemaName, obj.ObjectName);

        model.Object = new QuickInfoObjectTarget
        {
            ConnectionString = connectionString,
            Database = database,
            Schema = obj.SchemaName,
            Name = obj.ObjectName,
            ObjectType = obj.ObjectType,
            RowCount = obj.RowCount,
        };
        return model;
    }

    private static void FillColumns(QuickInfoModel model, IQuickInfoMetadata metadata, string schema, string table)
    {
        var columns = metadata.GetColumns(schema, table);
        if (columns.Count == 0)
            return;

        var pk = GetPrimaryKeyColumns(metadata, schema, table);
        int shown = Math.Min(columns.Count, MaxColumnsShown);
        var lines = new List<QuickInfoColumnLine>(shown);
        for (int i = 0; i < shown; i++)
        {
            var c = columns[i];
            lines.Add(new QuickInfoColumnLine
            {
                Name = c.ColumnName,
                DataType = c.DataType,
                IsNullable = c.IsNullable,
                IsPrimaryKey = pk.Contains(c.ColumnName),
                IsIdentity = c.IsIdentity,
                IsComputed = c.IsComputed,
            });
        }
        model.Columns = lines;
        model.TotalColumnCount = columns.Count;
    }

    private static IReadOnlyList<QuickInfoParameterLine> BuildParameters(IQuickInfoMetadata metadata, string schema, string name)
    {
        var parameters = metadata.GetParameters(schema, name);
        if (parameters.Count == 0)
            return Array.Empty<QuickInfoParameterLine>();

        return parameters
            .OrderBy(p => p.Ordinal)
            .Select(p => new QuickInfoParameterLine
            {
                Name = p.ParameterName,
                DataType = FormatParameterType(p),
                IsOutput = p.IsOutput,
                HasDefault = p.HasDefault,
            })
            .ToList();
    }

    private static QuickInfoModel BuildColumnModel(string tableDisplay, CachedColumn column, bool isPrimaryKey)
    {
        return new QuickInfoModel
        {
            Kind = QuickInfoKind.Column,
            Title = tableDisplay + "." + column.ColumnName,
            Subtitle = FormatColumnDetails(column, isPrimaryKey),
        };
    }

    private static QuickInfoModel BuildMultiColumnModel(string identifier, List<ColumnMatch> matches)
    {
        var lines = matches.Select(m => new QuickInfoColumnLine
        {
            Name = m.TableDisplay + "." + m.Column.ColumnName,
            DataType = m.Column.DataType,
            IsNullable = m.Column.IsNullable,
            IsPrimaryKey = m.IsPrimaryKey,
            IsIdentity = m.Column.IsIdentity,
            IsComputed = m.Column.IsComputed,
        }).ToList();

        return new QuickInfoModel
        {
            Kind = QuickInfoKind.Column,
            Title = identifier,
            Subtitle = $"{lines.Count} columns match",
            Columns = lines,
            TotalColumnCount = lines.Count,
        };
    }

    private static QuickInfoModel BuildLocalModel(LocalTableScanner.LocalTable local, string alias)
    {
        string kind = local.IsCte ? "CTE"
                    : local.IsTableVariable ? "table variable"
                    : local.IsGlobal ? "global temp table"
                    : "temp table";

        var model = new QuickInfoModel
        {
            Kind = local.IsCte ? QuickInfoKind.Cte : QuickInfoKind.LocalTable,
            Title = string.IsNullOrEmpty(alias) ? local.Name : alias + " → " + local.Name,
            Subtitle = kind,
        };

        int shown = Math.Min(local.Columns.Count, MaxColumnsShown);
        var lines = new List<QuickInfoColumnLine>(shown);
        for (int i = 0; i < shown; i++)
        {
            var c = local.Columns[i];
            lines.Add(new QuickInfoColumnLine
            {
                Name = c.ColumnName,
                DataType = c.DataType,
                IsNullable = c.IsNullable,
                IsIdentity = c.IsIdentity,
                IsComputed = c.IsComputed,
            });
        }
        model.Columns = lines;
        model.TotalColumnCount = local.Columns.Count;
        return model;
    }

    // ---- Helpers -----------------------------------------------------------------------------------------------

    private static string FormatColumnDetails(CachedColumn column, bool isPrimaryKey)
    {
        var parts = new List<string>();
        if (!string.IsNullOrEmpty(column.DataType) && column.DataType != "(derived)")
            parts.Add(column.DataType);
        parts.Add(column.IsNullable ? "NULL" : "NOT NULL");
        if (isPrimaryKey) parts.Add("PK");
        if (column.IsIdentity) parts.Add("IDENTITY");
        if (column.IsComputed) parts.Add("COMPUTED");
        return string.Join(" · ", parts);
    }

    private static string FormatParameterType(CachedParameter p)
    {
        string type = p.DataType ?? "";
        switch (type.ToLowerInvariant())
        {
            case "varchar":
            case "nvarchar":
            case "char":
            case "nchar":
            case "binary":
            case "varbinary":
                string len = p.MaxLength == -1
                    ? "MAX"
                    : (type.StartsWith("n", StringComparison.OrdinalIgnoreCase) ? (p.MaxLength / 2).ToString() : p.MaxLength.ToString());
                return $"{type}({len})";
            default:
                return type;
        }
    }

    private static HashSet<string> GetPrimaryKeyColumns(IQuickInfoMetadata metadata, string schema, string table)
    {
        var pk = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        foreach (var index in metadata.GetIndexes(schema, table))
        {
            if (!index.IsPrimaryKey)
                continue;
            foreach (var name in index.KeyColumnNames())
                pk.Add(name);
        }
        return pk;
    }

    private static IQuickInfoMetadata MetadataFor(
        string db,
        string currentDatabase,
        IQuickInfoMetadata current,
        Func<string, IQuickInfoMetadata> metadataForDatabase)
    {
        if (string.IsNullOrEmpty(db) || string.Equals(db, currentDatabase, StringComparison.OrdinalIgnoreCase))
            return current;
        return metadataForDatabase?.Invoke(db);
    }

    private static bool IsColumnBearing(string objectType)
    {
        string type = (objectType ?? "").Trim();
        return type == "U" || type == "V" || type == "IF" || type == "TF";
    }

    private static string CleanIdentifier(string raw)
    {
        if (string.IsNullOrEmpty(raw))
            return "";
        string s = raw.Trim();
        if (s.Length >= 2 && s[0] == '[' && s[s.Length - 1] == ']')
            s = s.Substring(1, s.Length - 2).Replace("]]", "]");
        return s.Trim();
    }
}
