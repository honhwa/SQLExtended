namespace SQLExtended.Cache.Models;

internal sealed class SearchResult
{
    public string SchemaName { get; set; }
    public string ObjectName { get; set; }
    public string ObjectType { get; set; }

    /// <summary>Where the match was found: ObjectName, ColumnName, or Definition.</summary>
    public string MatchLocation { get; set; }

    /// <summary>The specific matched text (column name, or definition snippet).</summary>
    public string MatchDetail { get; set; }

    /// <summary>On a column match, the type of the table or view the column belongs to (U, V, …); null if unknown.</summary>
    public string ParentObjectType { get; set; }

    /// <summary>
    /// The two-part name SchemaQueryService needs. The database is already on the connection string and must
    /// never be folded into this name: EditorHelper.ParseObjectName splits on dots, and a database attached
    /// from a file such as <c>C:\Data\WMS.MDF</c> would otherwise be read as schema <c>MDF</c>.
    /// </summary>
    public string SchemaQualifiedObjectName =>
        string.IsNullOrWhiteSpace(SchemaName) ? ObjectName : $"{SchemaName}.{ObjectName}";
}
