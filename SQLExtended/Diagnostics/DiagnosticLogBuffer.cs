using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Globalization;
using System.Linq;
using System.Text;

namespace SQLExtended.Diagnostics;

/// <summary>
/// The session log itself: a bounded ring of entries, oldest first.
///
/// <para>Kept as an instance class free of VS, WPF and SqlClient so the test project can link it
/// (<c>SQLExtended.Tests/Diagnostics/DiagnosticLogBufferTests.cs</c>) — the same split
/// <c>ExportFileNaming</c> and <c>MonitorCollection</c> exist for, and for the same reason: everything
/// this holds is itself a report of something that already failed silently, so a ring that drops the
/// wrong entry or collapses two different errors into one is indistinguishable from the failure not
/// having happened. Its clock is a parameter for the same reason.</para>
///
/// <para>Free-threaded. Callers are on a poll thread, a completion thread or the UI thread with equal
/// likelihood, and the point of the thing is to still work when everything else is going wrong.</para>
/// </summary>
internal sealed class DiagnosticLogBuffer
{
    public const int DefaultCapacity = 500;

    private readonly LinkedList<DiagnosticLogEntry> _entries = new();
    private readonly object _gate = new();
    private readonly int _capacity;

    public DiagnosticLogBuffer(int capacity = DefaultCapacity)
    {
        _capacity = Math.Max(1, capacity);
    }

    /// <summary>Raised for every occurrence, new or repeated. Fired outside the lock.</summary>
    public event EventHandler<DiagnosticLogEventArgs> Changed;

    public int Capacity => _capacity;

    public int Count
    {
        get { lock (_gate) return _entries.Count; }
    }

    /// <summary>
    /// Records an occurrence. When it repeats the entry currently at the end of the ring — same level,
    /// source, message and detail — the count on that entry moves instead of a line being added.
    /// </summary>
    public DiagnosticLogEntry Add(DiagnosticLevel level, string source, string message, string detail, DateTime seen)
    {
        if (string.IsNullOrWhiteSpace(message)) return null;

        DiagnosticLogEntry entry;
        DiagnosticLogEntry evicted = null;
        bool isNew;

        lock (_gate)
        {
            var last = _entries.Last?.Value;
            if (last != null && Matches(last, level, source, message, detail))
            {
                last.Repeat(seen);
                entry = last;
                isNew = false;
            }
            else
            {
                entry = new DiagnosticLogEntry(seen, level, source, message, detail);
                _entries.AddLast(entry);
                isNew = true;

                if (_entries.Count > _capacity)
                {
                    evicted = _entries.First.Value;
                    _entries.RemoveFirst();
                }
            }
        }

        Changed?.Invoke(this, new DiagnosticLogEventArgs(entry, isNew, evicted));
        return entry;
    }

    private static bool Matches(DiagnosticLogEntry entry, DiagnosticLevel level, string source, string message, string detail)
    {
        return entry.Level == level
            && string.Equals(entry.Source, source ?? "", StringComparison.Ordinal)
            && string.Equals(entry.Message, message ?? "", StringComparison.Ordinal)
            && string.Equals(entry.Detail, detail ?? "", StringComparison.Ordinal);
    }

    /// <summary>Oldest first. A snapshot — safe to enumerate on any thread.</summary>
    public IReadOnlyList<DiagnosticLogEntry> Snapshot()
    {
        lock (_gate) return _entries.ToList();
    }

    public void Clear()
    {
        lock (_gate) _entries.Clear();
    }

    /// <summary>The whole log as text, for the clipboard.</summary>
    public string ToText()
    {
        var sb = new StringBuilder();
        foreach (var entry in Snapshot())
            sb.AppendLine(entry.ToText());
        return sb.ToString();
    }
}
