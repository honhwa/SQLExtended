using System;
using System.Collections.Generic;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using Microsoft.VisualStudio.Language.Intellisense;
using Microsoft.VisualStudio.Shell;
using Microsoft.VisualStudio.Text;
using Microsoft.VisualStudio.Text.Operations;
using SQLExtended.Cache;
using SQLExtended.Cache.Models;
using SQLExtended.QuickInfo;

namespace SQLExtended;

/// <summary>
/// Hover tooltips for SQL identifiers in the SSMS query editor, driven entirely by the schema cache
/// (no server round-trip on hover — a database not yet cached is kicked off in the background and the next
/// hover shows the tooltip).
///
/// <para>Covers what the editor can name at the caret: table aliases (with their columns), columns (type,
/// NULL/NOT NULL, PK, identity), table variables and #temp tables, CTEs, and real objects — tables, views,
/// procedures and functions (with parameter signatures, plus a click target for the full schema dialog).
/// The resolution itself lives in <see cref="QuickInfoResolver"/> and <see cref="QuickInfoScope"/>, both
/// free of the editor so the tests link them.</para>
/// </summary>
internal sealed class SchemaQuickInfoSource : IAsyncQuickInfoSource
{
    private const string MonoFont = "Cascadia Code, Consolas, Courier New";

    private readonly ITextBuffer _textBuffer;
    private readonly ITextStructureNavigatorSelectorService _navigatorService;
    private bool _disposed;

    public SchemaQuickInfoSource(
        ITextBuffer textBuffer,
        ITextStructureNavigatorSelectorService navigatorService)
    {
        _textBuffer = textBuffer;
        _navigatorService = navigatorService;
    }

    public async Task<QuickInfoItem> GetQuickInfoItemAsync(
        IAsyncQuickInfoSession session,
        CancellationToken cancellationToken)
    {
        if (_disposed) return null;

        try
        {
            Log("GetQuickInfoItemAsync entered");

            var snapshot = _textBuffer.CurrentSnapshot;
            var triggerPoint = session.GetTriggerPoint(snapshot);
            if (!triggerPoint.HasValue) return null;

            int position = triggerPoint.Value.Position;
            string document = snapshot.GetText();

            if (!QuickInfoIdentifierFinder.TryFind(document, position, out var found))
                return null;
            string identifier = found.Identifier;
            var qualifierParts = found.QualifierParts;
            int spanStart = found.SpanStart;
            int spanLength = found.SpanLength;

            Log($"Identifier: {identifier}, qualifier: {(qualifierParts.Count > 0 ? string.Join(".", qualifierParts) : "(none)")}");

            // Connection and current database come from the UI thread; everything after runs on a background thread.
            await ThreadHelper.JoinableTaskFactory.SwitchToMainThreadAsync(cancellationToken);
            string connectionString = ConnectionHelper.GetActiveConnectionString();
            if (string.IsNullOrEmpty(connectionString))
            {
                Log("No active connection string");
                return null;
            }
            string currentDatabase = ConnectionHelper.GetCurrentDatabaseName();
            if (string.IsNullOrEmpty(currentDatabase))
            {
                Log("No current database");
                return null;
            }

            cancellationToken.ThrowIfCancellationRequested();

            // Cache-only resolution. A database that is not loaded yet is kicked off and this hover returns
            // nothing — the tooltip never waits on a server query.
            var cache = SchemaCache.Instance;
            string connKey = cache.GetConnectionKey(connectionString);
            var state = cache.GetState(connKey, currentDatabase);
            if (state == CacheState.NotLoaded)
            {
                _ = cache.LoadDatabaseAsync(connectionString, currentDatabase);
                Log($"Cache not loaded for {currentDatabase}; started background load");
            }

            var metadata = new CacheQuickInfoMetadata(cache, connKey, currentDatabase);
            Func<string, IQuickInfoMetadata> metadataForDatabase = db =>
            {
                if (string.IsNullOrEmpty(db) || string.Equals(db, currentDatabase, StringComparison.OrdinalIgnoreCase))
                    return metadata;
                var otherState = cache.GetState(connKey, db);
                if (otherState == CacheState.NotLoaded)
                {
                    _ = cache.LoadDatabaseAsync(connectionString, db);
                    return null;
                }
                return otherState == CacheState.Ready || otherState == CacheState.Stale
                    ? new CacheQuickInfoMetadata(cache, connKey, db)
                    : null;
            };

            var model = await Task.Run(() =>
            {
                var scope = QuickInfoScope.Analyze(document, position);
                return QuickInfoResolver.Resolve(
                    identifier, qualifierParts, scope, metadata, currentDatabase, connectionString, metadataForDatabase);
            }, cancellationToken);

            if (model == null)
            {
                Log($"No quick info for: {identifier}");
                return null;
            }

            // Back on the UI thread (await resumed on the editor's context): WPF content is built here.
            var applicabilitySpan = snapshot.CreateTrackingSpan(
                spanStart, spanLength, SpanTrackingMode.EdgeInclusive);
            var tooltip = BuildTooltipElement(model, session);
            return new QuickInfoItem(applicabilitySpan, tooltip);
        }
        catch (OperationCanceledException)
        {
            return null;
        }
        catch (Exception ex)
        {
            // Never crash SSMS
            Log($"QuickInfo failed: {ex.Message}");
            return null;
        }
    }

