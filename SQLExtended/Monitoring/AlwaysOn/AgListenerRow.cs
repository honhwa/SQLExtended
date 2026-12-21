using System;

namespace SQLExtended.Monitoring.AlwaysOn
{

    // -------------------------------------------------------------------------------------------------------
    // Listeners and read-only routing
    // -------------------------------------------------------------------------------------------------------

    /// <summary>
    /// One listener IP, from sys.availability_group_listeners joined to
    /// sys.availability_group_listener_ip_addresses. One row per IP rather than per listener, because a
    /// multi-subnet listener's individual IPs are exactly what goes offline independently.
    /// </summary>
    internal sealed class AgListenerRow : AgRowBase
    {
        public string Key => $"{AgName}|{DnsName}|{IpAddress}";

        public string AgName { get; set; }
        public string DnsName { get; set; }
        public string IpAddress { get; set; }

        private int? _port; public int? Port { get => _port; set => Set(ref _port, value); }
        private string _subnetMask; public string IpSubnetMask { get => _subnetMask; set => Set(ref _subnetMask, value); }
        private string _networkSubnetIp; public string NetworkSubnetIp { get => _networkSubnetIp; set => Set(ref _networkSubnetIp, value); }
        private bool? _isDhcp; public bool? IsDhcp { get => _isDhcp; set => Set(ref _isDhcp, value); }
        private bool? _isConformant; public bool? IsConformant { get => _isConformant; set => Set(ref _isConformant, value); }
        private string _ipConfiguration; public string IpConfigurationFromCluster { get => _ipConfiguration; set => Set(ref _ipConfiguration, value); }
        private int? _state; public int? State { get => _state; set { Set(ref _state, value); Raise(nameof(StateDescription)); Raise(nameof(IsUnhealthy)); Raise(nameof(IsWarning)); } }

        /// <summary>
        /// sys.availability_group_listener_ip_addresses.state has no *_desc companion, so the mapping is here:
        /// <b>0 offline, 1 online</b>, 2 online-pending, 3 failed. Note that 0 is the bad one — the opposite way
        /// round to almost every other state column in these DMVs, and getting it backwards reads as a healthy
        /// listener being down. NULL is "not reported from this instance" — the same vantage-point rule the replica
        /// states follow.
        /// </summary>
        public string StateDescription
        {
            get
            {
                switch (State)
                {
                    case 0: return "OFFLINE";
                    case 1: return "ONLINE";
                    case 2: return "ONLINE_PENDING";
                    case 3: return "FAILED";
                    default: return null;
                }
            }
        }

        /// <summary>An offline or failed listener IP is a client-facing outage even with perfectly healthy replicas.</summary>
        public bool IsUnhealthy => State == 0 || State == 3;

        /// <summary>Mid-transition, or a cluster IP configuration SQL Server does not consider conformant.</summary>
        public bool IsWarning => !IsUnhealthy && (State == 2 || IsConformant == false);
    }
}
