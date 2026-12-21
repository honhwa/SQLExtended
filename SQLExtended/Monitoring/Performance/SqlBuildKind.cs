using System;

namespace SQLExtended.Monitoring.Performance
{

    /// <summary>What kind of release a build is. Derived at generation time from the build list's own description.</summary>
    internal enum SqlBuildKind
    {
        Unknown,
        Preview,
        Rtm,
        ServicePack,
        CumulativeUpdate,
        SecurityUpdate,
        FeaturePack,
        Hotfix
    }
}
