using Microsoft.VisualStudio.Shell;
using Microsoft.VisualStudio.Text;
using Microsoft.VisualStudio.Text.Classification;
using Microsoft.VisualStudio.Text.Editor;
using Microsoft.VisualStudio.Text.Tagging;
using SQLExtended.Diagnostics;
using SQLExtended.Settings;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Threading;

namespace SQLExtended.Alias;

/// <summary>
/// Highlights every reference bound to the alias under the caret (declaration included), using the pure
/// <see cref="AliasScopeAnalyzer"/> core. Caret-driven rather than buffer-driven: what is highlighted depends
/// on where the caret sits, so a position change re-runs the analysis even when the text did not change.
/// </summary>
internal sealed class AliasOccurrenceTagger : ITagger<ClassificationTag>, IDisposable
{
    private static readonly TimeSpan Debounce = TimeSpan.FromMilliseconds(200);
    private const int MaxBufferChars = 1_000_000;

    private readonly ITextView _view;
    private readonly ITextBuffer _buffer;
    private readonly DispatcherTimer _timer;
    private readonly ClassificationTag _tag;

    private IReadOnlyList<AliasOccurrence> _spans = Array.Empty<AliasOccurrence>();
    private ITextSnapshot _snapshot;
    private int _latestVersion = -1;
    private bool _enabled;
    private bool _disposed;

    public AliasOccurrenceTagger(ITextView view, ITextBuffer buffer, IClassificationTypeRegistryService registry)
    {
        _view = view;
        _buffer = buffer;
        var type = registry.GetClassificationType(AliasOccurrenceClassifications.Occurrence)
            ?? throw new InvalidOperationException("Alias occurrence classification type is not registered.");
        _tag = new ClassificationTag(type);

        _timer = new DispatcherTimer(DispatcherPriority.ApplicationIdle) { Interval = Debounce };
        _timer.Tick += OnTick;

        ReadSettings();
        _view.Caret.PositionChanged += OnCaretChanged;
        _buffer.Changed += OnBufferChanged;
        _view.Closed += OnViewClosed;
        SQLExtendedSettings.Changed += OnSettingsChanged;
        Schedule();
    }

    public event EventHandler<SnapshotSpanEventArgs> TagsChanged;

    private void ReadSettings() => _enabled = SQLExtendedSettings.Current.HighlightOccurrencesEnabled;

    private void OnSettingsChanged(object sender, EventArgs e)
    {
        if (_disposed) return;
        _ = ThreadHelper.JoinableTaskFactory.RunAsync(async () =>
        {
            try
            {
                await ThreadHelper.JoinableTaskFactory.SwitchToMainThreadAsync();
                if (_disposed) return;
                ReadSettings();
                if (_enabled) Schedule();
                else Apply(Array.Empty<AliasOccurrence>(), _buffer.CurrentSnapshot);
            }
            catch (Exception ex) { SQLExtendedLog.Error("Alias", "Occurrence settings change failed.", ex); }
        });
    }

    private void OnCaretChanged(object sender, CaretPositionChangedEventArgs e) => Schedule();
    private void OnBufferChanged(object sender, TextContentChangedEventArgs e) => Schedule();

    private void Schedule()
    {
        if (_disposed || !_enabled) return;
        _timer.Stop();
        _timer.Start();
    }

    private void OnTick(object sender, EventArgs e)
    {
        _timer.Stop();
        if (_disposed) return;
        try { StartScan(); }
        catch (Exception ex) { SQLExtendedLog.Error("Alias", "Occurrence scan could not start.", ex); }
    }

    private void StartScan()
    {
        var snapshot = _buffer.CurrentSnapshot;
        if (snapshot.Length > MaxBufferChars)
        {
            Apply(Array.Empty<AliasOccurrence>(), snapshot);
            return;
        }

        int caret = _view.Caret.Position.BufferPosition.Position;
        _latestVersion = snapshot.Version.VersionNumber;
        string text = snapshot.GetText();

        _ = ThreadHelper.JoinableTaskFactory.RunAsync(async () =>
        {
            try
            {
                var spans = await Task.Run(() =>
                {
                    var binding = AliasScopeAnalyzer.Analyze(text, caret);
                    return binding == null
                        ? Array.Empty<AliasOccurrence>()
                        : new[] { binding.Declaration }.Concat(binding.References).ToArray();
                }).ConfigureAwait(true);

                await ThreadHelper.JoinableTaskFactory.SwitchToMainThreadAsync();
                if (_disposed) return;
                if (snapshot.Version.VersionNumber < _latestVersion && _snapshot != null) return;
                Apply(spans, snapshot);
            }
            catch (Exception ex) { SQLExtendedLog.Error("Alias", "Occurrence scan failed.", ex); }
        });
    }

    private void Apply(IReadOnlyList<AliasOccurrence> spans, ITextSnapshot snapshot)
    {
        _spans = spans;
        _snapshot = snapshot;
        var current = _buffer.CurrentSnapshot;
        TagsChanged?.Invoke(this, new SnapshotSpanEventArgs(new SnapshotSpan(current, 0, current.Length)));
    }

    public IEnumerable<ITagSpan<ClassificationTag>> GetTags(NormalizedSnapshotSpanCollection spans)
    {
        if (_disposed || !_enabled || spans == null || spans.Count == 0 || _spans.Count == 0 || _snapshot == null)
            yield break;

        var target = spans[0].Snapshot;
        foreach (var span in _spans)
        {
            if (span.Start < 0 || span.Length <= 0 || span.Start + span.Length > _snapshot.Length) continue;
            var snapshotSpan = new SnapshotSpan(_snapshot, span.Start, span.Length);
            var mapped = snapshotSpan.TranslateTo(target, SpanTrackingMode.EdgeInclusive);
            yield return new TagSpan<ClassificationTag>(mapped, _tag);
        }
    }

    private void OnViewClosed(object sender, EventArgs e) => Dispose();

    public void Dispose()
    {
        if (_disposed) return;
        _disposed = true;
        _timer.Stop();
        _view.Caret.PositionChanged -= OnCaretChanged;
        _buffer.Changed -= OnBufferChanged;
        _view.Closed -= OnViewClosed;
        SQLExtendedSettings.Changed -= OnSettingsChanged;
        _spans = Array.Empty<AliasOccurrence>();
        _snapshot = null;
    }
}
