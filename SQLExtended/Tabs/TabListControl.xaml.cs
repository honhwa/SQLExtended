using EnvDTE;
using Microsoft.VisualStudio.Shell;
using SQLExtended.Diagnostics;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace SQLExtended.Tabs;

public sealed partial class TabListControl : UserControl
{
    private sealed class Row
    {
        public TabRecord Record { get; set; }
        public string Display { get; set; }
        public string Detail { get; set; }
    }

    private readonly TabStore _store;

    public TabListControl() : this(null) { }

    public TabListControl(TabStore store)
    {
        InitializeComponent();
        _store = store ?? new TabStore(System.IO.Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "SQLExtended", "SSMS", "tabs"));
        Refresh();
    }

    private void Refresh()
    {
        var rows = new List<Row>();
        foreach (var match in TabSearch.Match(_store.All, SearchBox.Text))
        {
            var r = match.Record;
            rows.Add(new Row
            {
                Record = r,
                Display = (r.IsOpen ? "" : "(closed) ") + (r.CustomName ?? r.Name),
                Detail = string.Join(" · ", new[] { r.Server, r.Database, r.File }.Where(s => !string.IsNullOrEmpty(s)))
            });
        }
        Results.ItemsSource = rows;
        if (rows.Count > 0) Results.SelectedIndex = 0;
    }

    private void OnSearchChanged(object sender, TextChangedEventArgs e) => Refresh();

    private void OnDoubleClick(object sender, MouseButtonEventArgs e) => OpenSelected();

    private void OnKeyDown(object sender, KeyEventArgs e)
    {
        if (e.Key == Key.Enter) { OpenSelected(); e.Handled = true; }
    }

    private void OpenSelected()
    {
        if (Results.SelectedItem is not Row row) return;
        ThreadHelper.ThrowIfNotOnUIThread();
        try
        {
            if (row.Record.IsOpen && SwitchToOpen(row.Record)) return;
            Reopen(row.Record);
        }
        catch (Exception ex) { SQLExtendedLog.Warning("Tabs", "Could not switch/reopen tab", ex); }
    }

    private static bool SwitchToOpen(TabRecord record)
    {
        if (!(Package.GetGlobalService(typeof(DTE)) is DTE dte) || dte.Documents == null) return false;
        foreach (Document doc in dte.Documents)
        {
            string key = !string.IsNullOrEmpty(doc.FullName) ? "P:" + doc.FullName : "T:" + doc.Name;
            if (!string.Equals(key, record.Key, StringComparison.OrdinalIgnoreCase)) continue;
            doc.Activate();
            return true;
        }
        return false;
    }

    private static void Reopen(TabRecord record)
    {
        object uiConnectionInfo = ServiceCacheProxy.GetActiveUIConnectionInfo();
        QueryWindowOpener.Open(record.TextPreview ?? string.Empty, uiConnectionInfo, "TabReopen");
    }
}
