using System;

namespace SQLExtended.Monitoring.AlwaysOn
{

    /// <summary>A cluster network, from sys.dm_hadr_cluster_networks. Multi-subnet AGs live or die by these.</summary>
    internal sealed class AgClusterNetworkRow : AgRowBase
    {
        public string Key => $"{MemberName}|{NetworkSubnetIp}|{PrefixLength}";

        public string MemberName { get; set; }
        public string NetworkSubnetIp { get; set; }
        public int? PrefixLength { get; set; }

        private string _subnetMask; public string NetworkSubnetMask { get => _subnetMask; set => Set(ref _subnetMask, value); }
        private bool? _isPublic; public bool? IsPublic { get => _isPublic; set => Set(ref _isPublic, value); }
        private bool? _isIpv4; public bool? IsIpv4 { get => _isIpv4; set => Set(ref _isIpv4, value); }
    }
}
