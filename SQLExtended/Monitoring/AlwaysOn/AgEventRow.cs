using System;

namespace SQLExtended.Monitoring.AlwaysOn
{

    /// <summary>An event read out of the AlwaysOn_health extended-event session.</summary>
    internal sealed class AgEventRow
    {
        public DateTime EventTimeUtc { get; set; }
        public string EventName { get; set; }
        public int? ErrorNumber { get; set; }
        public int? Severity { get; set; }
        public int? ErrorState { get; set; }
        public string Message { get; set; }
        public string AgName { get; set; }
        public string DatabaseName { get; set; }
        public string ReplicaServerName { get; set; }

        public DateTime EventTimeLocal => EventTimeUtc.Kind == DateTimeKind.Utc ? EventTimeUtc.ToLocalTime() : DateTime.SpecifyKind(EventTimeUtc, DateTimeKind.Utc).ToLocalTime();

        /// <summary>Severity 16+ is a user-visible error; 20+ is fatal. Drives the row tint on the Errors tab.</summary>
        public bool IsError => Severity.GetValueOrDefault() >= 16 || string.Equals(EventName, "error_reported", StringComparison.OrdinalIgnoreCase)
                            || string.Equals(EventName, "availability_group_lease_expired", StringComparison.OrdinalIgnoreCase);

        /// <summary>Severity 11–15 is a user-correctable condition rather than a failure — amber.</summary>
        public bool IsWarning => !IsError && Severity.GetValueOrDefault() >= 11 && Severity.GetValueOrDefault() <= 15;
    }
}
