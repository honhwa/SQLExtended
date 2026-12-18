using Microsoft.SqlServer.TransactSql.ScriptDom;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace SQLExtended.Alias;

/// <summary>A token span in the original SQL text.</summary>
public sealed class AliasOccurrence
{
    public int Start { get; set; }
    public int Length { get; set; }
}

/// <summary>
/// One alias (or table name used as a qualifier) and every column reference bound to it in scope.
/// </summary>
public sealed class AliasBinding
{
    public string Name { get; set; }
    public AliasOccurrence Declaration { get; set; }
    public IReadOnlyList<AliasOccurrence> References { get; set; } = Array.Empty<AliasOccurrence>();

    // Scope info used by AliasRename for taken/shadow checks. Populated only for bindings produced by
    // AnalyzeAll; the public surface stays independent of the visitor internals.
    internal ScopeNode Scope { get; set; }
    internal bool IsAlias { get; set; }
}

internal sealed class ScopeNode
{
    internal ScopeNode Parent { get; set; }
    internal readonly List<DeclData> Declarations = new();
    internal readonly List<RefData> References = new();

    // The query specification's span. Stable across two independent Build() calls on the same SQL,
    // so scope containment can be compared by offset rather than by object identity.
    internal int Start = -1;
    internal int End = -1;

    internal bool Contains(ScopeNode inner) =>
        Start >= 0 && inner.Start >= Start && inner.End <= End;
}

internal sealed class DeclData
{
    internal string Name;
    internal int Start;
    internal int Length;
    internal ScopeNode Scope;
    internal bool IsAlias;
}

internal sealed class RefData
{
    internal string Name;
    internal int Start;
    internal int Length;
    internal ScopeNode Scope;
}

/// <summary>
/// Finds the alias binding under the caret: the declaration span plus every reference bound to it,
/// respecting nested query scopes (derived tables, CTE bodies, UNION members, correlated subqueries).
/// </summary>
public static class AliasScopeAnalyzer
{
    /// <summary>The binding whose declaration or reference span contains <paramref name="caretOffset"/>.</summary>
    public static AliasBinding Analyze(string sql, int caretOffset)
    {
        if (string.IsNullOrEmpty(sql) || caretOffset < 0 || caretOffset > sql.Length)
            return null;

        var built = Build(sql);
        if (built == null) return null;

        // A declaration under the caret wins over a reference, so typing over the declaration renames.
        var decl = built.Decls.FirstOrDefault(d => Contains(d.Start, d.Length, caretOffset));
        if (decl != null)
            return MakeBinding(decl, built);

        var reference = built.Refs.FirstOrDefault(r => Contains(r.Start, r.Length, caretOffset));
        if (reference == null) return null;
        var resolved = Resolve(reference, built);
        return resolved == null ? null : MakeBinding(resolved, built);
    }

    /// <summary>All alias bindings in the script, in declaration order.</summary>
    public static IReadOnlyList<AliasBinding> AnalyzeAll(string sql)
    {
        var built = Build(sql);
        if (built == null) return Array.Empty<AliasBinding>();

        var result = new List<AliasBinding>();
        foreach (var decl in built.Decls.Where(d => d.IsAlias))
            result.Add(MakeBinding(decl, built));
        return result;
    }

    private static bool Contains(int start, int length, int offset) =>
        offset >= start && offset < start + length;

    private static AliasBinding MakeBinding(DeclData declaration, Built built)
    {
        var refs = new List<AliasOccurrence>();
        foreach (var r in built.Refs)
        {
            if (Resolve(r, built) == declaration)
                refs.Add(new AliasOccurrence { Start = r.Start, Length = r.Length });
        }
        return new AliasBinding
        {
            Name = declaration.Name,
            Declaration = new AliasOccurrence { Start = declaration.Start, Length = declaration.Length },
            References = refs.OrderBy(x => x.Start).ToArray(),
            Scope = declaration.Scope,
            IsAlias = declaration.IsAlias
        };
    }

    /// <summary>
    /// A reference binds to the nearest enclosing scope that declares its qualifier. This is what makes a
    /// correlated subquery follow the outer alias while a shadowing inner alias wins inside its own body.
    /// </summary>
    private static DeclData Resolve(RefData reference, Built built)
    {
        for (var scope = reference.Scope; scope != null; scope = scope.Parent)
        {
            var match = scope.Declarations.FirstOrDefault(d =>
                string.Equals(d.Name, reference.Name, StringComparison.OrdinalIgnoreCase));
            if (match != null) return match;
        }
        return null;
    }

    private sealed class Built
    {
        internal readonly List<DeclData> Decls = new();
        internal readonly List<RefData> Refs = new();
    }

    private static Built Build(string sql)
    {
        var parser = new TSql170Parser(initialQuotedIdentifiers: true);
        TSqlFragment fragment;
        try
        {
            using var reader = new StringReader(sql);
            fragment = parser.Parse(reader, out var errors);
            // A partially parsed statement is still useful: offsets from its tokens are trustworthy.
            if (fragment == null) return null;
        }
        catch
        {
            return null;
        }

        var built = new Built();
        var visitor = new ScopeVisitor(built);
        try { fragment.Accept(visitor); }
        catch { return null; }
        return built;
    }

