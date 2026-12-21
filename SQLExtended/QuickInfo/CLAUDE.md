# QuickInfo (hover tooltips)

Hover over an identifier in the query editor and get its definition from the schema cache — table aliases
with their columns, columns with type/nullability/PK/identity, `#temp` tables, `@table` variables, CTEs,
and real objects (tables, views, procedures, functions) with parameter signatures and a click target for the
full schema dialog.

**Hover never queries the server.** Every lookup goes through `IQuickInfoMetadata` →
`CacheQuickInfoMetadata` → `SchemaCache` (in-memory). A database whose cache state is `NotLoaded` starts a
background `LoadDatabaseAsync` and this hover returns nothing; the next hover shows the tooltip. This
replaced the old `SchemaQueryService.GetQuickInfo` path, which ran a `sys.objects`/`sys.partitions` query per
hover and only knew object names.

## Files

| File | Responsibility |
|---|---|
| `QuickInfoModel.cs` | Structured tooltip content (`QuickInfoModel`, column/parameter lines, click target). |
| `QuickInfoIdentifier.cs` | Pure: finds the identifier under the caret and the dotted qualifier before it; handles `[bracketed names]` (spaces, `]]` escapes). |
| `QuickInfoScope.cs` | Pure: the statement containing the caret (tolerant scanner) → tables via `AliasResolver`, locals via `LocalTableScanner`; CTEs kept only when defined inside the caret's statement. |
| `QuickInfoResolver.cs` | Pure: identifier + qualifier + scope + metadata → `QuickInfoModel`. |
| `IQuickInfoMetadata.cs` / `CacheQuickInfoMetadata.cs` | Lookup seam; production adapter over `SchemaCache`. |
| `../SchemaQuickInfoSource.cs` | MEF quick-info source: UI-thread connection/database harvest, background analysis, WPF tooltip rendering, click → `SchemaDialog`. |

The pure half is linked into `SQLExtended.Tests` (`SQLExtended.Tests/QuickInfo/QuickInfoTests.cs`) with a fake
`IQuickInfoMetadata`; the tests never touch a database or the editor.

## Resolution order

1. Qualified (`alias.col`, `table.col`, `schema.table.col`, `db.schema.table.col`) → column of that table;
   if it is not a column, `[server.][db.][schema.]name` → object.
2. Alias of the current statement → `alias → schema.table` (or the local table/CTE it points at) + columns.
3. Local table / CTE by name (`#temp`, `@tv`, `cte`).
4. Column of a table in scope — one match shows `table.column · type · NULL/NOT NULL · PK · IDENTITY`;
   several matches list every match (`N columns match`) rather than picking arbitrarily.
5. Real object by name in the current database (or the database named in the qualifier, when its cache is
   ready) → type, row count, columns or parameter signature, click target.

PK columns are derived from `GetIndexes` (`IsPrimaryKey` → `KeyColumnNames()`), not from a column flag —
`CachedColumn` has no PK field. Parameter types are formatted from `CachedParameter.DataType` + `MaxLength`
(`nvarchar` length is bytes → `/2`). `CachedColumn.DataType` is already formatted by the loader.

Columns are capped at `MaxColumnsShown` (20) with the total kept so the tooltip can say `+N more columns`.

## Scope scanner details (things that fail silently)

- The statement-bounds scanner is a tolerant character walk, not ScriptDom: a hover must work on half-written
  SQL where a strict parse fails. It splits on `;` at depth 0, `GO` lines (verified to be alone on the line),
  and implicit starters (`SELECT/INSERT/UPDATE/DELETE/MERGE/WITH/DECLARE/EXEC/CREATE/ALTER/DROP/TRUNCATE/
  RETURN/PRINT/USE`), with `INSERT…SELECT` / `WITH…DML` absorption and `UNION` continuation.
- **`WITH` followed by `(` is a table hint or options clause, not a CTE.** Without that lookahead
  `FROM dbo.T WITH (NOLOCK)` splits the statement at `WITH`, and every column after the hint loses its scope.
- Locals are scanned from a 64 KB window of the caret's batch (`CurrentStatementFinder.BatchAt`), not the
  whole document. CTEs are filtered to the caret's statement by `LocalTable.StartOffset` — a CTE belongs to
  one statement while a temp table lives for the whole batch.
- `LocalTableScanner.Scan(sql, includeCtes: false)` keeps completion's existing local-table list unchanged
  (temp tables and table variables only); QuickInfo opts in with `includeCtes: true`. CTE columns come from
  the explicit column list or the first `SELECT` list's names/aliases (`(derived)` type when unknown).
- `AliasResolver.Resolve(statementText)` visits subqueries too, so a column match may come from a table inside
  a subquery. That is over-inclusion (a listed match), not a wrong single answer.

## Click target

Only models with a real `QuickInfoObjectTarget` show "Click for full schema...". The click handler (not the
hover) builds the script with `SchemaQueryService.GetSchemaScript` on a background thread — it may open a
connection (DAC for encrypted modules) — and opens `SchemaDialog`. The connection string is retargeted to the
object's database with `ConnectionHelper.GetConnectionStringForDatabase`.
