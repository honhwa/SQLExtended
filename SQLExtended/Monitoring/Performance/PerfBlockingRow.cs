using System;

namespace SQLExtended.Monitoring.Performance
{

    /// <summary>
    /// One line of a blocking chain, flattened for display with an indent. Derived client-side from the activity
    /// rows rather than queried separately, so the two tabs can never disagree about who is blocking whom.
    /// </summary>
    internal sealed class PerfBlockingRow : PerfRowBase
    {
        public string Key => $"{HeadBlockerSessionId}|{SessionId}";

        public int HeadBlockerSessionId { get; set; }
        public int SessionId { get; set; }

        private int _depth; public int Depth { get => _depth; set { Set(ref _depth, value); Raise(nameof(Indent)); Raise(nameof(IsHeadBlocker)); } }
        private int _blockedCount; public int BlockedCount { get => _blockedCount; set => Set(ref _blockedCount, value); }
        private string _loginName; public string LoginName { get => _loginName; set => Set(ref _loginName, value); }
        private string _hostName; public string HostName { get => _hostName; set => Set(ref _hostName, value); }
        private string _programName; public string ProgramName { get => _programName; set => Set(ref _programName, value); }
        private string _databaseName; public string DatabaseName { get => _databaseName; set => Set(ref _databaseName, value); }
        private string _status; public string Status { get => _status; set => Set(ref _status, value); }
        private string _waitType; public string WaitType { get => _waitType; set => Set(ref _waitType, value); }
        private string _waitResource; public string WaitResource { get => _waitResource; set => Set(ref _waitResource, value); }
        private long _waitTimeMs; public long WaitTimeMs { get => _waitTimeMs; set => Set(ref _waitTimeMs, value); }
        private long _elapsedMs; public long ElapsedMs { get => _elapsedMs; set => Set(ref _elapsedMs, value); }
        private int _openTransactions; public int OpenTransactionCount { get => _openTransactions; set => Set(ref _openTransactions, value); }
        private string _statementText; public string StatementText { get => _statementText; set => Set(ref _statementText, value); }

        /// <summary>Two spaces per level of the chain, so the tree shape survives sorting being off.</summary>
        public string Indent => Depth <= 0 ? "" : new string(' ', Depth * 4) + "└ ";

        public bool IsHeadBlocker => Depth == 0;

        /// <summary>The head of a chain is the row to act on; everything below it is a symptom.</summary>
        public bool IsUnhealthy => Depth == 0;
    }
}
