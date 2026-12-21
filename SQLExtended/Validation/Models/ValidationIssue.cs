namespace SQLExtended.Validation.Models;

/// <summary>
/// One row in the Schema Validation grid: a reference made by a module and the verdict on its target.
/// </summary>
internal sealed class ValidationIssue
{
    /// <summary>The database that holds the referencing module.</summary>
    public string DatabaseName { get; set; }

    public string ReferencingType { get; set; }
    public string ReferencingSchema { get; set; }
    public string ReferencingName { get; set; }

    public ReferenceKind Kind { get; set; }

    public string ReferencedServer { get; set; }
    public string ReferencedDatabase { get; set; }
    public string ReferencedSchema { get; set; }
    public string ReferencedEntity { get; set; }

    public IssueSeverity Severity { get; set; }

    /// <summary>Human-readable description of the verdict.</summary>
    public string Issue { get; set; }

    // Connection context for grid actions (open in schema viewer). Not used by the classifier.
    public string ConnectionString { get; set; }
    public string ConnectionKey { get; set; }

    // --- Display helpers (bound by the grid) ---

    public string SeverityText => Severity == IssueSeverity.Error ? "Error" : "Info";

    public string ReferencingTypeLabel => ReferencingType?.Trim() switch
    {
        "V" => "View",
        "P" => "Procedure",
        "FN" => "Scalar Function",
        "IF" => "Inline Function",
        "TF" => "Table Function",
        "TR" => "Trigger",
        _ => ReferencingType
    };

    public string KindLabel => Kind switch
    {
        ReferenceKind.Local => "Local",
        ReferenceKind.CrossDatabase => "Cross-database",
        ReferenceKind.LinkedServer => "Linked server",
        _ => ""
    };

    public string ReferencingDisplay => $"[{ReferencingSchema}].[{ReferencingName}]";

    /// <summary>Fully qualified referenced name, using only the parts that are present.</summary>
    public string ReferencedDisplay
    {
        get
        {
            var parts = new System.Collections.Generic.List<string>(4);
            if (!string.IsNullOrEmpty(ReferencedServer)) parts.Add($"[{ReferencedServer}]");
            if (!string.IsNullOrEmpty(ReferencedDatabase)) parts.Add($"[{ReferencedDatabase}]");
            if (!string.IsNullOrEmpty(ReferencedSchema)) parts.Add($"[{ReferencedSchema}]");
            if (!string.IsNullOrEmpty(ReferencedEntity)) parts.Add($"[{ReferencedEntity}]");
            return string.Join(".", parts);
        }
    }
}
