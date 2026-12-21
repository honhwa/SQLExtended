using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using Microsoft.SqlServer.TransactSql.ScriptDom;

namespace SQLExtended.Export;

/// <summary>
/// The statements the SQLExtended layout writes itself rather than asking SMO for. Free of SMO and I/O so the tests can pin
/// them. Every one has to come out the same from the same catalog, or a quiet night commits: the rows are sorted here, never
/// left in the order the server returned them.
/// </summary>
internal static class ExportStatements
{
    // Keys that tie a permission or a membership to the file it goes in.
    public static string ObjectKey(string schema, string name) => "OBJECT|" + schema + "|" + name;
    public static string TypeKey(string schema, string name) => "TYPE|" + schema + "|" + name;
    public static string SchemaKey(string name) => "SCHEMA|" + name;
    public static string PrincipalKey(string name) => "PRINCIPAL|" + name;
    public static string AssemblyKey(string name) => "ASSEMBLY|" + name;

    /// <summary>The file a permission belongs in: the object it is on, or for a database-wide one, the principal it is granted to.</summary>
    public static string KeyFor(PermissionRow row) => row.Class switch
    {
        0 => PrincipalKey(row.Grantee),
        1 => ObjectKey(row.Schema, row.Name),
        3 => SchemaKey(row.Name),
        4 => PrincipalKey(row.Name),
        5 => AssemblyKey(row.Name),
        6 => TypeKey(row.Schema, row.Name),
        _ => null,
    };

    /// <summary>The statement for one permission row, or null for a class this export doesn't write.</summary>
    public static string Statement(PermissionRow row)
    {
        string on = row.Class switch
        {
            0 => "",
            1 => " ON " + Quote(row.Schema) + "." + Quote(row.Name) + (string.IsNullOrEmpty(row.Column) ? "" : " (" + Quote(row.Column) + ")"),
            3 => " ON SCHEMA::" + Quote(row.Name),
            4 => " ON " + (string.IsNullOrEmpty(row.PrincipalKind) ? "USER" : row.PrincipalKind) + "::" + Quote(row.Name),
            5 => " ON ASSEMBLY::" + Quote(row.Name),
            6 => " ON TYPE::" + Quote(row.Schema) + "." + Quote(row.Name),
            _ => null,
        };
        if (on == null || string.IsNullOrEmpty(row.Permission) || string.IsNullOrEmpty(row.Grantee)) return null;

        return row.State switch
        {
            "D" => $"DENY {row.Permission}{on} TO {Quote(row.Grantee)};",
            "R" => $"REVOKE {row.Permission}{on} FROM {Quote(row.Grantee)};",
            "W" => $"GRANT {row.Permission}{on} TO {Quote(row.Grantee)} WITH GRANT OPTION;",
            _ => $"GRANT {row.Permission}{on} TO {Quote(row.Grantee)};",
        };
    }

    public static string AddMember(string role, string member) => $"ALTER ROLE {Quote(role)} ADD MEMBER {Quote(member)};";

    public static string Quote(string name) => "[" + (name ?? "").Replace("]", "]]") + "]";

    /// <summary>
    /// The statement with CREATE turned into CREATE OR ALTER, when it creates a view, procedure, function or trigger;
    /// anything else unchanged. Done on the token stream, not with SMO's <c>ScriptForCreateOrAlter</c> (which needs the
    /// server to be SQL Server 2016 SP1 or later) and not with a regex: a module's text is stored as its author wrote it, so
    /// a comment, or a blank line, often comes before the CREATE.
    /// </summary>
    public static string ToCreateOrAlter(string statement)
    {
        if (string.IsNullOrEmpty(statement) || statement.IndexOf("CREATE", StringComparison.OrdinalIgnoreCase) < 0) return statement;

        IList<TSqlParserToken> tokens;
        try
        {
            tokens = new TSql170Parser(initialQuotedIdentifiers: true).GetTokenStream(new StringReader(statement), out _);
        }
        catch { return statement; }
        if (tokens == null) return statement;

        var words = tokens.Where(t => !IsTrivia(t.TokenType)).Take(2).ToList();
        if (words.Count < 2 || words[0].TokenType != TSqlTokenType.Create) return statement;
        if (!IsModuleKeyword(words[1])) return statement;

        int insertAt = words[0].Offset + words[0].Text.Length;
        return statement.Substring(0, insertAt) + " OR ALTER" + statement.Substring(insertAt);
    }

    private static bool IsTrivia(TSqlTokenType type)
        => type is TSqlTokenType.WhiteSpace or TSqlTokenType.SingleLineComment or TSqlTokenType.MultilineComment;

    // By text: PROC and PROCEDURE lex as different token types. A quoted [VIEW] keeps its brackets, so it can't match.
    private static readonly HashSet<string> ModuleKeywords = new(StringComparer.OrdinalIgnoreCase) { "VIEW", "PROC", "PROCEDURE", "FUNCTION", "TRIGGER" };

    private static bool IsModuleKeyword(TSqlParserToken token) => token.Text != null && ModuleKeywords.Contains(token.Text);
}
