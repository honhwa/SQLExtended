using System;

namespace SQLExtended.Monitoring.Performance
{

    /// <summary>Where a release sits in its support lifecycle.</summary>
    internal enum SqlSupportPhase
    {
        Unknown,
        Mainstream,
        Extended,
        OutOfSupport
    }
}
