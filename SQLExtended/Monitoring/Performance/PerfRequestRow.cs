using System;

namespace SQLExtended.Monitoring.Performance
{

    /// <summary>
    /// One running request, or one sleeping session holding an open transaction. The second case has no row in
    /// sys.dm_exec_requests at all, which is exactly why an idle-but-open-transaction head blocker is so easy to
    /// miss in Activity Monitor.
    /// </summary>
    internal sealed class PerfRequestRow : PerfRowBase
    {
        public string Key => SessionId.ToString();

        public int SessionId { get; set; }

        private int _blockingSessionId; public int BlockingSessionId { get => _blockingSessionId; set { Set(ref _blockingSessionId, value); Raise(nameof(IsUnhealthy)); } }
        private string _loginName; public string LoginName { get => _loginName; set => Set(ref _loginName, value); }
        private string _hostName; public string HostName { get => _hostName; set => Set(ref _hostName, value); }
        private string _programName; public string ProgramName { get => _programName; set => Set(ref _programName, value); }
        private string _databaseName; public string DatabaseName { get => _databaseName; set => Set(ref _databaseName, value); }
        private string _status; public string Status { get => _status; set => Set(ref _status, value); }
        private string _command; public string Command { get => _command; set => Set(ref _command, value); }
        private string _waitType; public string WaitType { get => _waitType; set => Set(ref _waitType, value); }
        private string _lastWaitType; public string LastWaitType { get => _lastWaitType; set => Set(ref _lastWaitType, value); }
        private string _waitResource; public string WaitResource { get => _waitResource; set => Set(ref _waitResource, value); }
        private long _waitTimeMs; public long WaitTimeMs { get => _waitTimeMs; set { Set(ref _waitTimeMs, value); Raise(nameof(IsWarning)); } }
        private long _cpuTimeMs; public long CpuTimeMs { get => _cpuTimeMs; set => Set(ref _cpuTimeMs, value); }
        private long _elapsedMs; public long ElapsedMs { get => _elapsedMs; set { Set(ref _elapsedMs, value); Raise(nameof(IsWarning)); } }
        private long _logicalReads; public long LogicalReads { get => _logicalReads; set => Set(ref _logicalReads, value); }
        private long _physicalReads; public long PhysicalReads { get => _physicalReads; set => Set(ref _physicalReads, value); }
        private long _writes; public long Writes { get => _writes; set => Set(ref _writes, value); }
        private long _grantedMemoryKb; public long GrantedMemoryKb { get => _grantedMemoryKb; set => Set(ref _grantedMemoryKb, value); }
        private int _openTransactions; public int OpenTransactionCount { get => _openTransactions; set => Set(ref _openTransactions, value); }
        private double _percentComplete; public double PercentComplete { get => _percentComplete; set => Set(ref _percentComplete, value); }
        private DateTime? _startTime; public DateTime? StartTime { get => _startTime; set => Set(ref _startTime, value); }
        private string _statementText; public string StatementText { get => _statementText; set => Set(ref _statementText, value); }
        private string _batchText; public string BatchText { get => _batchText; set => Set(ref _batchText, value); }
        private string _queryHash; public string QueryHash { get => _queryHash; set => Set(ref _queryHash, value); }
        private bool _isRunning; public bool IsRunning { get => _isRunning; set => Set(ref _isRunning, value); }

        /// <summary>Set during blocking analysis: how many sessions this one blocks, directly or transitively.</summary>
        private int _blockedCount; public int BlockedCount { get => _blockedCount; set { Set(ref _blockedCount, value); Raise(nameof(IsUnhealthy)); } }

        /// <summary>Being blocked, or blocking someone, is the thing you opened this tab to find.</summary>
        public bool IsUnhealthy => BlockingSessionId != 0 || BlockedCount > 0;

        /// <summary>Long-running or stuck on a wait, but nothing is blocked — worth a look, not an alarm.</summary>
        public bool IsWarning => !IsUnhealthy && (ElapsedMs > 30000 || WaitTimeMs > 5000);
    }
}
