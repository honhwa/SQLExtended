using System;

namespace SQLExtended.Monitoring.Performance
{

    /// <summary>
    /// What the build list can say about one server's <c>ProductVersion</c>.
    ///
    /// <para>The distinctions here are the point of the type. "I don't know this build", "I know it and it is the
    /// newest listed" and "it is newer than anything the snapshot lists" are three different answers, and
    /// collapsing any two of them turns an unpatched server into a clean bill of health.</para>
    /// </summary>
    internal sealed class SqlBuildMatch
    {
        /// <summary>The version as reported by the server. Set even when nothing else could be resolved.</summary>
        public SqlVersion Version { get; set; }

        /// <summary>Null when the (major, minor) pair is not a release the snapshot knows — a much newer SQL Server.</summary>
        public SqlServerRelease Release { get; set; }

        /// <summary>The exact listed build, when there is one.</summary>
        public SqlServerBuild Exact { get; set; }

        /// <summary>
        /// The highest listed build below this one, when there is no exact match. The build list does not claim to
        /// be exhaustive, so this says "at least this level" rather than pretending to identify the build.
        /// </summary>
        public SqlServerBuild ClosestBelow { get; set; }

        /// <summary>Listed builds strictly newer than this one.</summary>
        public int NewerBuilds { get; set; }

        /// <summary>Listed cumulative updates strictly newer than this one — the number a DBA plans around.</summary>
        public int NewerCumulativeUpdates { get; set; }

        /// <summary>
        /// The build is above every build listed for its release, so the snapshot cannot speak to it. Distinct from
        /// "newest known": the honest reading is "the list is older than this server", not "you are current".
        /// </summary>
        public bool NewerThanCatalog { get; set; }

        /// <summary>Nothing newer is listed, and the build itself is listed.</summary>
        public bool IsLatestKnown => Exact != null && NewerBuilds == 0;

        /// <summary>The best identification available: the exact build, else the closest one below it.</summary>
        public SqlServerBuild Best => Exact ?? ClosestBelow;

        public SqlSupportPhase Phase { get; set; }

        /// <summary>Days until the end of the phase the release is in; negative once that date has passed.</summary>
        public int? DaysUntilSupportEnds { get; set; }
    }
}
