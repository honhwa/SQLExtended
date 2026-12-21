using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace SQLExtended.Monitoring.Jobs;

/// <summary>
/// Minimal change-notification base, matching <c>AgRowBase</c>. The jobs grid refreshes on a timer and is
/// merged in place by job_id (see <see cref="RowMerge"/>) rather than rebuilt, so rows must raise
/// PropertyChanged for new values to reach the UI without resetting selection or scroll position.
/// </summary>
internal abstract class JobRowBase : INotifyPropertyChanged
{
    public event PropertyChangedEventHandler PropertyChanged;

    protected void Set<T>(ref T field, T value, [CallerMemberName] string name = null)
    {
        if (EqualityComparer<T>.Default.Equals(field, value)) return;
        field = value;
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }

    protected void Raise(string name) => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
}

/// <summary>The outcome codes msdb.dbo.sysjobhistory.run_status uses.</summary>
internal enum JobRunOutcome
{
    Failed = 0,
    Succeeded = 1,
    Retry = 2,
    Cancelled = 3,
    InProgress = 4,
    Unknown = 99
}
