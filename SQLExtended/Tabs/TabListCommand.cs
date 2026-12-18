using EnvDTE;
using Microsoft.VisualStudio.Shell;
using Microsoft.VisualStudio.Shell.Interop;
using SQLExtended.Diagnostics;
using System;
using System.ComponentModel.Design;
using System.Linq;
using Task = System.Threading.Tasks.Task;

namespace SQLExtended.Tabs;

/// <summary>
/// Ctrl+K, Ctrl+T opens the tab list (find any open or closed window by name/server/database/SQL).
/// Ctrl+Shift+T reopens the most recently closed window directly, without the list.
/// </summary>
internal sealed class TabListCommand
{
    internal static readonly Guid CommandSet = new("a1b2c3d4-e5f6-7890-abcd-123456789abc");
    private const int TabListId = 0x0b10;
    private const int ReopenLastId = 0x0b11;

    private readonly AsyncPackage _package;
    private static TabsFeature _feature;

    private TabListCommand(AsyncPackage package, OleMenuCommandService commands)
    {
        _package = package;
        commands.AddCommand(new OleMenuCommand(OpenList, new CommandID(CommandSet, TabListId)));
        commands.AddCommand(new OleMenuCommand(ReopenLast, new CommandID(CommandSet, ReopenLastId)));
    }

    public static async Task InitializeAsync(AsyncPackage package, TabsFeature feature)
    {
        await ThreadHelper.JoinableTaskFactory.SwitchToMainThreadAsync();
        _feature = feature;
        if (await package.GetServiceAsync(typeof(IMenuCommandService)) is OleMenuCommandService commands)
            _ = new TabListCommand(package, commands);
    }

    private void OpenList(object sender, EventArgs e)
    {
        _ = _package.JoinableTaskFactory.RunAsync(async () =>
        {
            try
            {
                var window = await _package.ShowToolWindowAsync(typeof(TabListToolWindow), 0, true, _package.DisposalToken);
                await _package.JoinableTaskFactory.SwitchToMainThreadAsync();
                if (window?.Frame is IVsWindowFrame frame)
                    Microsoft.VisualStudio.ErrorHandler.ThrowOnFailure(frame.Show());
            }
            catch (Exception ex) { SQLExtendedLog.Warning("Tabs", "Could not open tab list", ex); }
        });
    }

    private static void ReopenLast(object sender, EventArgs e)
    {
        ThreadHelper.ThrowIfNotOnUIThread();
        try
        {
            if (_feature == null) return;
            var last = _feature.Store.All
                .Where(r => !r.IsOpen && r.ClosedUtc.HasValue)
                .OrderByDescending(r => r.ClosedUtc)
                .FirstOrDefault();
            if (last == null) return;
            object uiConnectionInfo = ServiceCacheProxy.GetActiveUIConnectionInfo();
            QueryWindowOpener.Open(last.TextPreview ?? string.Empty, uiConnectionInfo, "TabReopen");
        }
        catch (Exception ex) { SQLExtendedLog.Warning("Tabs", "Could not reopen last tab", ex); }
    }
}
