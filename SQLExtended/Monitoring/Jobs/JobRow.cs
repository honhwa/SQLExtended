using System;

namespace SQLExtended.Monitoring.Jobs
{

    /// <summary>
    /// One Agent job: static metadata from sysjobs, live state from sysjobactivity, and last/average run
    /// figures from sysjobhistory. Assembled by <see cref="JobQueryService"/> from three result sets keyed
    /// on job_id.
    /// </summary>
    internal sealed class JobRow : JobRowBase
    {
        public Guid JobId { get; set; }
        public string Key => JobId.ToString();

        /// <summary>
        /// Notifying, and copied by the merge, even though rows are keyed on job_id: a job renamed on the server keeps
        /// the same id, so a plain auto-property would leave the grid showing the old name until SSMS restarted.
        /// </summary>
        private string _name; public string Name { get => _name; set => Set(ref _name, value); }

        // --- sysjobs metadata ---
        private bool _isEnabled; public bool IsEnabled { get => _isEnabled; set => Set(ref _isEnabled, value); }
        private string _category; public string Category { get => _category; set => Set(ref _category, value); }
        private string _owner; public string Owner { get => _owner; set => Set(ref _owner, value); }
        private string _description; public string Description { get => _description; set => Set(ref _description, value); }
        private DateTime? _dateCreated; public DateTime? DateCreated { get => _dateCreated; set => Set(ref _dateCreated, value); }
        private int _stepCount; public int StepCount { get => _stepCount; set { Set(ref _stepCount, value); Raise(nameof(CurrentStep)); } }

        /// <summary>
        /// The job's category is on the hidden list (SSRS subscriptions by default). Set by the query service from
        /// the configured list; the grid's CollectionView filter reads it, so toggling visibility costs no round trip.
        /// </summary>
        private bool _isHiddenCategory; public bool IsHiddenCategory { get => _isHiddenCategory; set => Set(ref _isHiddenCategory, value); }

        /// <summary>Operator notified on the job's e-mail notification, and the address it would go to.</summary>
        private string _notifyOperator; public string NotifyOperator { get => _notifyOperator; set { Set(ref _notifyOperator, value); Raise(nameof(NotificationEmail)); } }
        private string _notifyEmailAddress; public string NotifyEmailAddress { get => _notifyEmailAddress; set { Set(ref _notifyEmailAddress, value); Raise(nameof(NotificationEmail)); } }

        /// <summary>
        /// sysjobs.notify_level_email: 0 never, 1 on success, 2 on failure, 3 always. An operator with level 0
        /// is configured but will never be mailed, which is worth showing rather than hiding.
        /// </summary>
        private int _notifyLevelEmail; public int NotifyLevelEmail { get => _notifyLevelEmail; set { Set(ref _notifyLevelEmail, value); Raise(nameof(NotificationEmail)); } }

        /// <summary>The notification column: address plus when it fires, or blank when no operator is set.</summary>
        public string NotificationEmail
        {
            get
            {
                string target = !string.IsNullOrWhiteSpace(NotifyEmailAddress) ? NotifyEmailAddress : NotifyOperator;
                if (string.IsNullOrWhiteSpace(target)) return null;

                switch (NotifyLevelEmail)
                {
                    case 1: return target + " (on success)";
                    case 2: return target + " (on failure)";
                    case 3: return target + " (always)";
                    default: return target + " (never — notify level 0)";
                }
            }
        }

        // --- sysjobactivity: live state ---
        private DateTime? _startExecutionDate; public DateTime? StartExecutionDate { get => _startExecutionDate; set { Set(ref _startExecutionDate, value); Raise(nameof(IsRunning)); Raise(nameof(Status)); } }
        private DateTime? _stopExecutionDate; public DateTime? StopExecutionDate { get => _stopExecutionDate; set { Set(ref _stopExecutionDate, value); Raise(nameof(IsRunning)); Raise(nameof(Status)); } }
        private DateTime? _nextRunDate; public DateTime? NextRunDate { get => _nextRunDate; set => Set(ref _nextRunDate, value); }
        private int? _currentStepId; public int? CurrentStepId { get => _currentStepId; set { Set(ref _currentStepId, value); Raise(nameof(CurrentStep)); } }
        private string _currentStepName; public string CurrentStepName { get => _currentStepName; set { Set(ref _currentStepName, value); Raise(nameof(CurrentStep)); } }

        /// <summary>
        /// Seconds the current execution has been running, computed server-side against the server's own clock
        /// (<c>GETDATE()</c>) rather than the client's — the two can differ by minutes across time zones or drift,
        /// and a negative elapsed reads as a bug.
        /// </summary>
        private int? _elapsedSeconds; public int? ElapsedSeconds { get => _elapsedSeconds; set => Set(ref _elapsedSeconds, value); }

        public bool IsRunning => StartExecutionDate != null && StopExecutionDate == null;

        /// <summary>"3 of 7 — Load staging", or blank when the job is not running.</summary>
        public string CurrentStep
        {
            get
            {
                if (!IsRunning || CurrentStepId == null) return null;
                string position = StepCount > 0 ? $"{CurrentStepId} of {StepCount}" : CurrentStepId.ToString();
                return string.IsNullOrWhiteSpace(CurrentStepName) ? position : $"{position} — {CurrentStepName}";
            }
        }

        /// <summary>
        /// Display status. Deliberately not taken from sysjobactivity alone: a disabled job with a schedule still
        /// has activity rows, and reading "Idle" next to a job that will never fire is misleading.
        /// </summary>
        public string Status
        {
            get
            {
                if (IsRunning) return "Running";
                return IsEnabled ? "Idle" : "Disabled";
            }
        }

        // --- sysjobhistory: last run and average ---
        private JobRunOutcome _lastRunOutcome = JobRunOutcome.Unknown;
        public JobRunOutcome LastRunOutcome { get => _lastRunOutcome; set { Set(ref _lastRunOutcome, value); Raise(nameof(LastRunOutcomeText)); Raise(nameof(IsFailed)); Raise(nameof(IsWarning)); } }

        private DateTime? _lastRunDate; public DateTime? LastRunDate { get => _lastRunDate; set => Set(ref _lastRunDate, value); }
        private int? _lastRunDurationSeconds; public int? LastRunDurationSeconds { get => _lastRunDurationSeconds; set => Set(ref _lastRunDurationSeconds, value); }
        private double? _averageDurationSeconds; public double? AverageDurationSeconds { get => _averageDurationSeconds; set => Set(ref _averageDurationSeconds, value); }
        private string _lastRunMessage; public string LastRunMessage { get => _lastRunMessage; set => Set(ref _lastRunMessage, value); }

        public string LastRunOutcomeText => OutcomeText(LastRunOutcome);

        /// <summary>Red row tint — the job's last run failed. Picked up by DarkGridRow's IsFailed trigger.</summary>
        public bool IsFailed => LastRunOutcome == JobRunOutcome.Failed;

        /// <summary>Amber row tint — retried or cancelled. Mutually exclusive with <see cref="IsFailed"/>.</summary>
        public bool IsWarning => !IsFailed && (LastRunOutcome == JobRunOutcome.Retry || LastRunOutcome == JobRunOutcome.Cancelled);

        internal static string OutcomeText(JobRunOutcome outcome)
        {
            switch (outcome)
            {
                case JobRunOutcome.Failed: return "Failed";
                case JobRunOutcome.Succeeded: return "Succeeded";
                case JobRunOutcome.Retry: return "Retry";
                case JobRunOutcome.Cancelled: return "Cancelled";
                case JobRunOutcome.InProgress: return "In progress";
                default: return null;
            }
        }
    }
}
