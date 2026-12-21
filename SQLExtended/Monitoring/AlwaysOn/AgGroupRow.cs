using System;

namespace SQLExtended.Monitoring.AlwaysOn
{

    /// <summary>One availability group, from sys.availability_groups + sys.dm_hadr_availability_group_states.</summary>
    internal sealed class AgGroupRow : AgRowBase
    {
        public Guid GroupId { get; set; }

        private string _name; public string Name { get => _name; set => Set(ref _name, value); }
        private string _primaryReplica; public string PrimaryReplica { get => _primaryReplica; set => Set(ref _primaryReplica, value); }
        private string _syncHealth; public string SynchronizationHealth { get => _syncHealth; set => Set(ref _syncHealth, value); }
        private string _clusterType; public string ClusterType { get => _clusterType; set => Set(ref _clusterType, value); }
        private string _backupPreference; public string AutomatedBackupPreference { get => _backupPreference; set => Set(ref _backupPreference, value); }
        private string _primaryRecoveryHealth; public string PrimaryRecoveryHealth { get => _primaryRecoveryHealth; set => Set(ref _primaryRecoveryHealth, value); }
        private int? _requiredSyncSecondaries; public int? RequiredSynchronizedSecondaries { get => _requiredSyncSecondaries; set => Set(ref _requiredSyncSecondaries, value); }
        private int? _failureConditionLevel; public int? FailureConditionLevel { get => _failureConditionLevel; set => Set(ref _failureConditionLevel, value); }
        private int? _healthCheckTimeout;
        public int? HealthCheckTimeout
        {
            get => _healthCheckTimeout;
            set { Set(ref _healthCheckTimeout, value); Raise(nameof(HealthCheckTimeoutText)); }
        }

        /// <summary>
        /// <c>health_check_timeout</c> for display. The column is in <b>milliseconds</b> and the setting is discussed,
        /// documented and changed in seconds (<c>HEALTH_CHECK_TIMEOUT = 30000</c> being the 30-second default), so the
        /// raw number is shown alongside the seconds rather than instead of them — a card reading "30000" invites the
        /// reader to take it for seconds, and being out by a factor of a thousand on a failover threshold matters.
        /// </summary>
        public string HealthCheckTimeoutText =>
            _healthCheckTimeout == null ? null : $"{_healthCheckTimeout.Value / 1000d:0.##} s  ({_healthCheckTimeout.Value:N0} ms)";

        private bool _isDistributed; public bool IsDistributed { get => _isDistributed; set => Set(ref _isDistributed, value); }

        // Rolled up from the replica/database collections so the overview cards can show counts without re-querying.
        private int _replicaCount; public int ReplicaCount { get => _replicaCount; set => Set(ref _replicaCount, value); }
        private int _databaseCount; public int DatabaseCount { get => _databaseCount; set => Set(ref _databaseCount, value); }
        private int _unhealthyCount; public int UnhealthyCount { get => _unhealthyCount; set => Set(ref _unhealthyCount, value); }
        private int _warningCount; public int WarningCount { get => _warningCount; set => Set(ref _warningCount, value); }
    }
}
