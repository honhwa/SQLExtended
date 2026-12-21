using System;

namespace SQLExtended.Monitoring.AlwaysOn
{

    /// <summary>An in-flight automatic-seeding transfer, from sys.dm_hadr_physical_seeding_stats (SQL 2016+).</summary>
    internal sealed class AgSeedingRow : AgRowBase
    {
        public string Key => $"{LocalDatabaseName}|{RemoteMachineName}|{Role}";

        public string LocalDatabaseName { get; set; }
        public string RemoteMachineName { get; set; }
        public string Role { get; set; }

        private string _internalState; public string InternalState { get => _internalState; set => Set(ref _internalState, value); }
        private long _transferredBytes; public long TransferredBytes { get => _transferredBytes; set { Set(ref _transferredBytes, value); Raise(nameof(PercentComplete)); Raise(nameof(RemainingBytes)); } }
        private long _databaseSizeBytes; public long DatabaseSizeBytes { get => _databaseSizeBytes; set { Set(ref _databaseSizeBytes, value); Raise(nameof(PercentComplete)); Raise(nameof(RemainingBytes)); } }
        private long _transferRateBytesPerSecond; public long TransferRateBytesPerSecond { get => _transferRateBytesPerSecond; set { Set(ref _transferRateBytesPerSecond, value); Raise(nameof(EstimatedSecondsRemaining)); } }
        private DateTime? _startTimeUtc; public DateTime? StartTimeUtc { get => _startTimeUtc; set => Set(ref _startTimeUtc, value); }
        private DateTime? _endTimeUtc; public DateTime? EndTimeUtc { get => _endTimeUtc; set => Set(ref _endTimeUtc, value); }
        private DateTime? _estimateCompleteUtc; public DateTime? EstimateCompleteUtc { get => _estimateCompleteUtc; set => Set(ref _estimateCompleteUtc, value); }
        private long _diskIoWaitMs; public long TotalDiskIoWaitMs { get => _diskIoWaitMs; set => Set(ref _diskIoWaitMs, value); }
        private long _networkWaitMs; public long TotalNetworkWaitMs { get => _networkWaitMs; set => Set(ref _networkWaitMs, value); }
        private bool _isCompressionEnabled; public bool IsCompressionEnabled { get => _isCompressionEnabled; set => Set(ref _isCompressionEnabled, value); }
        private string _failureMessage; public string FailureMessage { get => _failureMessage; set => Set(ref _failureMessage, value); }

        public double PercentComplete => DatabaseSizeBytes > 0 ? Math.Min(100d, TransferredBytes * 100d / DatabaseSizeBytes) : 0d;
        public long RemainingBytes => Math.Max(0, DatabaseSizeBytes - TransferredBytes);
        public double? EstimatedSecondsRemaining => TransferRateBytesPerSecond > 0 ? RemainingBytes / (double)TransferRateBytesPerSecond : null;
    }
}
