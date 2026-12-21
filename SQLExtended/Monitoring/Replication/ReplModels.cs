using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace SQLExtended.Monitoring.Replication;

/// <summary>
/// Minimal change-notification base, same contract as the other dashboards: the grids are merged in place by
/// key (see <see cref="RowMerge"/>) rather than rebound, so rows must raise PropertyChanged for new values to
/// reach the UI without resetting selection or scroll position.
/// </summary>
internal abstract class ReplRowBase : INotifyPropertyChanged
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
