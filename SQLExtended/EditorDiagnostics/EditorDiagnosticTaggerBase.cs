using Microsoft.VisualStudio.Shell;
using Microsoft.VisualStudio.Text;
using Microsoft.VisualStudio.Text.Adornments;
using Microsoft.VisualStudio.Text.Editor;
using Microsoft.VisualStudio.Text.Tagging;
using SQLExtended.Diagnostics;
using SQLExtended.Settings;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Windows.Threading;

namespace SQLExtended.EditorDiagnostics;

/// <summary>
/// Shared plumbing for the two editor diagnostic taggers (syntax errors and lint warnings): debounce,
/// background analysis, cancellation of stale scans, and settings-driven on/off.
///
/// <para>Shape copied from <c>RainbowTagger</c> and for the same reasons: a view-level tagger whose timer
/// and cached result die with the view; settings read on the UI thread only; the analysis runs off the UI
/// thread; a scan that is superseded by a newer edit or a settings change is dropped rather than applied
/// backwards. The bound is higher than the rainbow tagger's 300 ms because a ScriptDom parse of a large
/// script is heavier; 750 ms after the last keystroke matches SQL Beaver's lint debounce.</para>
/// </summary>
internal abstract class EditorDiagnosticTaggerBase : ITagger<IErrorTag>, IDisposable
{
    private static readonly TimeSpan DebounceInterval = TimeSpan.FromMilliseconds(750);

    /// <summary>Past this the feature switches itself off for the buffer, same ceiling as the rainbow tagger.</summary>
    private const int MaxBufferChars = 1_000_000;

    private readonly ITextView _view;
    private readonly ITextBuffer _buffer;
    private readonly DispatcherTimer _timer;
    private readonly string _logArea;
    private readonly string _errorType;

    private IReadOnlyList<DiagnosticTag> _entries = Array.Empty<DiagnosticTag>();
    private ITextSnapshot _entriesSnapshot;
    private int _scanGeneration;
    private bool _tooLarge;
    private bool _enabled;
    private Func<string, IReadOnlyList<SqlDiagnostic>> _analyzer = _ => Array.Empty<SqlDiagnostic>();
    private bool _disposed;

    protected EditorDiagnosticTaggerBase(ITextView view, ITextBuffer buffer, string logArea, string errorType)
    {
        _view = view;
        _buffer = buffer;
        _logArea = logArea;
        _errorType = errorType;

        _timer = new DispatcherTimer(DispatcherPriority.ApplicationIdle) { Interval = DebounceInterval };
        _timer.Tick += OnDebounceElapsed;

        ReadSettings();

        _buffer.Changed += OnBufferChanged;
        _view.Closed += OnViewClosed;
        SQLExtendedSettings.Changed += OnSettingsChanged;

        Schedule();
    }

    /// <summary>UI thread only — the setting that switches this tagger on.</summary>
    protected abstract bool IsEnabled(SQLExtendedSettings settings);

    /// <summary>
    /// Called on the UI thread. Returns the worker-side analyzer, capturing immutable copies of anything from
    /// <paramref name="settings"/> it needs — the worker must never touch <see cref="SQLExtendedSettings.Current"/>.
    /// </summary>
    protected abstract Func<string, IReadOnlyList<SqlDiagnostic>> CaptureAnalyzer(SQLExtendedSettings settings);

    public event EventHandler<SnapshotSpanEventArgs> TagsChanged;

    // --- settings ---

    private void ReadSettings()
    {
        var settings = SQLExtendedSettings.Current;
        _enabled = IsEnabled(settings);
        _analyzer = _enabled
            ? CaptureAnalyzer(settings) ?? (_ => Array.Empty<SqlDiagnostic>())
            : _ => Array.Empty<SqlDiagnostic>();
    }

    private void OnSettingsChanged(object sender, EventArgs e)
    {
        if (_disposed) return;

        // Save() raises this on whichever thread called it, and everything below touches view state.
        _ = ThreadHelper.JoinableTaskFactory.RunAsync(async () =>
        {
            try
            {
                await ThreadHelper.JoinableTaskFactory.SwitchToMainThreadAsync();
                if (_disposed) return;

                ReadSettings();

                if (!_enabled)
                {
                    _scanGeneration++;
                    _timer.Stop();
                    Apply(Array.Empty<DiagnosticTag>(), _buffer.CurrentSnapshot);
                }
                else
                {
                    // Both a rule being disabled and the feature coming back on need a fresh scan; settings
                    // changes are rare enough that treating every one as a rescan costs nothing.
                    Schedule();
                }
            }
            catch (Exception ex)
            {
                SQLExtendedLog.Error(_logArea, "Live diagnostics could not apply changed settings.", ex);
            }
        });
    }

    // --- scheduling ---

    private void OnBufferChanged(object sender, TextContentChangedEventArgs e) => Schedule();

    private void Schedule()
    {
        if (_disposed || !_enabled) return;

        // Bump first: any scan already in flight belongs to an older text or settings state and must not land.
        _scanGeneration++;
        _timer.Stop();
        _timer.Start();
    }

