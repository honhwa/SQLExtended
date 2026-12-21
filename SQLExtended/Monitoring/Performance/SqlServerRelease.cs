using System;
using System.Collections.Generic;

namespace SQLExtended.Monitoring.Performance
{

    /// <summary>One major release, its lifecycle dates, and every build listed under it.</summary>
    internal sealed class SqlServerRelease
    {
        public string Key { get; set; }
        public string Name { get; set; }
        public string Codename { get; set; }
        public string RtmBuild { get; set; }
        public DateTime? Released { get; set; }
        public DateTime? MainstreamSupportEnd { get; set; }
        public DateTime? ExtendedSupportEnd { get; set; }

        /// <summary>Descending by build number — newest first, as the source page lists them.</summary>
        public List<SqlServerBuild> Builds { get; } = new List<SqlServerBuild>();

        /// <summary>The highest build known for this release, whatever kind it is.</summary>
        public SqlServerBuild LatestBuild { get; set; }

        /// <summary>The highest cumulative update known for this release. Null for releases that predate CUs.</summary>
        public SqlServerBuild LatestCumulativeUpdate { get; set; }
    }
}