    // ---- Tooltip rendering -------------------------------------------------------------------------------------

    private UIElement BuildTooltipElement(QuickInfoModel model, IAsyncQuickInfoSession session)
    {
        var panel = new StackPanel { MaxWidth = 420, Margin = new Thickness(0) };

        var title = new TextBlock
        {
            Text = model.Title ?? "",
            Foreground = Theme.ThemeManager.Get("SqlxHeading"),
            FontWeight = FontWeights.Bold,
            FontSize = 13,
            FontFamily = new FontFamily(MonoFont),
            TextWrapping = TextWrapping.Wrap,
        };
        panel.Children.Add(title);

        if (!string.IsNullOrEmpty(model.Subtitle))
        {
            panel.Children.Add(new TextBlock
            {
                Text = model.Subtitle,
                Foreground = Theme.ThemeManager.Get("SqlxTextChrome"),
                FontSize = 12,
                Margin = new Thickness(0, 2, 0, 0),
                TextWrapping = TextWrapping.Wrap,
            });
        }

        if (model.Columns != null && model.Columns.Count > 0)
        {
            var columns = new StackPanel { Margin = new Thickness(0, 6, 0, 0) };
            int nameWidth = 0;
            foreach (var c in model.Columns)
                nameWidth = Math.Max(nameWidth, (c.Name ?? "").Length);

            foreach (var c in model.Columns)
            {
                columns.Children.Add(new TextBlock
                {
                    Text = FormatColumnLine(c, nameWidth),
                    Foreground = Theme.ThemeManager.Get("SqlxTextChrome"),
                    FontSize = 12,
                    FontFamily = new FontFamily(MonoFont),
                });
            }

            int hidden = model.TotalColumnCount - model.Columns.Count;
            if (hidden > 0)
            {
                columns.Children.Add(new TextBlock
                {
                    Text = $"+{hidden} more columns",
                    Foreground = Theme.ThemeManager.Get("SqlxTextSubtle"),
                    FontSize = 11,
                    FontFamily = new FontFamily(MonoFont),
                    Margin = new Thickness(0, 2, 0, 0),
                });
            }
            panel.Children.Add(columns);
        }

        if (model.Parameters != null && model.Parameters.Count > 0)
        {
            var parameters = new StackPanel { Margin = new Thickness(0, 6, 0, 0) };
            foreach (var p in model.Parameters)
            {
                parameters.Children.Add(new TextBlock
                {
                    Text = FormatParameterLine(p),
                    Foreground = Theme.ThemeManager.Get("SqlxTextChrome"),
                    FontSize = 12,
                    FontFamily = new FontFamily(MonoFont),
                });
            }
            panel.Children.Add(parameters);
        }

        if (model.Object != null)
        {
            var target = model.Object;
            var linkText = new TextBlock
            {
                FontSize = 12,
                Cursor = Cursors.Hand,
                Margin = new Thickness(0, 6, 0, 0),
            };
            var hyperlink = new Run("Click for full schema...")
            {
                Foreground = Theme.ThemeManager.Get("SqlxAccent"),
            };
            hyperlink.TextDecorations = TextDecorations.Underline;
            linkText.Inlines.Add(hyperlink);
            linkText.MouseLeftButtonDown += (s, e) =>
            {
                e.Handled = true;
                OnTooltipClicked(target, session);
            };
            title.Cursor = Cursors.Hand;
            title.MouseLeftButtonDown += (s, e) =>
            {
                e.Handled = true;
                OnTooltipClicked(target, session);
            };
            panel.Children.Add(linkText);
        }

        return new Border
        {
            Background = Theme.ThemeManager.Get("SqlxSurfaceAlt"),
            BorderBrush = Theme.ThemeManager.Get("SqlxAccent"),
            BorderThickness = new Thickness(1),
            CornerRadius = new CornerRadius(3),
            Padding = new Thickness(10, 8, 10, 8),
            Child = panel,
        };
    }