    private void OnDebounceElapsed(object sender, EventArgs e)
    {
        _timer.Stop();
        if (_disposed) return;

        try
        {
            StartScan();
        }
        catch (Exception ex)
        {
            SQLExtendedLog.Error(_logArea, "Live diagnostics scan could not be started.", ex);
        }
    }

    private void StartScan()
    {
        if (_disposed || !_enabled) return;

        ITextSnapshot snapshot = _buffer.CurrentSnapshot;
        if (snapshot.Length == 0)
        {
            Apply(Array.Empty<DiagnosticTag>(), snapshot);
            return;
        }

        if (snapshot.Length > MaxBufferChars)
        {
            if (_tooLarge) return;

            _tooLarge = true;
            SQLExtendedLog.Info(_logArea, $"Live diagnostics off for this window: {snapshot.Length:N0} characters exceeds the {MaxBufferChars:N0} limit.");
            Apply(Array.Empty<DiagnosticTag>(), snapshot);
            return;
        }

        _tooLarge = false;
        string text = snapshot.GetText();
        Func<string, IReadOnlyList<SqlDiagnostic>> analyzer = _analyzer;
        int generation = _scanGeneration;

        _ = ThreadHelper.JoinableTaskFactory.RunAsync(async () =>
        {
            try
            {
                IReadOnlyList<SqlDiagnostic> diagnostics = await Task.Run(() => analyzer(text)).ConfigureAwait(true);

                await ThreadHelper.JoinableTaskFactory.SwitchToMainThreadAsync();
                if (_disposed || !_enabled || generation != _scanGeneration)
                    return;

                Apply(BuildEntries(text, diagnostics, snapshot), snapshot);
            }
            catch (Exception ex)
            {
                SQLExtendedLog.Error(_logArea, "Live diagnostics scan failed.", ex);
            }
        });
    }

    private static IReadOnlyList<DiagnosticTag> BuildEntries(string text, IReadOnlyList<SqlDiagnostic> diagnostics, ITextSnapshot snapshot)
    {
        var entries = new List<DiagnosticTag>();
        if (diagnostics == null || diagnostics.Count == 0)
            return entries;

        foreach (SqlDiagnostic diagnostic in diagnostics)
        {
            if (!DiagnosticSpanMapper.TryMap(text, diagnostic, out int start, out int length))
                continue;
            if (start < 0 || start >= snapshot.Length)
                continue;
            if (start + length > snapshot.Length)
                length = Math.Max(1, snapshot.Length - start);

            entries.Add(new DiagnosticTag(new SnapshotSpan(snapshot, start, length), diagnostic.Message));
        }

        return entries;
    }

    /// <summary>Publishes a completed scan and asks the editor to re-tag. UI thread only.</summary>
    private void Apply(IReadOnlyList<DiagnosticTag> entries, ITextSnapshot snapshot)
    {
        _entries = entries ?? Array.Empty<DiagnosticTag>();
        _entriesSnapshot = snapshot;

        ITextSnapshot current = _buffer.CurrentSnapshot;
        TagsChanged?.Invoke(this, new SnapshotSpanEventArgs(new SnapshotSpan(current, 0, current.Length)));
    }

    // --- tagging ---

    public IEnumerable<ITagSpan<IErrorTag>> GetTags(NormalizedSnapshotSpanCollection spans)
    {
        if (_disposed || !_enabled || spans == null || spans.Count == 0 || _entries.Count == 0 || _entriesSnapshot == null)
            yield break;

        ITextSnapshot target = spans[0].Snapshot;

        foreach (DiagnosticTag entry in _entries)
        {
            SnapshotSpan span = entry.Span;
            if (span.Snapshot != target)
            {
                try
                {
                    span = span.TranslateTo(target, SpanTrackingMode.EdgeExclusive);
                }
                catch
                {
                    continue;
                }
            }

            if (span.Length == 0 || span.End > target.Length)
                continue;
            if (!spans.IntersectsWith(new NormalizedSnapshotSpanCollection(span)))
                continue;

            yield return new TagSpan<IErrorTag>(span, new ErrorTag(_errorType, entry.Message));
        }
    }

    private void OnViewClosed(object sender, EventArgs e)
    {
        if (_disposed) return;
        _disposed = true;
        _scanGeneration++;
        _timer.Stop();
        _buffer.Changed -= OnBufferChanged;
        _view.Closed -= OnViewClosed;
        SQLExtendedSettings.Changed -= OnSettingsChanged;
        _entries = Array.Empty<DiagnosticTag>();
        _entriesSnapshot = null;
    }

    public void Dispose() => OnViewClosed(this, EventArgs.Empty);

    private readonly struct DiagnosticTag
    {
        public SnapshotSpan Span { get; }
        public string Message { get; }

        public DiagnosticTag(SnapshotSpan span, string message)
        {
            Span = span;
            Message = message;
        }
    }
}
