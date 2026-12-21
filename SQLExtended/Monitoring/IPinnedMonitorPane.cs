using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Data.SqlClient;
using Microsoft.VisualStudio.Shell;

namespace SQLExtended.Monitoring;

/// <summary>
/// Shared plumbing for the four dashboards' "pinned to one server, one window per server" behaviour.
///
/// All four monitors are pinned to the connection they were opened from rather than following the active query
/// window, and all four are registered <c>MultiInstances</c> so one window per server can be open at once. The
/// reasoning is the same in every case: these windows are left up for minutes or hours while you work in query
/// windows connected elsewhere, and a dashboard that silently re-pointed itself would move every reading — and,
/// for the two dashboards that can act on the server, every action — onto whichever editor last had focus.
///
/// It lives here beside <see cref="RowMerge"/> and <c>MonitoringTheme.xaml</c> for the reason those do: four
/// copies of this would drift, and the difference between them would be felt as one dashboard behaving unlike
/// the others rather than as a bug anyone goes looking for.
/// </summary>
internal interface IPinnedMonitorPane
{
    /// <summary>
    /// Instance id the pane was created under, assigned by <see cref="MonitorWindows.AcquireAsync"/>. Kept so the
    /// id can be freed when the window closes: multi-instance panes are destroyed rather than hidden, and a leaked
    /// id would burn one of the slots for the rest of the session.
    /// </summary>
    int InstanceId { get; set; }

    /// <summary>The server this window is pinned to, or null while unpinned. Comes from the hosted control.</summary>
    string PinnedServerKey { get; }
}

/// <summary>
/// Owns dashboard tool window instances: which server each is pinned to, which instance ids are in use, and the
/// rules for choosing a window when a server is asked for.
/// </summary>
internal static class MonitorWindows
{
    /// <summary>
    /// How many windows of one dashboard can be open at once. Each polls on its own timer, so this caps background
    /// load as much as screen clutter; ten is already past what fits usefully in a docked tab well.
    /// </summary>
    public const int MaxWindows = 10;

    // Per pane type, the live windows by instance id. Panes unregister themselves from Dispose.
    private static readonly Dictionary<Type, Dictionary<int, IPinnedMonitorPane>> _open = new Dictionary<Type, Dictionary<int, IPinnedMonitorPane>>();

    /// <summary>The instance a connection string points at, as typed — <c>HOST\INSTANCE</c>, a listener, a CNAME.</summary>
    public static string ServerTarget(string connectionString)
    {
        try { return new SqlConnectionStringBuilder(connectionString).DataSource; } catch { return null; }
    }

    /// <summary>
    /// The login a connection string authenticates as, for the header's "as &lt;login&gt;". SQL auth spells it out;
    /// integrated security does not, so the process's own Windows identity stands in — that is precisely what the
    /// server will report as the login. Null when neither is expressible (an access token, say), which the header
    /// then simply leaves blank rather than guessing at.
    ///
    /// This is the value shown until the first poll comes back with the server's own answer, for the same reason
    /// <see cref="MonitorPin.Target"/> stands in for the server name: it is available immediately and when the
    /// server cannot be reached at all.
    /// </summary>
    public static string ConnectionLogin(string connectionString)
    {
        try
        {
            var builder = new SqlConnectionStringBuilder(connectionString);
            if (!string.IsNullOrWhiteSpace(builder.UserID)) return builder.UserID.Trim();

            return builder.IntegratedSecurity ? NullIfEmpty(System.Security.Principal.WindowsIdentity.GetCurrent()?.Name) : null;
        }
        catch { return null; }
    }

    private static string NullIfEmpty(string value) => string.IsNullOrWhiteSpace(value) ? null : value;

    /// <summary>
    /// The identity a window is pinned by, so opening a dashboard twice for one server reuses the window instead
    /// of stacking up duplicates that then poll the same instance in parallel.
    ///
    /// Deliberately the connect target alone and not the login: "one window per server" is the mental model, and
    /// keying on credentials too would silently open a second window whenever the same box was reached from a query
    /// window authenticating differently.
    /// </summary>
    public static string ServerKey(string connectionString)
    {
        string target = ServerTarget(connectionString);
        return string.IsNullOrWhiteSpace(target) ? null : target.Trim().ToUpperInvariant();
    }

    /// <summary>Called by a pane as it is disposed, so its instance id becomes available again.</summary>
    public static void Forget(IPinnedMonitorPane pane)
    {
        if (pane == null) return;

        foreach (var byId in _open.Values)
        {
            // By value, not by InstanceId: the id is assigned after creation, and a pane that failed before that
            // point would otherwise sit in the dictionary forever holding a slot.
            foreach (var entry in byId.Where(e => ReferenceEquals(e.Value, pane)).ToList())
                byId.Remove(entry.Key);
        }
    }

    /// <summary>
    /// Picks the window to use for a server and shows it. In order: the window already pinned to that server, else
    /// a new instance on the lowest free id, else — at <see cref="MaxWindows"/> — the lowest-numbered existing
    /// window, which the caller then re-pins. <c>AtCap</c> says whether that last case applied, because displacing
    /// a window's contents is something the user has to be told about rather than left to notice.
    /// </summary>
    /// <param name="serverKey">
    /// From <see cref="ServerKey"/>, or null when no connection could be resolved. Null reuses the lowest-numbered
    /// open window rather than opening another one that cannot connect either.
    /// </param>
    public static async System.Threading.Tasks.Task<(IPinnedMonitorPane Pane, bool AtCap)> AcquireAsync(AsyncPackage package, Type paneType, string serverKey)
    {
        await package.JoinableTaskFactory.SwitchToMainThreadAsync(package.DisposalToken);

        if (!_open.TryGetValue(paneType, out var windows))
            _open[paneType] = windows = new Dictionary<int, IPinnedMonitorPane>();

        var existing = windows.OrderBy(e => e.Key)
                              .Select(e => e.Value)
                              .FirstOrDefault(w => string.Equals(w.PinnedServerKey, serverKey, StringComparison.Ordinal));
        if (existing != null) return (existing, false);

        if (serverKey == null && windows.Count > 0)
            return (windows.OrderBy(e => e.Key).First().Value, false);

        int id = FirstFreeId(windows);
        bool atCap = id < 0;
        if (atCap) id = windows.Keys.OrderBy(k => k).First();

        var pane = await package.ShowToolWindowAsync(paneType, id, create: true, package.DisposalToken) as IPinnedMonitorPane;
        await package.JoinableTaskFactory.SwitchToMainThreadAsync(package.DisposalToken);

        if (pane != null)
        {
            pane.InstanceId = id;
            windows[id] = pane;
        }

        return (pane, atCap);
    }

    private static int FirstFreeId(Dictionary<int, IPinnedMonitorPane> windows)
    {
        for (int id = 0; id < MaxWindows; id++)
            if (!windows.ContainsKey(id)) return id;

        return -1;
    }
}
