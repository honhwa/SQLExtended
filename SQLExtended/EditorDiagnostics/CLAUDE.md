# Editor Diagnostics (syntax errors and lint)

`EditorDiagnostics/Core/` is pure ScriptDom and the only half linked into the tests. `EditorDiagnostics/` above it
holds the MEF exports and the VS taggers.

| Piece | Responsibility |
|---|---|
| `Core/ScriptDiagnosticAnalyzer.cs` | Parse once with `TSql170Parser(initialQuotedIdentifiers: true)`; syntax errors suppress lint; runs each enabled rule, isolated in try/catch, then sorts by line/column/rule id. |
| `Core/LintRuleCatalog.cs` | The twenty rules, stable order and stable ids (persisted in `SQLExtendedSettings.LintDisabledRules`). `CreateRules()` returns fresh instances — rules are single-use visitors and two taggers can scan at the same time. |
| `Core/LintRules/*.cs` | One `LintRuleVisitor` per rule. Message text is English like the rest of the extension. |
| `Core/DiagnosticSpanMapper.cs` | 1-based (line, column) → clamped document span. Parse errors carry no length; their span underlines up to 30 characters. |
| `EditorDiagnosticTaggerBase.cs` | Debounce (750 ms), background parse, stale-result guard, settings switch and bounds shared by both taggers. |
| `SqlSyntaxErrorTagger.cs` / `LintTagger.cs` + providers | Publish `IErrorTag` (`syntax error` / `warning`) on every SQL view. |

**Lint stays silent while the script has syntax errors.** ScriptDom still produces a fragment for a broken batch,
but its AST is noise lit by a typo; the syntax tagger already marks the real problem. This is also why
`join-no-on` cannot fire from the live analyzer: `INNER JOIN b` with no `ON` is itself a parse error in ScriptDom
(the rule is kept for parity with SQL Beaver and is pinned by a test that removes the search condition from a
valid parse).

**Stale scans are dropped by generation, not only by snapshot version.** `Schedule()` bumps `_scanGeneration`
on every edit, settings change and disable; an in-flight scan carries its generation and refuses to publish when
it no longer matches. This is what stops a slow lint of a pre-edit text from overwriting the newer empty/settled
state, and what stops a disabled tagger from repainting from a scan that was already running.

**Taggers are view-level MEF exports, and settings are read on the UI thread only.** `SQLExtendedSettings.Current`
must not be faulted in from the worker (`SQLExtendedLog` follows the same rule). `LintTagger.CaptureAnalyzer`
copies `LintDisabledRules` into a `string[]` on the UI thread before the analyzer delegate crosses to the
background; never pass the live settings object into `Task.Run`.

**Switches**: `SyntaxDiagnosticsEnabled`, `LintEnabled` and the per-rule `LintDisabledRules` list. The settings
dialog builds the per-rule checkboxes in code from `LintRuleCatalog.Rules`, so a new rule appears there without
touching the XAML; unticking writes the id into the list. Both taggers react to `SQLExtendedSettings.Changed`
live (off clears the tags through an empty publish; on or a rule-list change rescans).

**Bounds**: documents over 1,000,000 characters are skipped (same ceiling as `RainbowTagger`); an empty document
publishes no tags. Adding a rule means a rule class, a catalog descriptor, and a positive test in
`SQLExtended.Tests/EditorDiagnostics/LintRulesTests.cs`; the catalog test pins the exact id list.
