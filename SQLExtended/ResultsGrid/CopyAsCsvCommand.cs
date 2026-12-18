using EnvDTE;
using Microsoft.SqlServer.Management.UI.Grid;
using Microsoft.VisualStudio.Shell;
using Microsoft.VisualStudio.Shell.Interop;
using SQLExtended.Settings;
using System;
using System.Collections.Generic;
using System.ComponentModel.Design;
using System.Linq;
using Task = System.Threading.Tasks.Task;

namespace SQLExtended.ResultsGrid;

/// <summary>
/// "Copy as CSV" — copies the focused results grid (its selected cells, or the whole grid when there is no
/// selection) to the clipboard as CSV. Reuses <see cref="ResultsGridReader.Read"/>, which already handles the
/// hidden row-number column, NULLs, column names and the row cap, and <see cref="CsvBuilder"/> for quoting.
/// </summary>
internal sealed class CopyAsCsvCommand
{
    private const int CommandId = 0x0c60;

    private CopyAsCsvCommand(OleMenuCommandService commandService)
    {
        var command = new OleMenuCommand(Execute, new CommandID(Find.GridFindCommand.CommandSet, CommandId));
        commandService.AddCommand(command);
    }

    public static async Task InitializeAsync(AsyncPackage package)
    {
        await ThreadHelper.JoinableTaskFactory.SwitchToMainThreadAsync();
        if (await package.GetServiceAsync(typeof(IMenuCommandService)) is OleMenuCommandService commandService)
            _ = new CopyAsCsvCommand(commandService);
    }

    private static void Execute(object sender, EventArgs e)
    {
        ThreadHelper.ThrowIfNotOnUIThread();
        try
        {
            GridControl grid = ResultsGridReader.GetFocusedGrid();
            if (grid == null)
            {
                var grids = ResultsGridReader.FindActiveDocumentGrids();
                if (grids.Count == 1) grid = grids[0];
            }
            if (grid == null)
            {
                SetStatusBar("Copy as CSV: click into a results grid first.");
                return;
            }

            ResultGridData data = ResultsGridReader.Read(grid, out long totalRows);
            if (totalRows > ResultsGridReader.MaxRows)
            {
                // Refused rather than truncated: a spreadsheet missing rows says nothing about it.
                SetStatusBar($"Copy as CSV: the grid has {totalRows:N0} rows, above the {ResultsGridReader.MaxRows:N0} limit. Nothing was copied.");
                return;
            }
            if (data.Rows.Count == 0)
            {
                SetStatusBar("Copy as CSV: the results grid has no rows.");
                return;
            }

            var settings = SQLExtendedSettings.Current;
            char delimiter = string.IsNullOrEmpty(settings.CsvDelimiter) ? ',' : settings.CsvDelimiter[0];
            var options = new CsvOptions
            {
                IncludeHeader = settings.CsvIncludeHeader,
                QuoteAll = settings.CsvQuoteAll,
                NullToken = string.IsNullOrEmpty(settings.CsvNullToken) ? null : settings.CsvNullToken,
                GuardFormula = settings.CsvGuardFormula,
                Delimiter = delimiter,
                Utf8Bom = settings.CsvUtf8Bom
            };
            if (options.IncludeHeader)
                options.Header.AddRange(data.ColumnNames ?? Array.Empty<string>());

            var rows = data.Rows.Cast<IReadOnlyList<string>>().ToList();
            string csv = CsvBuilder.Build(rows, options);
            System.Windows.Clipboard.SetText(csv);
            SetStatusBar($"Copied {data.Rows.Count:N0} row{(data.Rows.Count == 1 ? "" : "s")} × {data.ColumnNames?.Length ?? 0} column{(data.ColumnNames?.Length == 1 ? "" : "s")} as CSV.");
        }
        catch (Exception ex)
        {
            Diagnostics.SQLExtendedLog.Warning("CopyAsCsv", "Copy as CSV failed", ex);
            SetStatusBar($"Copy as CSV failed: {ex.Message}");
        }
    }

    private static void SetStatusBar(string text)
    {
        ThreadHelper.ThrowIfNotOnUIThread();
        try { if (Package.GetGlobalService(typeof(SDTE)) is DTE dte) dte.StatusBar.Text = text; } catch { }
    }
}
