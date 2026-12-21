using System;

namespace SQLExtended.Monitoring.Jobs
{

    /// <summary>One step of a job, from msdb.dbo.sysjobsteps. Loaded on demand for the selected job.</summary>
    internal sealed class JobStepRow
    {
        public int StepId { get; set; }
        public string StepName { get; set; }
        public string Subsystem { get; set; }
        public string DatabaseName { get; set; }
        public string ProxyName { get; set; }
        public string OnSuccessAction { get; set; }
        public string OnFailAction { get; set; }
        public int RetryAttempts { get; set; }
        public int RetryIntervalMinutes { get; set; }
        public string Command { get; set; }

        public JobRunOutcome LastRunOutcome { get; set; } = JobRunOutcome.Unknown;
        public DateTime? LastRunDate { get; set; }
        public int? LastRunDurationSeconds { get; set; }

        public string LastRunOutcomeText => JobRow.OutcomeText(LastRunOutcome);
        public bool IsFailed => LastRunOutcome == JobRunOutcome.Failed;
        public bool IsWarning => !IsFailed && (LastRunOutcome == JobRunOutcome.Retry || LastRunOutcome == JobRunOutcome.Cancelled);
    }
}
