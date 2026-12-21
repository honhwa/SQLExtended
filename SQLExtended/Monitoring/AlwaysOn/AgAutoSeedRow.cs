using System;

namespace SQLExtended.Monitoring.AlwaysOn
{

    /// <summary>A seeding attempt and its outcome, from sys.dm_hadr_automatic_seeding (SQL 2016+).</summary>
    internal sealed class AgAutoSeedRow : AgRowBase
    {
        public string Key => $"{AgName}|{DatabaseName}|{StartTime:O}";

        public string AgName { get; set; }
        public string DatabaseName { get; set; }
        public DateTime? StartTime { get; set; }

        private DateTime? _completionTime; public DateTime? CompletionTime { get => _completionTime; set => Set(ref _completionTime, value); }
        private string _currentState; public string CurrentState { get => _currentState; set => Set(ref _currentState, value); }
        private bool _performedSeeding; public bool PerformedSeeding { get => _performedSeeding; set => Set(ref _performedSeeding, value); }
        private bool _isSource; public bool IsSource { get => _isSource; set => Set(ref _isSource, value); }
        private string _failureState; public string FailureState { get => _failureState; set => Set(ref _failureState, value); }
        private int? _errorCode; public int? ErrorCode { get => _errorCode; set => Set(ref _errorCode, value); }
        private int _attempts; public int NumberOfAttempts { get => _attempts; set => Set(ref _attempts, value); }

        /// <summary>
        /// This attempt recorded a failure. It is a property of the <em>attempt</em>, not of the database: the DMV is a
        /// history table, so a seed that failed once and succeeded on the retry leaves this true on the older row for as
        /// long as the rows live. Whether the failure still matters is <see cref="AgDiagnostics"/>'s call — see
        /// CheckSeeding, which judges only the newest attempt per database and wants current state as the evidence.
        /// </summary>
        public bool IsFailed => ErrorCode.GetValueOrDefault() != 0 || !string.IsNullOrEmpty(FailureState) && !FailureState.Equals("NO_FAILURE", StringComparison.OrdinalIgnoreCase);

        /// <summary>The attempt finished and seeded — current_state is COMPLETED. Compared case-insensitively, so a
        /// release that changes the casing cannot turn a completed seed back into an open failure.</summary>
        public bool IsCompleted => !string.IsNullOrEmpty(CurrentState) && CurrentState.Equals("COMPLETED", StringComparison.OrdinalIgnoreCase);
    }
}
