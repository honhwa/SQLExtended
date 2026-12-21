using System;

namespace SQLExtended.Monitoring.AlwaysOn
{

    // -------------------------------------------------------------------------------------------------------
    // Diagnostics
    // -------------------------------------------------------------------------------------------------------

    /// <summary>How badly a diagnostic finding wants attention. Ordered so a plain sort puts the worst first.</summary>
    internal enum AgIssueSeverity
    {
        Critical = 0,
        Warning = 1,
        Information = 2
    }
}