    private static string FormatColumnLine(QuickInfoColumnLine c, int nameWidth)
    {
        var sb = new StringBuilder();
        sb.Append((c.Name ?? "").PadRight(nameWidth));
        string type = c.DataType == "(derived)" ? "" : c.DataType;
        if (!string.IsNullOrEmpty(type))
        {
            sb.Append("  ");
            sb.Append(type);
        }
        sb.Append("  ");
        sb.Append(c.IsNullable ? "NULL" : "NOT NULL");
        if (c.IsPrimaryKey) sb.Append("  PK");
        if (c.IsIdentity) sb.Append("  IDENTITY");
        if (c.IsComputed) sb.Append("  COMPUTED");
        return sb.ToString();
    }

    private static string FormatParameterLine(QuickInfoParameterLine p)
    {
        var sb = new StringBuilder();
        sb.Append(p.Name ?? "");
        if (!string.IsNullOrEmpty(p.DataType))
        {
            sb.Append("  ");
            sb.Append(p.DataType);
        }
        if (p.IsOutput) sb.Append("  OUTPUT");
        if (p.HasDefault) sb.Append("  = default");
        return sb.ToString();
    }

    // ---- Click: open the full schema dialog --------------------------------------------------------------------

    private void OnTooltipClicked(QuickInfoObjectTarget target, IAsyncQuickInfoSession session)
    {
        try
        {
            ThreadHelper.JoinableTaskFactory.Run(async () => await session.DismissAsync());
        }
        catch { }

        // Build the script on a background thread, then open the dialog on the UI thread. RunAsync, not
        // Run: building the script can open a connection — for a module defined WITH ENCRYPTION it opens a
        // dedicated administrator connection and briefly ALTERs the object — and blocking the UI thread on
        // that freezes SSMS with nothing on screen to explain it.
        _ = ThreadHelper.JoinableTaskFactory.RunAsync(async () =>
        {
            string schemaScript = null;
            string objectName = target.Schema + "." + target.Name;
            string connectionForTarget = target.ConnectionString;
            try
            {
                connectionForTarget = ConnectionHelper.GetConnectionStringForDatabase(target.ConnectionString, target.Database);
                schemaScript = await Task.Run(() => SchemaQueryService.GetSchemaScript(connectionForTarget, objectName));
            }
            catch { }

            await ThreadHelper.JoinableTaskFactory.SwitchToMainThreadAsync();

            try
            {
                if (!string.IsNullOrEmpty(schemaScript))
                    new SchemaDialog(objectName, schemaScript, connectionForTarget).ShowDialog();
            }
            catch { }
        });
    }

    private static void Log(string message) => SchemaQuickInfoSourceProvider.DebugLog(message);

    public void Dispose()
    {
        _disposed = true;
    }
}
