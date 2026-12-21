using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace SQLExtended.Monitoring;

/// <summary>
/// Shared collection plumbing for the four dashboards: the ordered list of sections one poll intends to read, the
/// running commentary it reports to the status line while it works, and the point part-way through at which the
/// tab that is actually on screen has enough to be drawn.
///
/// It lives here beside <see cref="RowMerge"/> and <see cref="MonitorPin"/> for the reason those do — four copies
/// would drift, and the difference would be felt as one dashboard behaving unlike the others.
///
/// <para>Three things it exists to fix, all of them the same complaint from the other side of the screen: a window
/// that says "Collecting…" and nothing else. It cannot be told apart from a window that has hung, it gives no clue
/// which server-side read is the slow one when a poll takes ten seconds, and it withholds the numbers that were
/// ready in the first 200 ms until the last section — often the least interesting one — has finished.</para>
/// </summary>
internal readonly struct MonitorStep
{
    public MonitorStep(int number, int total, string label)
    {
        Number = number;
        Total = total;
        Label = label;
    }

    /// <summary>1-based position of the section now starting.</summary>
    public int Number { get; }

    /// <summary>How many sections this poll plans to read in total. Known up front — see <see cref="MonitorPlan"/>.</summary>
    public int Total { get; }

    /// <summary>What is being read, in the words the warning banner would use for it if it failed.</summary>
    public string Label { get; }

    /// <summary>
    /// The status line's text. Both halves earn their place: the label says which read is in flight (which is the
    /// question when one poll is slow), and the count says whether it is nearly done (which is the question when
    /// all of them are).
    /// </summary>
    public string Text => Total > 1 ? $"Reading {Label}…  ({Number} of {Total})" : $"Reading {Label}…";
}
