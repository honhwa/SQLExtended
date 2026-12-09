DataByte for SSMS 2026.12.9.1514

New
- Localization: a JSON catalogue with English and Simplified Chinese (zh-CN) resources. The History window, its toolbar, its tool-window caption and its status messages are translated; other windows stay in English for now. (#19)
- Results grid: Export to Excel, directly under SSMS's own Save Results As (right-click a grid, or the Query menu). It writes the selected cells, rows or columns (Ctrl+A for everything) to a new .xlsx with the column names as a bold, frozen header row and a filter on every column. Numbers and dates go in as numbers and dates, chosen by the SQL type rather than by how the text looks, so a varchar 007 stays 007. Contributed by mmiglioranza. (#15)
- ScriptCast: Connect All. When a Cast List names servers that are not connected, Connect All opens the SSMS connect dialog for each in turn, and the next opens once Object Explorer has the one you just connected. Stop connecting ends it at any point. Servers that are not connected are still skipped when you cast.
- SchemaExporter: query exports. New `queries` config entries export the rows of arbitrary SQL to the repository, one file per row or one file per result, with the same mirror guards (minRows, column validation, maxDeletePercent) as report exports. Samples cover SQL Agent job steps, a scheduler table and Hangfire recurring jobs.
- Status lines now stand out while work is running (schema cache export, ScriptCast, schema validation, Schema Compare) and return to normal when it finishes.
- Encrypted modules: the DAC can now be reached by port directly when SQL Browser cannot resolve it, including on SQL Server Express; error 43 gets a diagnosis instead of a dead end. A busy DAC slot is retried and its holder named, and transient failures are re-tried after a short memo instead of disabling decryption for the session. `SoluitionDocs/Queries/dac-availability-check.sql` prints the same facts for a human.
- Build and deploy: the xcopy deploy into SSMS no longer fails the build when Program Files is read-only; it warns and leaves the .vsix intact. `SoluitionDocs/Tools/grant-deploy-access.ps1` grants write access once from an elevated prompt, and `-p:SsmsDeploy=false` skips the deploy on build machines. The VSSDK targets import now uses NuGet's resolved package path.

Fixed
- Results grid: after dragging a column header to a new position, a selection across several columns could read the wrong columns, miss some, or be ignored. The aggregates pane and Copy as IN Filter now use exactly the columns you selected. (#16)
- Replication monitor: publications that allow anonymous subscriptions or keep their snapshot ready showed two extra "virtual" subscriptions that never run, and they were counted in the totals. They are now hidden, as SQL Server's own Replication Monitor does.
- Aggregate tests: pinned to en-US so they pass on non-English machines. Product behaviour is unchanged. (#17)
