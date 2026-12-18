using EnvDTE;
using Microsoft.VisualStudio.Shell;
using Microsoft.VisualStudio.Shell.Interop;
using SQLExtended.Cache.Models;
using SQLExtended.Crud;
using SQLExtended.Settings;
using System;
using System.Collections.Generic;
using System.ComponentModel.Design;
using System.Linq;
using Task = System.Threading.Tasks.Task;

namespace SQLExtended.Crud;

/// <summary>
/// "Generate CRUD Procedures" — reads the table under the caret from the schema cache, adapts it to the pure
/// <see cref="CrudGenerator"/> input, and opens the four procedures in a new query window on the same connection.
/// </summary>
internal sealed class GenerateCrudCommand
{
    private const int CommandId = 0x0a10;
    private static AsyncPackage _package;

    private GenerateCrudCommand(OleMenuCommandService commandService)
    {
        var command = new OleMenuCommand(Execute, new CommandID(Guid, CommandId));
        commandService.AddCommand(command);
    }

    internal static readonly Guid Guid = new("a1b2c3d4-e5f6-7890-abcd-123456789abc");

    public static async Task InitializeAsync(AsyncPackage package)
    {
        await ThreadHelper.JoinableTaskFactory.SwitchToMainThreadAsync();
        _package = package;
        if (await package.GetServiceAsync(typeof(IMenuCommandService)) is OleMenuCommandService commandService)
            _ = new GenerateCrudCommand(commandService);
    }

    private static void Execute(object sender, EventArgs e)
    {
        ThreadHelper.ThrowIfNotOnUIThread();
        try
        {
            var dte = Package.GetGlobalService(typeof(DTE)) as DTE;
            if (dte?.ActiveDocument == null)
            {
                SetStatusBar("Generate CRUD: open a query window and put the caret on a table name first.");
                return;
            }

            string fullName = EditorHelper.GetObjectNameAtCursor(_package);
            if (string.IsNullOrEmpty(fullName))
            {
                SetStatusBar("Generate CRUD: put the caret on a table name first.");
                return;
            }

            string connectionString = ConnectionHelper.GetActiveConnectionString();
            if (string.IsNullOrEmpty(connectionString))
            {
                SetStatusBar("Generate CRUD: connect the query window to a database first.");
                return;
            }

            var (database, schema, name) = EditorHelper.ParseObjectName(fullName);
            database ??= ConnectionHelper.GetCurrentDatabaseName();
            var cache = Cache.SchemaCache.Instance;
            string connKey = cache.GetConnectionKey(connectionString);

            var columns = cache.GetColumns(connKey, database, schema, name);
            if (columns == null || columns.Count == 0)
            {
                // Try the object without a schema qualifier — the caret name may be unqualified.
                columns = cache.GetColumns(connKey, database, "dbo", name);
                schema = "dbo";
            }
            if (columns == null || columns.Count == 0)
            {
                SetStatusBar($"Generate CRUD: '{fullName}' is not in the schema cache. Refresh the cache and try again.");
                return;
            }

            var indexes = cache.GetIndexes(connKey, database, schema, name) ?? new List<CachedIndex>();
            var primaryKey = indexes.FirstOrDefault(i => i.IsPrimaryKey);
            var table = new CrudTable
            {
                Schema = schema,
                Name = name,
                Columns = columns.Select(ToCrudColumn).ToList(),
                PrimaryKey = primaryKey?.KeyColumnNames().ToList() ?? new List<string>()
            };

            var options = new CrudOptions { CreateOrAlter = SQLExtendedSettings.Current.SchemaExportCreateOrAlter };
            var result = CrudGenerator.Generate(table, options);

            object uiConnectionInfo = ServiceCacheProxy.GetActiveUIConnectionInfo();
            if (!QueryWindowOpener.Open(result.CombinedScript, uiConnectionInfo, "CRUD"))
                SetStatusBar("Generate CRUD: the new window may not be connected to the same server — check its connection before running.");
        }
        catch (Exception ex)
        {
            Diagnostics.SQLExtendedLog.Warning("GenerateCrud", "Generate CRUD procedures failed", ex);
            SetStatusBar($"Generate CRUD failed: {ex.Message}");
        }
    }

    private static CrudColumn ToCrudColumn(CachedColumn c) => new()
    {
        Name = c.ColumnName,
        DataType = c.DataType,
        Identity = c.IsIdentity,
        Computed = c.IsComputed,
        RowVersion = c.DataType != null && (c.DataType.Equals("timestamp", StringComparison.OrdinalIgnoreCase) || c.DataType.Equals("rowversion", StringComparison.OrdinalIgnoreCase)),
        Nullable = c.IsNullable
    };

    private static void SetStatusBar(string text)
    {
        ThreadHelper.ThrowIfNotOnUIThread();
        try { if (Package.GetGlobalService(typeof(SDTE)) is DTE dte) dte.StatusBar.Text = text; } catch { }
    }
}
