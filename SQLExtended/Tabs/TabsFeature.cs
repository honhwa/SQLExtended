using EnvDTE;
using EnvDTE80;
using Microsoft.VisualStudio.Shell;
using SQLExtended.Diagnostics;
using SQLExtended.Settings;
using System;
using System.Collections.Generic;
using System.IO;
using System.Threading;

namespace SQLExtended.Tabs;

/// <summary>
/// Tracks open query windows into <see cref="TabStore"/> on a background poll (the same shape as
/// <c>TabHistoryTracker</c>), owns this SSMS run's session lock, and at startup offers back windows left open
/// by a crashed run. Reflection/DTE paths are fail-soft: a window-tracking failure must never disturb SSMS.
/// </summary>
internal sealed class TabsFeature : IDisposable
{
    private readonly TabStore _store;
    private Timer _timer;
    private long _sessionId;
    private bool _started;

    private const int TickMs = 2000;

    public TabsFeature()
    {
        string dir = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "SQLExtended", "SSMS", "tabs");
        _store = new TabStore(dir);
    }

    internal TabStore Store => _store;

    public void Start()
    {
        if (_started) return;
        if (!SQLExtendedSettings.Current.TabsEnabled) return;
        _started = true;

        try { _sessionId = _store.CreateSession(); }
        catch (Exception ex) { SQLExtendedLog.Warning("Tabs", "Could not create tab session lock", ex); }

        // Records left open under a session that no longer holds a lock are from a crash; mark them ended so
        // the tab list can offer them back. This is done once at startup, before tracking this run's windows.
        try { _store.MarkEndedForSessionsWithoutLock(); }
        catch (Exception ex) { SQLExtendedLog.Warning("Tabs", "Could not mark ended tab records", ex); }
        try { _store.ReapOldClosed(TimeSpan.FromDays(SQLExtendedSettings.Current.TabsKeepClosedDays)); }
        catch (Exception ex) { SQLExtendedLog.Warning("Tabs", "Could not reap old tab records", ex); }

        _timer = new Timer(Tick, null, TimeSpan.FromSeconds(3), TimeSpan.FromMilliseconds(TickMs));
        AppDomain.CurrentDomain.ProcessExit += OnProcessExit;
    }

    private void Tick(object state)
    {
        try
        {
            if (!SQLExtendedSettings.Current.TabsEnabled) return;
            ThreadHelper.JoinableTaskFactory.Run(async () =>
            {
                await ThreadHelper.JoinableTaskFactory.SwitchToMainThreadAsync();
                ScanDocuments();
            });
        }
        catch (Exception ex) { SQLExtendedLog.Warning("Tabs", "Tab tracking tick failed", ex); }
    }

    private void ScanDocuments()
    {
        ThreadHelper.ThrowIfNotOnUIThread();
        DTE2 dte;
        try { dte = (DTE2)Package.GetGlobalService(typeof(DTE)); }
        catch { return; }
        if (dte?.Documents == null) return;

        var seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        foreach (Document doc in dte.Documents)
        {
            try
            {
                string lang = doc.Name;
                if (!IsSqlDocument(doc)) continue;

                string key = !string.IsNullOrEmpty(doc.FullName) ? "P:" + doc.FullName : "T:" + doc.Name;
                seen.Add(key);

                string text = null;
                try
                {
                    if (doc.Object("TextDocument") is TextDocument td)
                        text = td.StartPoint.CreateEditPoint().GetText(td.EndPoint);
                }
                catch { }

                string server = null, database = null;
                try { database = ConnectionHelper.GetCurrentDatabaseName(); } catch { }
                try
                {
                    string cs = ConnectionHelper.GetActiveConnectionString();
                    if (!string.IsNullOrEmpty(cs))
                        server = new System.Data.SqlClient.SqlConnectionStringBuilder(cs).DataSource;
                }
                catch { }

                var existing = Find(key);
                var record = existing ?? new TabRecord { Key = key, CreatedUtc = DateTime.UtcNow };
                record.Name = doc.Name;
                record.File = string.IsNullOrEmpty(doc.FullName) ? null : doc.FullName;
                record.Server = server;
                record.Database = database;
                record.IsOpen = true;
                record.SessionId = _sessionId;
                record.LastEditedUtc = DateTime.UtcNow;
                if (!string.IsNullOrEmpty(text) && (record.TextPreview == null || record.TextPreview != text))
                    record.TextPreview = text.Substring(0, Math.Min(text.Length, 8192));
                record.ClosedUtc = null;
                _store.Upsert(record);
            }
            catch (Exception ex) { SQLExtendedLog.Warning("Tabs", "Tab document scan failed", ex); }
        }

        // Records that were open last tick but whose document is now closed get marked closed.
        foreach (var record in _store.All)
        {
            if (!record.IsOpen || record.SessionId != _sessionId || seen.Contains(record.Key)) continue;
            record.IsOpen = false;
            record.ClosedUtc = DateTime.UtcNow;
            _store.Upsert(record);
        }
    }

    private TabRecord Find(string key)
    {
        foreach (var r in _store.All)
            if (string.Equals(r.Key, key, StringComparison.OrdinalIgnoreCase)) return r;
        return null;
    }

    private static bool IsSqlDocument(Document doc)
    {
        try
        {
            if (!string.IsNullOrEmpty(doc.Name) && doc.Name.EndsWith(".sql", StringComparison.OrdinalIgnoreCase)) return true;
            string lang = doc.Language;
            return !string.IsNullOrEmpty(lang) && lang.IndexOf("SQL", StringComparison.OrdinalIgnoreCase) >= 0;
        }
        catch { return false; }
    }

    private void OnProcessExit(object sender, EventArgs e)
    {
        try { if (_sessionId != 0) _store.EndSession(_sessionId); } catch { }
    }

    public void Dispose()
    {
        _timer?.Dispose();
        _timer = null;
        AppDomain.CurrentDomain.ProcessExit -= OnProcessExit;
        try { if (_sessionId != 0) _store.EndSession(_sessionId); } catch { }
    }
}
