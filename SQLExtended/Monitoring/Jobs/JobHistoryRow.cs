using System;

namespace SQLExtended.Monitoring.Jobs
{

    /// <summary>One row of msdb.dbo.sysjobhistory — a job-level summary (step 0) or an individual step's run.</summary>
    internal sealed class JobHistoryRow
    {
        public DateTime? RunDate { get; set; }
        public int StepId { get; set; }
        public string StepName { get; set; }
        public JobRunOutcome RunStatus { get; set; } = JobRunOutcome.Unknown;
        public int DurationSeconds { get; set; }
        public int RetriesAttempted { get; set; }
        public string ServerName { get; set; }
        public string Message { get; set; }

        /// <summary>Step 0 is the job-level summary row Agent writes after the last step.</summary>
        public bool IsJobSummary => StepId == 0;

        public string StepLabel => IsJobSummary ? "(job outcome)" : $"{StepId} — {StepName}";
        public string RunStatusText => JobRow.OutcomeText(RunStatus);
        public bool IsFailed => RunStatus == JobRunOutcome.Failed;
        public bool IsWarning => !IsFailed && (RunStatus == JobRunOutcome.Retry || RunStatus == JobRunOutcome.Cancelled);
    }
}
