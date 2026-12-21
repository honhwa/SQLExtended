using System;

namespace SQLExtended.Monitoring.AlwaysOn
{

    // -------------------------------------------------------------------------------------------------------
    // Cluster and quorum
    // -------------------------------------------------------------------------------------------------------

    /// <summary>
    /// The cluster hosting this instance, from sys.dm_hadr_cluster. One row, or none at all when cluster_type is
    /// NONE (a read-scale AG) — which is a valid configuration, not a fault.
    /// </summary>
    internal sealed class AgClusterInfo
    {
        public string ClusterName { get; set; }
        public string QuorumType { get; set; }
        public string QuorumState { get; set; }

        /// <summary>Anything other than NORMAL_QUORUM means the cluster is one failure from going offline.</summary>
        public bool IsQuorumHealthy => AgReplicaRow.IsState(QuorumState, "NORMAL_QUORUM");
    }
}
