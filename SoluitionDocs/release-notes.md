DataByte for SSMS 2026.12.23.955

New
- Format on semicolon: typing ; at the end of a statement formats that statement with your active profile, and leaves the rest of the batch alone. Ctrl+Z undoes just the formatting. Off by default: turn it on under Settings > Formatter > While typing. (#27)

Changed
- Schema export: the MSSQLDump folder layout now matches MSSQLDump v2.0.3, including its separate files for keys, triggers, properties, security and full-text, and its role permissions. Expect a one-off set of differences against an export taken with the previous version. (#21)

Fixed
- Schema Compare: the server box in the database chooser was blank even though a server was selected. It now shows the server's name. (#32)
- Chinese (Simplified): two wording corrections, in the History window's time filter and the SQLExtended menu. Suggested by Faywool. (#18)

DataByte for SSMS 2026.12.15.1513

New
- Formatter: typing a semicolon that ends a statement can format just that statement with the active profile (Settings > Formatter > While typing, off by default). It ignores semicolons in strings, comments and bracketed names, does nothing when the batch does not parse, and keeps the typed semicolon even when the profile removes semicolons. The formatting is applied as its own undo step. (#30)
- Schema export: the SQLExtended layout now writes one file per object holding everything about it — definition, permissions, role memberships, and users/roles/assemblies. Three options are on by default (permissions, CREATE OR ALTER, users/roles/assemblies); permissions are read once per database, and CREATE OR ALTER is a token rewrite that works on any server version. Fingerprints, mirror cleanup and Schema Compare were updated for the new folders. (#25)
- SELECT * column picker: Shift+Tab straight after a star or alias.* opens a checkbox window grouped by table with aliases. Filter, All/None and a saved Table order control the list; Enter replaces the star with the ticked columns. Plain Tab still expands everything. (#26)
- Column picker slots: Shift+Tab now also works in INSERT column lists and GROUP BY / ORDER BY / PARTITION BY. INSERT excludes identity, computed and rowversion columns; columns already in the list are not offered; UNION ORDER BY is refused. (#28)
- Schema export: the MSSQLDump layout now matches MSSQLDump 2.0.3 with its default `-Security Roles`: `role/` and `security/` folders, `security/Database.sql`, LF GO separators, ordinal name sorting, companion files for keys/triggers/properties/security/fulltext, role permissions, disabled DDL triggers with their firing order, shortened self-references, folded graph indexes, and bracketing only when needed, so exports compare file-for-file. Settings > Schema Cache > Folder layout chooses the layout. (#21, #31)
- Entra MFA: connections harvested from Object Explorer now borrow the SSMS login for Schema Cache, ScriptCast, SQL Search, Schema Validation and the monitoring panels. Authentication and inline credentials are stripped from the connection string. (#10)
- Environment Tabs: colours stay stable when a new tab for the same server opens. Each tab is pinned independently, the regex uses one path per line, and the Colour column is now a swatch drop-down. (#22)
- Execute Current Statement: Shift+F5 runs only the top-level statement at the caret in the SQL Query Editor. GO inside a string or comment no longer splits the batch, and an existing selection is executed as-is. (#20)
- Localization: a JSON catalogue with English and Simplified Chinese (zh-CN) resources. The History window, its toolbar, its tool-window caption and its status messages are translated; other windows stay in English for now. (#19)
- Results grid: Export to Excel, directly under SSMS's own Save Results As (right-click a grid, or the Query menu). It writes the selected cells, rows or columns (Ctrl+A for everything) to a new .xlsx with the column names as a bold, frozen header row and a filter on every column. Numbers and dates go in as numbers and dates, chosen by the SQL type rather than by how the text looks, so a varchar 007 stays 007. Contributed by mmiglioranza. (#15)
- ScriptCast: Connect All. When a Cast List names servers that are not connected, Connect All opens the SSMS connect dialog for each in turn, and the next opens once Object Explorer has the one you just connected. Stop connecting ends it at any point. Servers that are not connected are still skipped when you cast.
- SchemaExporter: query exports. New `queries` config entries export the rows of arbitrary SQL to the repository, one file per row or one file per result, with the same mirror guards (minRows, column validation, maxDeletePercent) as report exports. Samples cover SQL Agent job steps, a scheduler table and Hangfire recurring jobs.
- Status lines now stand out while work is running (schema cache export, ScriptCast, schema validation, Schema Compare) and return to normal when it finishes.
- Encrypted modules: the DAC can now be reached by port directly when SQL Browser cannot resolve it, including on SQL Server Express; error 43 gets a diagnosis instead of a dead end. A busy DAC slot is retried and its holder named, and transient failures are re-tried after a short memo instead of disabling decryption for the session. `SoluitionDocs/Queries/dac-availability-check.sql` prints the same facts for a human.
- Build and deploy: the xcopy deploy into SSMS no longer fails the build when Program Files is read-only; it warns and leaves the .vsix intact. `SoluitionDocs/Tools/grant-deploy-access.ps1` grants write access once from an elevated prompt, and `-p:SsmsDeploy=false` skips the deploy on build machines. The VSSDK targets import now uses NuGet's resolved package path.

Fixed
- zh-CN: the History time-filter label now reads "显示范围：" and the menu's no-preset item reads "（无已保存预设）". (#29)
- Results grid: after dragging a column header to a new position, a selection across several columns could read the wrong columns, miss some, or be ignored. The aggregates pane and Copy as IN Filter now use exactly the columns you selected. (#16)
- Replication monitor: publications that allow anonymous subscriptions or keep their snapshot ready showed two extra "virtual" subscriptions that never run, and they were counted in the totals. They are now hidden, as SQL Server's own Replication Monitor does.
- Aggregate tests: pinned to en-US so they pass on non-English machines. Product behaviour is unchanged. (#17)
