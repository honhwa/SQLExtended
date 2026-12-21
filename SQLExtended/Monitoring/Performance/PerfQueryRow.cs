using System;

namespace SQLExtended.Monitoring.Performance
{

    /// <summary>One cached plan's aggregate statistics, from sys.dm_exec_query_stats.</summary>
    internal sealed class PerfQueryRow : PerfRowBase
    {
        public string Key { get; set; }

        private string _databaseName; public string DatabaseName { get => _databaseName; set => Set(ref _databaseName, value); }
        private long _executionCount; public long ExecutionCount { get => _executionCount; set => Set(ref _executionCount, value); }
        private double _totalCpuMs; public double TotalCpuMs { get => _totalCpuMs; set => Set(ref _totalCpuMs, value); }
        private double _avgCpuMs; public double AvgCpuMs { get => _avgCpuMs; set => Set(ref _avgCpuMs, value); }
        private double _totalDurationMs; public double TotalDurationMs { get => _totalDurationMs; set => Set(ref _totalDurationMs, value); }
        private double _avgDurationMs; public double AvgDurationMs { get => _avgDurationMs; set => Set(ref _avgDurationMs, value); }
        private double _maxDurationMs; public double MaxDurationMs { get => _maxDurationMs; set => Set(ref _maxDurationMs, value); }
        private long _totalLogicalReads; public long TotalLogicalReads { get => _totalLogicalReads; set => Set(ref _totalLogicalReads, value); }
        private long _avgLogicalReads; public long AvgLogicalReads { get => _avgLogicalReads; set => Set(ref _avgLogicalReads, value); }
        private long _totalPhysicalReads; public long TotalPhysicalReads { get => _totalPhysicalReads; set => Set(ref _totalPhysicalReads, value); }
        private long _totalLogicalWrites; public long TotalLogicalWrites { get => _totalLogicalWrites; set => Set(ref _totalLogicalWrites, value); }
        private DateTime? _creationTime; public DateTime? CreationTime { get => _creationTime; set => Set(ref _creationTime, value); }
        private DateTime? _lastExecutionTime; public DateTime? LastExecutionTime { get => _lastExecutionTime; set => Set(ref _lastExecutionTime, value); }
        private string _statementText; public string StatementText { get => _statementText; set => Set(ref _statementText, value); }
        private string _queryHash; public string QueryHash { get => _queryHash; set => Set(ref _queryHash, value); }
    }
}
