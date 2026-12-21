using System;

namespace SQLExtended.Monitoring.AlwaysOn
{

    /// <summary>
    /// One quorum voter, from sys.dm_hadr_cluster_members. The vote count is the point: a member that is DOWN
    /// while holding a vote is what turns a single node failure into a whole-cluster outage.
    /// </summary>
    internal sealed class AgClusterMemberRow : AgRowBase
    {
        public string Key => MemberName ?? "";
        public string MemberName { get; set; }

        private string _memberType; public string MemberType { get => _memberType; set => Set(ref _memberType, value); }
        private string _memberState; public string MemberState { get => _memberState; set => Set(ref _memberState, value); }
        private int? _quorumVotes; public int? QuorumVotes { get => _quorumVotes; set => Set(ref _quorumVotes, value); }

        /// <summary>UP is the only healthy member state; DOWN and everything else is a hard problem.</summary>
        public bool IsUnhealthy => AgReplicaRow.IsBadState(MemberState, "UP");
    }
}
