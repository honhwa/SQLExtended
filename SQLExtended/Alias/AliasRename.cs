using System;
using System.Collections.Generic;
using System.Linq;

namespace SQLExtended.Alias;

/// <summary>A minimal edit over the original SQL text: replace <c>Length</c> chars at <c>Start</c>.</summary>
public struct AliasTextEdit
{
    public int Start { get; set; }
    public int Length { get; set; }
    public string NewText { get; set; }
}

/// <summary>Why a rename was refused.</summary>
public enum AliasRenameReject { None, NotAnAlias, Malformed, Taken, WouldCapture }

/// <summary>The checked plan: either a set of edits, or the reason it was refused.</summary>
public sealed class AliasRenameResult
{
    public bool Ok { get; set; }
    public IReadOnlyList<AliasTextEdit> Edits { get; set; } = Array.Empty<AliasTextEdit>();
    public AliasRenameReject Reason { get; set; }
}

/// <summary>
/// Plans a scope-safe table-alias rename. The declaration and every reference bound to it are replaced;
/// names that are taken in the same scope, malformed, or that would capture a different binding are refused.
/// </summary>
public static class AliasRename
{
    /// <param name="sql">The script the spans in <paramref name="binding"/> were measured against.</param>
    /// <param name="binding">The binding under the caret (from <see cref="AliasScopeAnalyzer.Analyze"/>).</param>
    /// <param name="all">All bindings in the script (from <see cref="AliasScopeAnalyzer.AnalyzeAll"/>).</param>
    /// <param name="newName">The replacement alias.</param>
    public static AliasRenameResult Plan(string sql, AliasBinding binding, IReadOnlyList<AliasBinding> all, string newName)
    {
        if (binding == null || binding.Declaration == null)
            return Reject(AliasRenameReject.NotAnAlias);

        if (!IsValidName(newName))
            return Reject(AliasRenameReject.Malformed);

        // Same-scope declarations (tables, CTEs and other aliases) cannot be reused. A case-only
        // rename of the binding itself is fine, so exclude its own declaration span.
        if (binding.Scope != null &&
            binding.Scope.Declarations.Any(d =>
                d.Start != binding.Declaration.Start &&
                string.Equals(d.Name, newName, StringComparison.OrdinalIgnoreCase)))
            return Reject(AliasRenameReject.Taken);

        // A name declared only inside a nested scope is not "taken" here, but renaming to it makes an
        // outer reference silently bind to a different table once read in that scope — refuse it.
        if (binding.Scope != null && WouldCapture(binding.Scope, all, binding, newName))
            return Reject(AliasRenameReject.WouldCapture);

        var edits = new List<AliasTextEdit>
        {
            new AliasTextEdit { Start = binding.Declaration.Start, Length = binding.Declaration.Length, NewText = newName }
        };
        foreach (var reference in binding.References)
            edits.Add(new AliasTextEdit { Start = reference.Start, Length = reference.Length, NewText = newName });

        return new AliasRenameResult
        {
            Ok = true,
            Edits = edits.OrderBy(e => e.Start).ToArray(),
            Reason = AliasRenameReject.None
        };
    }

    private static bool WouldCapture(ScopeNode declaredScope, IReadOnlyList<AliasBinding> all, AliasBinding self, string newName)
    {
        if (all == null) return false;
        foreach (var candidate in all)
        {
            if (candidate == self || candidate.Scope == null || candidate.Declaration == null) continue;
            if (candidate.Declaration.Start == self.Declaration.Start) continue;
            if (!string.Equals(candidate.Name, newName, StringComparison.OrdinalIgnoreCase)) continue;
            // The other declaration lives in a scope nested inside ours. Renaming to its name makes
            // an outer reference silently bind to a different table in that nested scope.
            if (declaredScope.Contains(candidate.Scope)) return true;
        }
        return false;
    }

    private static AliasRenameResult Reject(AliasRenameReject reason) =>
        new AliasRenameResult { Ok = false, Reason = reason };

    private static bool IsValidName(string name)
    {
        if (string.IsNullOrWhiteSpace(name)) return false;
        if (Reserved.Contains(name)) return false;

        if (name[0] == '[')
            return name.Length >= 3 && name[name.Length - 1] == ']' && name.IndexOf('[', 1) < 0;

        if (!char.IsLetter(name[0]) && name[0] != '_' && name[0] != '@' && name[0] != '#')
            return false;
        for (int i = 1; i < name.Length; i++)
        {
            char c = name[i];
            if (!char.IsLetterOrDigit(c) && c != '_' && c != '@' && c != '#' && c != '$')
                return false;
        }
        return true;
    }

    private static readonly HashSet<string> Reserved = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
    {
        "SELECT", "FROM", "WHERE", "JOIN", "INNER", "LEFT", "RIGHT", "FULL", "OUTER", "CROSS", "ON",
        "AS", "AND", "OR", "NOT", "IN", "IS", "NULL", "LIKE", "BETWEEN", "EXISTS", "CASE", "WHEN",
        "THEN", "ELSE", "END", "GROUP", "BY", "HAVING", "ORDER", "UNION", "ALL", "DISTINCT", "TOP",
        "INSERT", "UPDATE", "DELETE", "MERGE", "INTO", "VALUES", "SET", "WITH", "DECLARE", "EXEC",
        "EXECUTE", "BEGIN", "RETURN", "IF", "WHILE", "GO", "CREATE", "ALTER", "DROP", "TABLE", "VIEW",
        "PROCEDURE", "PRIMARY", "KEY", "FOREIGN", "REFERENCES", "INDEX", "TRUNCATE", "GRANT", "REVOKE",
        "DENY", "PIVOT", "UNPIVOT", "TABLESAMPLE", "NOLOCK", "OVER", "PARTITION", "CAST", "CONVERT"
    };
}
