using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace SQLExtended.Crud;

public enum CrudKind { Select, Insert, Update, Delete }

/// <summary>A column as the generator needs it, adapted from the schema cache by the command layer.</summary>
public sealed class CrudColumn
{
    public string Name { get; set; }
    public string DataType { get; set; }
    public bool Identity { get; set; }
    public bool Computed { get; set; }
    public bool RowVersion { get; set; }
    public bool Nullable { get; set; }
}

/// <summary>A table and its key. Primary-key column names are unbracketed.</summary>
public sealed class CrudTable
{
    public string Schema { get; set; }
    public string Name { get; set; }
    public List<CrudColumn> Columns { get; set; } = new();
    public List<string> PrimaryKey { get; set; } = new();
}

/// <summary>Generation options. Templates are raw procedure bodies with placeholders.</summary>
public sealed class CrudOptions
{
    public bool CreateOrAlter { get; set; }

    /// <summary>
    /// Placeholders: {Table}, {Columns}, {KeyWhere}, {SetList}, {Values}, {ParamList}. A custom template
    /// replaces the default body for that kind; {Table} is always substituted.
    /// </summary>
    public Dictionary<CrudKind, string> Templates { get; } = new();
}

public sealed class CrudProcedure
{
    public CrudKind Kind { get; set; }
    public string Name { get; set; }
    public string Sql { get; set; }
}

public sealed class CrudResult
{
    public IReadOnlyList<CrudProcedure> Procedures { get; set; }
    public string CombinedScript { get; set; }
}

/// <summary>
/// Generates select/insert/update/delete procedures from a table's shape. Free of the cache, editor and shell
/// so the tests can link it: every mistake here is a script that pastes and runs while changing the wrong rows.
/// The dangerous case is a table without a primary key — UPDATE/DELETE get <c>WHERE 1 = 0</c> so they cannot
/// touch the whole table until the author writes a real predicate.
/// </summary>
public static class CrudGenerator
{
    private static readonly CrudKind[] Kinds = { CrudKind.Select, CrudKind.Insert, CrudKind.Update, CrudKind.Delete };

    public static CrudResult Generate(CrudTable table, CrudOptions options)
    {
        options ??= new CrudOptions();
        if (table == null) throw new ArgumentNullException(nameof(table));

        string qualified = Qualify(table.Schema, table.Name);
        var keyColumns = table.PrimaryKey.Where(k => table.Columns.Any(c => Equals(c.Name, k))).ToList();
        var dataColumns = table.Columns.Where(c => !c.Identity && !c.Computed && !c.RowVersion).ToList();
        var insertColumns = dataColumns.Where(c => !IsKey(c, keyColumns)).ToList();

        string columns = string.Join(", ", table.Columns.Select(c => Bracket(c.Name)));
        string paramList = string.Join(", ", table.Columns.Select(c => "@" + c.Name));
        string values = string.Join(", ", table.Columns.Select(c => "@" + c.Name));
        string insertColumnsCsv = string.Join(", ", insertColumns.Select(c => Bracket(c.Name)));
        string insertValues = string.Join(", ", insertColumns.Select(c => "@" + c.Name));
        string setList = string.Join(", ", dataColumns.Where(c => !IsKey(c, keyColumns)).Select(c => Bracket(c.Name) + " = @" + c.Name));
        string keyWhere = Where(keyColumns, table.Columns, "@");
        string selectParams = string.Join(", ", keyColumns.Select(c => "@" + c + " " + SqlType(table.Columns.First(x => Equals(x.Name, c)))));

        var procedures = new List<CrudProcedure>();
        foreach (var kind in Kinds)
        {
            string name = ProcedureName(table.Name, kind);
            string body = BuildBody(kind, table, qualified, options, new Dictionary<string, string>
            {
                ["{Table}"] = qualified,
                ["{Columns}"] = columns,
                ["{KeyWhere}"] = keyWhere,
                ["{SetList}"] = setList,
                ["{Values}"] = values,
                ["{InsertColumns}"] = insertColumnsCsv,
                ["{InsertValues}"] = insertValues,
                ["{ParamList}"] = paramList,
                ["{KeyParams}"] = selectParams
            });
            procedures.Add(new CrudProcedure { Kind = kind, Name = name, Sql = WrapProcedure(name, body, options.CreateOrAlter) });
        }

        return new CrudResult
        {
            Procedures = procedures,
            CombinedScript = string.Join("\r\nGO\r\n\r\n", procedures.Select(p => p.Sql))
        };
    }

    private static string BuildBody(CrudKind kind, CrudTable table, string qualified, CrudOptions options, Dictionary<string, string> subs)
    {
        if (options.Templates.TryGetValue(kind, out var template) && !string.IsNullOrWhiteSpace(template))
        {
            foreach (var kv in subs) template = template.Replace(kv.Key, kv.Value);
            return template;
        }

        string keyWhere = subs["{KeyWhere}"];
        switch (kind)
        {
            case CrudKind.Select:
                return $"SELECT {subs["{Columns}"]}\r\nFROM {qualified}\r\nWHERE {keyWhere};";
            case CrudKind.Insert:
                return $"INSERT INTO {qualified} ({subs["{InsertColumns}"]})\r\nVALUES ({subs["{InsertValues}"]});";
            case CrudKind.Update:
                return $"UPDATE {qualified}\r\nSET {subs["{SetList}"]}\r\nWHERE {keyWhere};";
            case CrudKind.Delete:
                return $"DELETE FROM {qualified}\r\nWHERE {keyWhere};";
            default:
                throw new ArgumentOutOfRangeException(nameof(kind));
        }
    }

    private static string Where(List<string> keys, List<CrudColumn> columns, string paramPrefix)
    {
        if (keys.Count == 0) return "1 = 0";
        return string.Join(" AND ", keys.Select(k => Bracket(k) + " = " + paramPrefix + k));
    }

    private static string WrapProcedure(string name, string body, bool createOrAlter)
    {
        string create = createOrAlter ? "CREATE OR ALTER PROCEDURE" : "CREATE PROCEDURE";
        return $"{create} [dbo].{Bracket(name)}\r\nAS\r\nBEGIN\r\n    {body.Replace("\r\n", "\r\n    ")}\r\nEND";
    }

    private static string ProcedureName(string table, CrudKind kind)
    {
        string suffix = kind switch
        {
            CrudKind.Select => "Get",
            CrudKind.Insert => "Insert",
            CrudKind.Update => "Update",
            CrudKind.Delete => "Delete",
            _ => kind.ToString()
        };
        return $"usp_{suffix}_{table}";
    }

    private static string Qualify(string schema, string name) =>
        Bracket(string.IsNullOrEmpty(schema) ? "dbo" : schema) + "." + Bracket(name);

    private static string Bracket(string name) => "[" + (name ?? string.Empty).Replace("]", "]]") + "]";

    private static bool IsKey(CrudColumn column, List<string> keys) =>
        keys.Any(k => Equals(k, column.Name));

    private static string SqlType(CrudColumn column) => "sql_variant";

    private static bool Equals(string a, string b) =>
        string.Equals(a, b, StringComparison.OrdinalIgnoreCase);
}
