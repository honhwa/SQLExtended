using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace SQLExtended.Tabs;

/// <summary>
/// JSON-lines persistence for query-window records. One file of records plus one lock file per live SSMS
/// session, so a window left open by a crashed session can be told apart from one that is still open.
/// </summary>
public sealed class TabStore
{
    private readonly string _dir;
    private readonly string _recordsPath;
    private readonly string _sessionDir;
    private readonly object _gate = new();
    private readonly List<TabRecord> _records = new();

    public TabStore(string directory)
    {
        _dir = directory;
        _recordsPath = Path.Combine(_dir, "tabs.jsonl");
        _sessionDir = Path.Combine(_dir, "sessions");
        Directory.CreateDirectory(_dir);
        Directory.CreateDirectory(_sessionDir);
        Load();
    }

    public IReadOnlyList<TabRecord> All
    {
        get { lock (_gate) return _records.ToList(); }
    }

    private void Load()
    {
        lock (_gate)
        {
            _records.Clear();
            if (!File.Exists(_recordsPath)) return;
            foreach (string line in File.ReadAllLines(_recordsPath))
            {
                if (string.IsNullOrWhiteSpace(line)) continue;
                try
                {
                    var record = JsonConvert.DeserializeObject<TabRecord>(line);
                    if (record != null) _records.Add(record);
                }
                catch { /* a torn line from a crash is skipped, not fatal to the whole store */ }
            }
        }
    }

    private void Flush()
    {
        lock (_gate)
        {
            string tmp = _recordsPath + ".tmp";
            File.WriteAllLines(tmp, _records.Select(r => JsonConvert.SerializeObject(r)));
            if (File.Exists(_recordsPath)) File.Delete(_recordsPath);
            File.Move(tmp, _recordsPath);
        }
    }

    public void Upsert(TabRecord record, int maxTextChars = 8192)
    {
        if (record == null) return;
        if (!string.IsNullOrEmpty(record.TextPreview) && record.TextPreview.Length > maxTextChars)
            record.TextPreview = record.TextPreview.Substring(0, Math.Max(0, maxTextChars));

        lock (_gate)
        {
            int index = _records.FindIndex(r => string.Equals(r.Key, record.Key, StringComparison.OrdinalIgnoreCase));
            if (index >= 0) _records[index] = record;
            else _records.Add(record);
        }
        Flush();
    }

    /// <summary>Creates a lock file for this SSMS run and returns the session id.</summary>
    public long CreateSession()
    {
        long id = DateTime.UtcNow.Ticks;
        string path = SessionPath(id);
        int n = 0;
        while (File.Exists(path))
        {
            id = DateTime.UtcNow.Ticks + (++n);
            path = SessionPath(id);
        }
        File.WriteAllText(path, System.Diagnostics.Process.GetCurrentProcess().Id.ToString());
        return id;
    }

    public void EndSession(long session)
    {
        try { File.Delete(SessionPath(session)); } catch { }
    }

    private string SessionPath(long session) => Path.Combine(_sessionDir, session + ".lock");

    /// <summary>
    /// Marks open records whose session no longer holds a lock as ended (a crash), returning them so the
    /// host can offer them back at the next start. Live sessions' records are left untouched.
    /// </summary>
    public IReadOnlyList<TabRecord> MarkEndedForSessionsWithoutLock()
    {
        var ended = new List<TabRecord>();
        lock (_gate)
        {
            foreach (var record in _records)
            {
                if (!record.IsOpen || File.Exists(SessionPath(record.SessionId))) continue;
                record.IsOpen = false;
                record.ClosedUtc = DateTime.UtcNow;
                ended.Add(record);
            }
        }
        if (ended.Count > 0) Flush();
        return ended;
    }

    public int ReapOldClosed(TimeSpan keep)
    {
        int removed;
        lock (_gate)
        {
            var cutoff = DateTime.UtcNow - keep;
            var expired = _records.Where(r => !r.IsOpen && r.ClosedUtc.HasValue && r.ClosedUtc.Value < cutoff).ToList();
            foreach (var record in expired) _records.Remove(record);
            removed = expired.Count;
        }
        if (removed > 0) Flush();
        return removed;
    }
}
