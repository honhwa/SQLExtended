using System;

namespace SQLExtended.Monitoring.AlwaysOn
{

    /// <summary>
    /// One entry of one replica's read-only routing list, from sys.availability_read_only_routing_lists.
    /// Read-intent connections are routed in priority order, so the order is the interesting part.
    /// </summary>
    internal sealed class AgRoutingRow : AgRowBase
    {
        public string Key => $"{AgName}|{SourceReplica}|{RoutingPriority}|{TargetReplica}";

        public string AgName { get; set; }
        public string SourceReplica { get; set; }
        public int RoutingPriority { get; set; }
        public string TargetReplica { get; set; }

        private string _targetReadableSecondary; public string TargetReadableSecondary { get => _targetReadableSecondary; set => Set(ref _targetReadableSecondary, value); }
        private string _targetRole; public string TargetRole { get => _targetRole; set => Set(ref _targetRole, value); }
        private string _readOnlyRoutingUrl; public string ReadOnlyRoutingUrl { get => _readOnlyRoutingUrl; set => Set(ref _readOnlyRoutingUrl, value); }
        private string _readWriteRoutingUrl; public string ReadWriteRoutingUrl { get => _readWriteRoutingUrl; set => Set(ref _readWriteRoutingUrl, value); }

        /// <summary>
        /// A routing target with no read_only_routing_url never receives a routed connection — the list looks
        /// configured and silently does nothing, which is the failure mode worth colouring.
        /// </summary>
        public bool IsWarning => string.IsNullOrWhiteSpace(ReadOnlyRoutingUrl)
                              || AgReplicaRow.IsState(TargetReadableSecondary, "NO");
    }
}
