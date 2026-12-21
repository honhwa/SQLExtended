using System;

namespace SQLExtended.Monitoring.AlwaysOn
{

    /// <summary>
    /// Per-replica transport health from the <c>SQLServer:Availability Replica</c> counter object.
    ///
    /// Flow control is the metric here. When the log send queue is capped by the transport rather than by disk or
    /// network throughput, SQL Server throttles sends and accumulates flow-control time — a saturated link shows up
    /// here long before it shows up as a synchronization-health change.
    /// </summary>
    internal sealed class AgTransportRow : AgRowBase
    {
        public string Key => Instance ?? "";

        /// <summary>The counter object's instance name, as reported. Format varies by release, so it is shown verbatim.</summary>
        public string Instance { get; set; }

        private double? _bytesSentToReplicaPerSec; public double? BytesSentToReplicaPerSec { get => _bytesSentToReplicaPerSec; set => Set(ref _bytesSentToReplicaPerSec, value); }
        private double? _bytesSentToTransportPerSec; public double? BytesSentToTransportPerSec { get => _bytesSentToTransportPerSec; set => Set(ref _bytesSentToTransportPerSec, value); }
        private double? _bytesReceivedFromReplicaPerSec; public double? BytesReceivedFromReplicaPerSec { get => _bytesReceivedFromReplicaPerSec; set => Set(ref _bytesReceivedFromReplicaPerSec, value); }
        private double? _sendsToReplicaPerSec; public double? SendsToReplicaPerSec { get => _sendsToReplicaPerSec; set => Set(ref _sendsToReplicaPerSec, value); }
        private double? _receivesFromReplicaPerSec; public double? ReceivesFromReplicaPerSec { get => _receivesFromReplicaPerSec; set => Set(ref _receivesFromReplicaPerSec, value); }
        private double? _resentMessagesPerSec; public double? ResentMessagesPerSec { get => _resentMessagesPerSec; set { Set(ref _resentMessagesPerSec, value); Raise(nameof(IsWarning)); } }
        private double? _flowControlPerSec; public double? FlowControlPerSec { get => _flowControlPerSec; set { Set(ref _flowControlPerSec, value); Raise(nameof(IsWarning)); } }
        private double? _flowControlTimeMsPerSec; public double? FlowControlTimeMsPerSec { get => _flowControlTimeMsPerSec; set { Set(ref _flowControlTimeMsPerSec, value); Raise(nameof(IsWarning)); } }

        /// <summary>
        /// Amber once a meaningful fraction of each second is spent in flow control, or once messages are being
        /// resent — both mean the link, not the workload, is setting the pace.
        /// </summary>
        public bool IsWarning => FlowControlTimeMsPerSec.GetValueOrDefault() > 100d || ResentMessagesPerSec.GetValueOrDefault() > 0d;
    }
}
