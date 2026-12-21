using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;

namespace SQLExtended.ScriptCast;

internal abstract class Notifier : INotifyPropertyChanged
{
    public event PropertyChangedEventHandler PropertyChanged;
    protected void Raise([CallerMemberName] string name = null) => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
}

/// <summary>A database row in the targets list.</summary>
internal sealed class TargetDatabase(TargetServer server, string name, bool isSystem, bool isMissing) : Notifier
{
    private bool _isChecked, _isVisible = true;

    public TargetServer Server { get; } = server;
    public string Name { get; } = name;
    public bool IsSystem { get; } = isSystem;

    /// <summary>Named by the Cast List but not on the server (or the server isn't connected): shown, never cast to.</summary>
    public bool IsMissing { get; } = isMissing;

    public bool CanCheck => !IsMissing && Server.IsConnected;

    public bool IsChecked
    {
        get => _isChecked;
        set
        {
            bool v = value && CanCheck;
            if (_isChecked == v) return;
            _isChecked = v;
            Raise();
            Server.OnDatabaseCheckChanged();
        }
    }

    public bool IsVisible { get => _isVisible; set { if (_isVisible == value) return; _isVisible = value; Raise(); } }

    public string Note => IsMissing ? (Server.IsConnected ? "not on this server" : "") : IsSystem ? "system" : "";
}
