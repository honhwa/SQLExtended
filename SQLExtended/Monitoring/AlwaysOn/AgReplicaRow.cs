using System;

namespace SQLExtended.Monitoring.AlwaysOn
{

    /// <summary>One replica in a group, from sys.availability_replicas + sys.dm_hadr_availability_replica_states.</summary>
    internal sealed class AgReplicaRow : AgRowBase
    {
        public string Key => $"{AgName}|{ReplicaServerName}";

        public string AgName { get; set; }
        public string ReplicaServerName { get; set; }

        private string _role; public string Role { get => _role; set => Set(ref _role, value); }
        private string _availabilityMode; public string AvailabilityMode { get => _availabilityMode; set => Set(ref _availabilityMode, value); }
        private string _failoverMode; public string FailoverMode { get => _failoverMode; set => Set(ref _failoverMode, value); }
        private string _operationalState; public string OperationalState { get => _operationalState; set => Set(ref _operationalState, value); }
        private string _connectedState; public string ConnectedState { get => _connectedState; set => Set(ref _connectedState, value); }
        private string _syncHealth; public string SynchronizationHealth { get => _syncHealth; set => Set(ref _syncHealth, value); }
        private string _recoveryHealth; public string RecoveryHealth { get => _recoveryHealth; set => Set(ref _recoveryHealth, value); }
        private string _seedingMode; public string SeedingMode { get => _seedingMode; set => Set(ref _seedingMode, value); }
        private string _readableSecondary; public string ReadableSecondary { get => _readableSecondary; set => Set(ref _readableSecondary, value); }
        private int? _backupPriority; public int? BackupPriority { get => _backupPriority; set => Set(ref _backupPriority, value); }
        private string _endpointUrl; public string EndpointUrl { get => _endpointUrl; set => Set(ref _endpointUrl, value); }
        private bool _isLocal; public bool IsLocal { get => _isLocal; set => Set(ref _isLocal, value); }
        private int? _sessionTimeout; public int? SessionTimeoutSeconds { get => _sessionTimeout; set => Set(ref _sessionTimeout, value); }

        // Routing URLs live on the replica rather than only on the routing list, because the classic read-intent
        // failure is a replica that is *in* someone's routing list with no URL of its own — which routes nowhere.
        private string _readOnlyRoutingUrl; public string ReadOnlyRoutingUrl { get => _readOnlyRoutingUrl; set => Set(ref _readOnlyRoutingUrl, value); }
        private string _readWriteRoutingUrl; public string ReadWriteRoutingUrl { get => _readWriteRoutingUrl; set => Set(ref _readWriteRoutingUrl, value); }

        private int? _lastConnectErrorNumber; public int? LastConnectErrorNumber { get => _lastConnectErrorNumber; set => Set(ref _lastConnectErrorNumber, value); }
        private string _lastConnectError; public string LastConnectErrorDescription { get => _lastConnectError; set => Set(ref _lastConnectError, value); }
        private DateTime? _lastConnectErrorTime; public DateTime? LastConnectErrorTimestamp { get => _lastConnectErrorTime; set => Set(ref _lastConnectErrorTime, value); }

        /// <summary>
        /// Hard problems only — red. PARTIALLY_HEALTHY and the transitional operational states are handled by
        /// <see cref="IsWarning"/> instead, so a replica mid-transition does not read the same as one that is down.
        /// </summary>
        public bool IsUnhealthy => IsBadState(SynchronizationHealth, "HEALTHY", "PARTIALLY_HEALTHY")
                                || IsBadState(ConnectedState, "CONNECTED")
                                || IsBadState(OperationalState, "ONLINE", "PENDING", "PENDING_FAILOVER", "ONLINE_IN_PROGRESS");

        /// <summary>Degraded or in transition but not broken — amber. Mutually exclusive with <see cref="IsUnhealthy"/>.</summary>
        public bool IsWarning => !IsUnhealthy
                              && (IsState(SynchronizationHealth, "PARTIALLY_HEALTHY")
                               || IsState(OperationalState, "PENDING", "PENDING_FAILOVER", "ONLINE_IN_PROGRESS")
                               || IsState(Role, "RESOLVING"));

        /// <summary>
        /// True only when a state is reported AND is not one of its acceptable values.
        ///
        /// The NULL case matters: several of these columns are only populated for replicas local to the instance
        /// being queried. Connected to a secondary, the primary's operational_state_desc and connected_state_desc
        /// both come back NULL — that means "not visible from this vantage point", not "bad", and treating it as
        /// bad flags a perfectly healthy primary on every group.
        /// </summary>
        internal static bool IsBadState(string desc, params string[] acceptableValues)
        {
            if (string.IsNullOrWhiteSpace(desc)) return false;
            return !IsState(desc, acceptableValues);
        }

        /// <summary>True when the state is reported and matches one of <paramref name="values"/>. Null never matches.</summary>
        internal static bool IsState(string desc, params string[] values)
        {
            if (string.IsNullOrWhiteSpace(desc)) return false;

            foreach (var value in values)
                if (string.Equals(desc, value, StringComparison.OrdinalIgnoreCase)) return true;

            return false;
        }
    }
}
