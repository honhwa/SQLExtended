using System;
using System.Collections.Generic;

namespace SQLExtended.Monitoring.AlwaysOn
{

    /// <summary>
    /// One database on one replica, from sys.dm_hadr_database_replica_states joined to
    /// sys.dm_hadr_database_replica_cluster_states (which is what supplies the database name for
    /// remote replicas — DB_NAME() only resolves locally).
    /// </summary>
    internal sealed class AgDatabaseRow : AgRowBase
    {
        public string Key => $"{AgName}|{ReplicaServerName}|{DatabaseName}";

        public string AgName { get; set; }
        public string ReplicaServerName { get; set; }
        public string DatabaseName { get; set; }

        private bool _isPrimaryReplica; public bool IsPrimaryReplica { get => _isPrimaryReplica; set => Set(ref _isPrimaryReplica, value); }
        private string _availabilityMode; public string AvailabilityMode { get => _availabilityMode; set => Set(ref _availabilityMode, value); }
        private bool _isLocal; public bool IsLocal { get => _isLocal; set => Set(ref _isLocal, value); }
        private string _syncState; public string SynchronizationState { get => _syncState; set => Set(ref _syncState, value); }
        private string _syncHealth; public string SynchronizationHealth { get => _syncHealth; set => Set(ref _syncHealth, value); }
        private string _databaseState; public string DatabaseState { get => _databaseState; set => Set(ref _databaseState, value); }
        private string _suspendReason; public string SuspendReason { get => _suspendReason; set => Set(ref _suspendReason, value); }
        private bool? _isSuspended; public bool? IsSuspended { get => _isSuspended; set => Set(ref _isSuspended, value); }
        private bool? _isFailoverReady; public bool? IsFailoverReady { get => _isFailoverReady; set => Set(ref _isFailoverReady, value); }

        /// <summary>
        /// From dm_hadr_database_replica_cluster_states. A database can be in the availability group's configuration
        /// yet not joined on this replica — it is then not being protected at all, and no synchronization state says so.
        /// </summary>
        private bool? _isDatabaseJoined; public bool? IsDatabaseJoined { get => _isDatabaseJoined; set => Set(ref _isDatabaseJoined, value); }

        private long? _logSendQueueKb; public long? LogSendQueueKb { get => _logSendQueueKb; set { Set(ref _logSendQueueKb, value); Raise(nameof(EstimatedDataLossSeconds)); } }
        private long? _logSendRateKbSec; public long? LogSendRateKbSec { get => _logSendRateKbSec; set { Set(ref _logSendRateKbSec, value); Raise(nameof(EstimatedDataLossSeconds)); } }
        private long? _redoQueueKb; public long? RedoQueueKb { get => _redoQueueKb; set { Set(ref _redoQueueKb, value); Raise(nameof(EstimatedRecoverySeconds)); } }
        private long? _redoRateKbSec; public long? RedoRateKbSec { get => _redoRateKbSec; set { Set(ref _redoRateKbSec, value); Raise(nameof(EstimatedRecoverySeconds)); } }
        private long? _filestreamSendRateKbSec; public long? FilestreamSendRateKbSec { get => _filestreamSendRateKbSec; set => Set(ref _filestreamSendRateKbSec, value); }
        private long? _secondaryLagSeconds; public long? SecondaryLagSeconds { get => _secondaryLagSeconds; set => Set(ref _secondaryLagSeconds, value); }
        private DateTime? _lastCommitTime; public DateTime? LastCommitTime { get => _lastCommitTime; set => Set(ref _lastCommitTime, value); }

        private string _endOfLogLsn; public string EndOfLogLsn { get => _endOfLogLsn; set => Set(ref _endOfLogLsn, value); }
        private string _lastHardenedLsn; public string LastHardenedLsn { get => _lastHardenedLsn; set => Set(ref _lastHardenedLsn, value); }
        private string _lastRedoneLsn; public string LastRedoneLsn { get => _lastRedoneLsn; set => Set(ref _lastRedoneLsn, value); }

        /// <summary>
        /// RPO estimate: how long the send queue would take to drain at the current send rate. This is the
        /// number that matters after an unplanned failover — it is the data you would lose.
        /// </summary>
        public double? EstimatedDataLossSeconds => LogSendRateKbSec.GetValueOrDefault() > 0 ? LogSendQueueKb / (double)LogSendRateKbSec : null;

        /// <summary>RTO estimate: how long the redo queue would take to drain at the current redo rate.</summary>
        public double? EstimatedRecoverySeconds => RedoRateKbSec.GetValueOrDefault() > 0 ? RedoQueueKb / (double)RedoRateKbSec : null;

        // Same NULL rule as AgReplicaRow: from a secondary, remote replicas' database rows report NULL states.
        public bool IsUnhealthy => IsSuspended == true
                                || AgReplicaRow.IsBadState(SynchronizationHealth, "HEALTHY", "PARTIALLY_HEALTHY")
                                || AgReplicaRow.IsBadState(DatabaseState, "ONLINE")
                                || AgReplicaRow.IsBadState(SynchronizationState, "SYNCHRONIZED", "SYNCHRONIZING");

        /// <summary>
        /// Amber. SYNCHRONIZING only counts when the replica is SYNCHRONOUS_COMMIT — on an asynchronous replica it
        /// is the normal steady state, and tinting every async secondary would drain the colour of meaning. Same
        /// reasoning for is_failover_ready, which is permanently 0 on async replicas and only tells you something
        /// on a synchronous one.
        /// </summary>
        public bool IsWarning
        {
            get
            {
                if (IsUnhealthy) return false;
                if (AgReplicaRow.IsState(SynchronizationHealth, "PARTIALLY_HEALTHY")) return true;

                bool isSynchronous = AgReplicaRow.IsState(AvailabilityMode, "SYNCHRONOUS_COMMIT");
                if (!isSynchronous) return false;

                return AgReplicaRow.IsState(SynchronizationState, "SYNCHRONIZING")
                    || IsFailoverReady == false && !IsPrimaryReplica;
            }
        }

        /// <summary>Rolling sample buffers backing the queue sparklines. Owned by <see cref="AgHistory"/>.</summary>
        public IReadOnlyList<double> SendQueueHistory { get; internal set; }
        public IReadOnlyList<double> RedoQueueHistory { get; internal set; }

        internal void RaiseHistoryChanged() { Raise(nameof(SendQueueHistory)); Raise(nameof(RedoQueueHistory)); }
    }
}
