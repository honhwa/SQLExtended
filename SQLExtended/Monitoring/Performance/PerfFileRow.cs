using System;

namespace SQLExtended.Monitoring.Performance
{

    /// <summary>
    /// One database file's I/O over the sample window. Latency is the derived number that matters: stall
    /// milliseconds divided by operations, over the interval rather than since startup.
    /// </summary>
    internal sealed class PerfFileRow : PerfRowBase
    {
        public string Key => $"{DatabaseId}|{FileId}";

        public int DatabaseId { get; set; }
        public int FileId { get; set; }

        private string _databaseName; public string DatabaseName { get => _databaseName; set => Set(ref _databaseName, value); }
        private string _logicalName; public string LogicalName { get => _logicalName; set => Set(ref _logicalName, value); }
        private string _physicalName; public string PhysicalName { get => _physicalName; set => Set(ref _physicalName, value); }
        private string _fileType; public string FileType { get => _fileType; set => Set(ref _fileType, value); }
        private long _readsDelta; public long ReadsDelta { get => _readsDelta; set => Set(ref _readsDelta, value); }
        private long _writesDelta; public long WritesDelta { get => _writesDelta; set => Set(ref _writesDelta, value); }
        private long _bytesReadDelta; public long BytesReadDelta { get => _bytesReadDelta; set => Set(ref _bytesReadDelta, value); }
        private long _bytesWrittenDelta; public long BytesWrittenDelta { get => _bytesWrittenDelta; set => Set(ref _bytesWrittenDelta, value); }
        private long _sizeOnDiskBytes; public long SizeOnDiskBytes { get => _sizeOnDiskBytes; set => Set(ref _sizeOnDiskBytes, value); }

        private double? _readLatencyMs; public double? ReadLatencyMs { get => _readLatencyMs; set { Set(ref _readLatencyMs, value); RaiseHealth(); } }
        private double? _writeLatencyMs; public double? WriteLatencyMs { get => _writeLatencyMs; set { Set(ref _writeLatencyMs, value); RaiseHealth(); } }

        // Long-standing storage guidance: under 10 ms is healthy, 20 ms is where users notice, 50 ms is a problem.
        private const double WarnLatencyMs = 20;
        private const double BadLatencyMs = 50;

        /// <summary>Latency is only meaningful when the interval actually did some I/O on this file.</summary>
        private bool HasReads => ReadsDelta > 0;
        private bool HasWrites => WritesDelta > 0;

        public bool IsUnhealthy => HasReads && ReadLatencyMs >= BadLatencyMs || HasWrites && WriteLatencyMs >= BadLatencyMs;

        public bool IsWarning => !IsUnhealthy
                              && (HasReads && ReadLatencyMs >= WarnLatencyMs || HasWrites && WriteLatencyMs >= WarnLatencyMs);

        private void RaiseHealth()
        {
            Raise(nameof(IsUnhealthy));
            Raise(nameof(IsWarning));
        }
    }
}
