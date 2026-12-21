using System;

namespace SQLExtended.Monitoring.Replication
{

    /// <summary>
    /// Shared decoding for the numeric columns the distribution database uses instead of descriptive ones. Kept
    /// separate from the rows so it can be unit tested without SqlClient or WPF, the same split the Agent Jobs
    /// dashboard uses for <c>JobValueParser</c>.
    /// </summary>
    internal static class ReplValueParser
    {
        public static ReplRunStatus ToRunStatus(int? runStatus)
        {
            switch (runStatus)
            {
                case 1: return ReplRunStatus.Starting;
                case 2: return ReplRunStatus.Succeeded;
                case 3: return ReplRunStatus.InProgress;
                case 4: return ReplRunStatus.Idle;
                case 5: return ReplRunStatus.Retrying;
                case 6: return ReplRunStatus.Failed;
                default: return ReplRunStatus.Unknown;
            }
        }

        public static string Describe(ReplRunStatus status)
        {
            switch (status)
            {
                case ReplRunStatus.Starting: return "Starting";
                case ReplRunStatus.Succeeded: return "Succeeded";
                case ReplRunStatus.InProgress: return "Running";
                case ReplRunStatus.Idle: return "Idle";
                case ReplRunStatus.Retrying: return "Retrying";
                case ReplRunStatus.Failed: return "Failed";
                default: return null;
            }
        }

        /// <summary>MSpublications.publication_type: 0 transactional, 1 snapshot, 2 merge.</summary>
        public static string DescribePublicationType(int? type)
        {
            switch (type)
            {
                case 0: return "Transactional";
                case 1: return "Snapshot";
                case 2: return "Merge";
                default: return null;
            }
        }

        /// <summary>MSsubscriptions.subscription_type: 0 push, 1 pull, 2 anonymous.</summary>
        public static string DescribeSubscriptionType(int? type)
        {
            switch (type)
            {
                case 0: return "Push";
                case 1: return "Pull";
                case 2: return "Anonymous";
                default: return null;
            }
        }

        /// <summary>
        /// MSsubscriptions.status: 0 inactive, 1 subscribed, 2 active. "Inactive" is the one that matters — the
        /// expiry job deactivates a subscription that has gone past the distribution retention period, and it then
        /// needs reinitializing rather than restarting.
        /// </summary>
        public static string DescribeSubscriptionStatus(int? status)
        {
            switch (status)
            {
                case 0: return "Inactive";
                case 1: return "Subscribed";
                case 2: return "Active";
                default: return null;
            }
        }

        /// <summary>MSsubscriptions.sync_type: 1 automatic, 2 none, 3 replication support only, …</summary>
        public static string DescribeSyncType(int? type)
        {
            switch (type)
            {
                case 1: return "Automatic";
                case 2: return "None";
                case 3: return "Support only";
                case 4: return "Initialize with backup";
                case 5: return "Initialize from LSN";
                default: return null;
            }
        }

        /// <summary>
        /// MSpublications.retention_period_unit: 0 hours, 1 days, 2 weeks, 3 months. Converted to hours so the
        /// expiry checks have one unit to reason in.
        /// </summary>
        public static double? RetentionHours(int? retention, int? unit)
        {
            if (retention == null) return null;

            switch (unit)
            {
                case 0: return retention.Value;
                case 1: return retention.Value * 24d;
                case 2: return retention.Value * 24d * 7d;
                case 3: return retention.Value * 24d * 30d;
                default: return retention.Value * 24d;   // publication retention is in days when the unit is absent
            }
        }
    }
}