    private sealed class ScopeVisitor : TSqlFragmentVisitor
    {
        private readonly Built _built;
        private readonly Stack<ScopeNode> _stack = new();

        internal ScopeVisitor(Built built)
        {
            _built = built;
            _stack.Push(new ScopeNode()); // statement-level root holds CTE names
        }

        private ScopeNode Current => _stack.Peek();

        // Each query specification opens its own scope. base.ExplicitVisit walks its children with
        // this scope on top, so a nested QuerySpecification (derived table, subquery, UNION member)
        // naturally becomes a child scope.
        public override void ExplicitVisit(QuerySpecification node)
        {
            var scope = new ScopeNode
            {
                Parent = Current,
                Start = node.StartOffset,
                End = node.StartOffset + node.FragmentLength
            };
            _stack.Push(scope);
            try { base.ExplicitVisit(node); }
            finally { _stack.Pop(); }
        }

        public override void Visit(NamedTableReference node)
        {
            AddDeclaration(node.SchemaObject?.BaseIdentifier?.Value, node.SchemaObject?.BaseIdentifier, isAlias: false);
            AddDeclaration(node.Alias?.Value, node.Alias, isAlias: true);
            base.Visit(node);
        }

        public override void Visit(VariableTableReference node)
        {
            // Variable is a VariableReference (a TSqlFragment, not an Identifier) in this ScriptDom.
            AddDeclarationByName(node.Variable?.Name, node.Variable as TSqlFragment, isAlias: false);
            AddDeclaration(node.Alias?.Value, node.Alias, isAlias: true);
            base.Visit(node);
        }

        public override void Visit(QueryDerivedTable node)
        {
            // The derived table's alias belongs to the enclosing scope; its query body pushes its own.
            AddDeclaration(node.Alias?.Value, node.Alias, isAlias: true);
            base.Visit(node);
        }

        public override void Visit(CommonTableExpression node)
        {
            // The CTE's own name lives on different properties across ScriptDom versions. Read it by
            // reflection so a version bump does not break alias scoping; its span comes from the first
            // token of the fragment when no Identifier property is available.
            string name = null;
            TSqlFragment identifier = null;
            foreach (var prop in new[] { "Identifier", "Name" })
            {
                var value = node.GetType().GetProperty(prop)?.GetValue(node, null);
                if (value is Identifier id) { name = id.Value; identifier = id; break; }
                if (value is TSqlFragment frag) { identifier = frag; name = frag.GetType().GetProperty("Value")?.GetValue(frag, null) as string; if (name != null) break; }
                if (value is string s && !string.IsNullOrEmpty(s)) { name = s; break; }
            }
            if (!string.IsNullOrEmpty(name))
            {
                var cteDecl = new DeclData
                {
                    Name = name,
                    Start = identifier?.StartOffset ?? -1,
                    Length = identifier?.FragmentLength ?? 0,
                    Scope = Current,
                    IsAlias = false
                };
                _built.Decls.Add(cteDecl);
                cteDecl.Scope.Declarations.Add(cteDecl);
            }
            base.Visit(node);
        }

        public override void Visit(ColumnReferenceExpression node)
        {
            var parts = node.MultiPartIdentifier?.Identifiers;
            if (parts != null && parts.Count >= 2)
            {
                // For a two-part name the first part is the qualifier; for three parts it is the
                // table part (dbo.t.c -> t), which is what binds to an alias.
                var qualifier = parts[parts.Count == 2 ? 0 : parts.Count - 2];
                if (!string.IsNullOrEmpty(qualifier.Value))
                    _built.Refs.Add(new RefData
                    {
                        Name = qualifier.Value,
                        Start = qualifier.StartOffset,
                        Length = qualifier.FragmentLength,
                        Scope = Current
                    });
            }
            base.Visit(node);
        }

        private void AddDeclaration(string name, Identifier identifier, bool isAlias)
        {
            if (string.IsNullOrEmpty(name) || identifier == null) return;
            RecordDeclaration(new DeclData
            {
                Name = name,
                Start = identifier.StartOffset,
                Length = identifier.FragmentLength,
                Scope = Current,
                IsAlias = isAlias
            });
        }

        private void AddDeclarationByName(string name, TSqlFragment fragment, bool isAlias)
        {
            if (string.IsNullOrEmpty(name)) return;
            RecordDeclaration(new DeclData
            {
                Name = name,
                Start = fragment?.StartOffset ?? -1,
                Length = fragment?.FragmentLength ?? 0,
                Scope = Current,
                IsAlias = isAlias
            });
        }

        private void RecordDeclaration(DeclData decl)
        {
            _built.Decls.Add(decl);
            decl.Scope.Declarations.Add(decl);
        }
    }
}
