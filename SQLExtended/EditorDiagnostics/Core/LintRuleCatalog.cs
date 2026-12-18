using System;
using System.Collections.Generic;
using System.Linq;
using SQLExtended.EditorDiagnostics.LintRules;

namespace SQLExtended.EditorDiagnostics;

/// <summary>One lint rule's identity and presentation for the settings dialog.</summary>
public sealed class LintRuleDescriptor
{
    public string Id { get; }
    public string Title { get; }
    public string Description { get; }
    private readonly Func<ISqlLintRule> _create;

    public LintRuleDescriptor(string id, string title, string description, Func<ISqlLintRule> create)
    {
        Id = id;
        Title = title;
        Description = description;
        _create = create;
    }

    public ISqlLintRule Create() => _create();
}

/// <summary>
/// Every lint rule, in a stable order: the five original rules followed by the fifteen Lint II rules.
/// Rule ids are the persisted keys in <c>SQLExtendedSettings.LintDisabledRules</c> — do not rename them.
/// </summary>
public static class LintRuleCatalog
{
    public static IReadOnlyList<LintRuleDescriptor> Rules { get; } = new[]
    {
        new LintRuleDescriptor("select-star", "SELECT *", "Avoid SELECT *; list the columns explicitly.", () => new SelectStarRule()),
        new LintRuleDescriptor("missing-schema", "Missing schema", "Table references should be qualified with their schema (e.g. dbo.Table).", () => new MissingSchemaRule()),
        new LintRuleDescriptor("nolock", "NOLOCK hint", "NOLOCK / READUNCOMMITTED can read uncommitted data.", () => new NoLockRule()),
        new LintRuleDescriptor("insert-no-columns", "INSERT without column list", "INSERT should list its target columns.", () => new InsertWithoutColumnsRule()),
        new LintRuleDescriptor("join-no-on", "JOIN without ON", "A JOIN with no ON clause is a Cartesian product.", () => new JoinWithoutOnRule()),
        new LintRuleDescriptor("deprecated-types", "Deprecated types", "TEXT / NTEXT / IMAGE are deprecated.", () => new DeprecatedTypesRule()),
        new LintRuleDescriptor("varchar-no-length", "VARCHAR/CHAR without length", "Specify a length on VARCHAR / NVARCHAR / CHAR / NCHAR.", () => new VarcharNoLengthRule()),
        new LintRuleDescriptor("null-comparison", "= NULL comparison", "Use IS NULL / IS NOT NULL instead of = NULL.", () => new NullComparisonRule()),
        new LintRuleDescriptor("order-by-ordinal", "ORDER BY ordinal", "ORDER BY by position (1, 2, …) is fragile.", () => new OrderByOrdinalRule()),
        new LintRuleDescriptor("top-without-order-by", "TOP without ORDER BY", "TOP without ORDER BY returns a non-deterministic set of rows.", () => new TopWithoutOrderByRule()),
        new LintRuleDescriptor("distinct-with-group-by", "DISTINCT with GROUP BY", "DISTINCT is redundant when GROUP BY is present.", () => new DistinctWithGroupByRule()),
        new LintRuleDescriptor("sp-prefix", "sp_ prefix", "Avoid the sp_ prefix on user procedures.", () => new SpPrefixRule()),
        new LintRuleDescriptor("nocount-missing", "Missing SET NOCOUNT ON", "Consider SET NOCOUNT ON at the start of a procedure.", () => new NocountMissingRule()),
        new LintRuleDescriptor("non-sargable", "Non-sargable predicate", "A function on a column prevents an index seek.", () => new NonSargableRule()),
        new LintRuleDescriptor("like-leading-wildcard", "Leading wildcard LIKE", "LIKE with a leading % prevents an index seek.", () => new LikeLeadingWildcardRule()),
        new LintRuleDescriptor("exec-string", "Dynamic SQL EXEC", "EXEC of a string / variable is an injection risk; prefer sp_executesql.", () => new ExecStringRule()),
        new LintRuleDescriptor("goto", "GOTO", "GOTO makes control flow hard to follow.", () => new GotoRule()),
        new LintRuleDescriptor("cursor", "Cursor", "Prefer set-based operations over cursors.", () => new CursorRule()),
        new LintRuleDescriptor("float-for-money", "FLOAT for money", "FLOAT / REAL cannot represent monetary values exactly; use DECIMAL.", () => new FloatForMoneyRule()),
        new LintRuleDescriptor("waitfor-delay", "WAITFOR DELAY", "WAITFOR DELAY holds the connection; avoid it in production.", () => new WaitForDelayRule()),
    };

    /// <summary>Fresh rule instances — rules are single-use visitors, so concurrent scans never share one.</summary>
    public static IReadOnlyList<ISqlLintRule> CreateRules() => Rules.Select(r => r.Create()).ToList();
}
