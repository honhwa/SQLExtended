using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;

namespace SQLExtended.ScriptCast
{

    /// <summary>One database's run: a row of the Summary tab, updated live from its worker thread.</summary>
    internal sealed class DatabaseRun(CastTarget target) : INotifyPropertyChanged
    {
        private CastStatus _status = CastStatus.Pending;
        private TimeSpan _duration;
        private long _rowsReturned, _rowsAffected;
        private int _errorCount;
        private string _firstError = "";
        private TxOutcome _transaction;

        public CastTarget Target { get; } = target;
        public string Server => Target.Server;
        public string Database => Target.Database;
        public List<ResultSetCapture> ResultSets { get; } = new();

        public CastStatus Status { get => _status; set { _status = value; Raise(); Raise(nameof(StatusText)); Raise(nameof(IsFailed)); Raise(nameof(IsWarning)); } }

        public TxOutcome Transaction { get => _transaction; set { _transaction = value; Raise(); Raise(nameof(TransactionText)); Raise(nameof(IsFailed)); } }

        /// <summary>
        /// The connection whose transaction is still open, between the end of the cast and Commit All / Rollback All. Not
        /// pooled: closing it ends the session, and the server rolls the transaction back. Touched by one operation at a time.
        /// </summary>
        internal SqlConnection Held { get; set; }
        public TimeSpan Duration { get => _duration; set { _duration = value; Raise(); Raise(nameof(DurationText)); } }
        public long RowsReturned { get => _rowsReturned; set { _rowsReturned = value; Raise(); } }

        /// <summary>INSERT/UPDATE/DELETE/MERGE rows (the reader's <c>RecordsAffected</c>), summed over batches; SELECTs are <see cref="RowsReturned"/>.</summary>
        public long RowsAffected { get => _rowsAffected; set { _rowsAffected = value; Raise(); } }

        public int ErrorCount { get => _errorCount; set { _errorCount = value; Raise(); } }
        public string FirstError { get => _firstError; set { _firstError = value; Raise(); } }

        public string StatusText => Status switch
        {
            CastStatus.Succeeded => "Succeeded",
            CastStatus.Failed => "Failed",
            CastStatus.Cancelled => "Cancelled",
            CastStatus.Connecting => "Connecting…",
            CastStatus.Running => "Running…",
            _ => "Pending",
        };

        public string TransactionText => Transaction switch
        {
            TxOutcome.Open => "Open",
            TxOutcome.Committed => "Committed",
            TxOutcome.RolledBack => "Rolled back",
            TxOutcome.CommitFailed => "Commit failed",
            TxOutcome.CommitUnknown => "Commit unknown",
            TxOutcome.Lost => "Ended early",
            _ => "",
        };

        public string DurationText => Status is CastStatus.Pending ? "" : $"{Duration.TotalSeconds:0.000} s";

        // Row style triggers in MonitoringTheme.xaml.
        public bool IsFailed => Status == CastStatus.Failed || Transaction is TxOutcome.CommitFailed or TxOutcome.CommitUnknown or TxOutcome.Lost;
        public bool IsWarning => Status == CastStatus.Cancelled;

        public event PropertyChangedEventHandler PropertyChanged;
        private void Raise([CallerMemberName] string name = null) => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }
}
