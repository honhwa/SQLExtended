using System;

namespace SQLExtended.Monitoring.AlwaysOn
{

    /// <summary>
    /// A replica's cluster-level view, from sys.dm_hadr_availability_replica_cluster_nodes joined to
    /// sys.dm_hadr_availability_replica_cluster_states. join_state_desc is the piece the replica-state DMVs do not
    /// carry: a replica can look configured yet not be joined to the WSFC group at all.
    /// </summary>
    internal sealed class AgClusterNodeRow : AgRowBase
    {
        // The node name is part of the key, not just a value: a replica hosted on a failover cluster instance has
        // one row per possible owner node, and keying on the replica alone would silently drop all but the first.
        public string Key => $"{AgName}|{ReplicaServerName}|{NodeName}";

        public string AgName { get; set; }
        public string ReplicaServerName { get; set; }
        public string NodeName { get; set; }
        private string _joinState; public string JoinState { get => _joinState; set => Set(ref _joinState, value); }

        /// <summary>NOT_JOINED means this replica is not participating at all — red.</summary>
        public bool IsUnhealthy => AgReplicaRow.IsState(JoinState, "NOT_JOINED");

        /// <summary>
        /// JOINED_STANDALONE_NO_QUORUM and JOINED_FAILOVER_NOT_READY are joined but unable to fail over. Amber:
        /// replication is working, the safety net is not.
        /// </summary>
        public bool IsWarning => !IsUnhealthy && AgReplicaRow.IsState(JoinState, "JOINED_STANDALONE_NO_QUORUM", "JOINED_FAILOVER_NOT_READY");
    }
}
