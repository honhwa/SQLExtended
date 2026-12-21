using System;
using System.Collections.Generic;

namespace SQLExtended.Monitoring.Performance
{

    /// <summary>
    /// The headline numbers on the Live tab. A single object rather than a row collection — it is bound directly
    /// and updated in place, so the tiles never flicker between polls.
    /// </summary>
    internal sealed class PerfVitals : PerfRowBase
    {
        private double? _cpuSqlPercent; public double? CpuSqlPercent { get => _cpuSqlPercent; set => Set(ref _cpuSqlPercent, value); }
        private double? _cpuOtherPercent; public double? CpuOtherPercent { get => _cpuOtherPercent; set => Set(ref _cpuOtherPercent, value); }
        private double? _batchRequestsPerSec; public double? BatchRequestsPerSec { get => _batchRequestsPerSec; set => Set(ref _batchRequestsPerSec, value); }
        private double? _compilationsPerSec; public double? CompilationsPerSec { get => _compilationsPerSec; set => Set(ref _compilationsPerSec, value); }
        private double? _recompilesPerSec; public double? RecompilesPerSec { get => _recompilesPerSec; set => Set(ref _recompilesPerSec, value); }
        private double? _transactionsPerSec; public double? TransactionsPerSec { get => _transactionsPerSec; set => Set(ref _transactionsPerSec, value); }
        private double? _lockWaitsPerSec; public double? LockWaitsPerSec { get => _lockWaitsPerSec; set => Set(ref _lockWaitsPerSec, value); }

        private long? _pageLifeExpectancy; public long? PageLifeExpectancy { get => _pageLifeExpectancy; set => Set(ref _pageLifeExpectancy, value); }
        private long? _totalServerMemoryKb; public long? TotalServerMemoryKb { get => _totalServerMemoryKb; set => Set(ref _totalServerMemoryKb, value); }
        private long? _targetServerMemoryKb; public long? TargetServerMemoryKb { get => _targetServerMemoryKb; set => Set(ref _targetServerMemoryKb, value); }
        private long? _physicalMemoryInUseKb; public long? PhysicalMemoryInUseKb { get => _physicalMemoryInUseKb; set => Set(ref _physicalMemoryInUseKb, value); }

        private int _activeRequests; public int ActiveRequests { get => _activeRequests; set => Set(ref _activeRequests, value); }
        private int _blockedRequests; public int BlockedRequests { get => _blockedRequests; set => Set(ref _blockedRequests, value); }
        private int _userSessions; public int UserSessions { get => _userSessions; set => Set(ref _userSessions, value); }
        private int _activeTransactions; public int ActiveTransactions { get => _activeTransactions; set => Set(ref _activeTransactions, value); }
        private long _longestRunningSeconds; public long LongestRunningSeconds { get => _longestRunningSeconds; set => Set(ref _longestRunningSeconds, value); }
        private int _cpuCount; public int CpuCount { get => _cpuCount; set => Set(ref _cpuCount, value); }

        private double _tempdbFreeMb; public double TempdbFreeMb { get => _tempdbFreeMb; set => Set(ref _tempdbFreeMb, value); }
        private double _tempdbUserObjectMb; public double TempdbUserObjectMb { get => _tempdbUserObjectMb; set => Set(ref _tempdbUserObjectMb, value); }
        private double _tempdbInternalObjectMb; public double TempdbInternalObjectMb { get => _tempdbInternalObjectMb; set => Set(ref _tempdbInternalObjectMb, value); }
        private double _tempdbVersionStoreMb; public double TempdbVersionStoreMb { get => _tempdbVersionStoreMb; set => Set(ref _tempdbVersionStoreMb, value); }
        private double _tempdbTotalMb; public double TempdbTotalMb { get => _tempdbTotalMb; set => Set(ref _tempdbTotalMb, value); }

        public double TempdbUsedPercent => TempdbTotalMb > 0 ? (TempdbTotalMb - TempdbFreeMb) * 100d / TempdbTotalMb : 0;

        // Rolling windows for the tile sparklines; replaced with a fresh array each poll so the bindings fire.
        private IReadOnlyList<double> _cpuHistory; public IReadOnlyList<double> CpuHistory { get => _cpuHistory; set => Set(ref _cpuHistory, value); }
        private IReadOnlyList<double> _batchHistory; public IReadOnlyList<double> BatchHistory { get => _batchHistory; set => Set(ref _batchHistory, value); }
        private IReadOnlyList<double> _pleHistory; public IReadOnlyList<double> PleHistory { get => _pleHistory; set => Set(ref _pleHistory, value); }
        private IReadOnlyList<double> _blockedHistory; public IReadOnlyList<double> BlockedHistory { get => _blockedHistory; set => Set(ref _blockedHistory, value); }
        private IReadOnlyList<double> _activeHistory; public IReadOnlyList<double> ActiveHistory { get => _activeHistory; set => Set(ref _activeHistory, value); }
        private IReadOnlyList<double> _tempdbHistory; public IReadOnlyList<double> TempdbHistory { get => _tempdbHistory; set => Set(ref _tempdbHistory, value); }
    }
}
