using System;
using System.Collections.Generic;
using System.Globalization;

namespace SQLExtended.Monitoring.Performance;

/// <summary>
/// The embedded SQL Server build list, parsed on first use, and the lookup that turns a server's
/// <c>ProductVersion</c> into a servicing level and a support-lifecycle position.
///
/// <para>Deliberately free of SqlClient and WPF so the test project can link it — every rule in here is one
/// that fails silently in the UI (a build matched to the wrong release, a version compared as text, a stale
/// snapshot reported as "current") and none of it can be checked against a live server.</para>
///
/// <para><b>The data is a snapshot and the code never pretends otherwise.</b> There is no runtime fetch: this
/// runs inside SSMS on machines that are frequently offline or locked down, and a monitoring tab is the last
/// place a surprise outbound HTTP request belongs. <see cref="SqlBuildData.SnapshotDate"/> is shown on the tab
/// and <see cref="SqlBuildMatch.NewerThanCatalog"/> exists so a server ahead of the snapshot is reported as
/// "the list is out of date", never as up to date.</para>
/// </summary>
internal static class SqlBuildCatalog
{
    private static readonly Lazy<Dictionary<string, SqlServerRelease>> ReleasesByKey =
        new Lazy<Dictionary<string, SqlServerRelease>>(Parse);

    public static string SnapshotDate => SqlBuildData.SnapshotDate;
    public static string SourceUrl => SqlBuildData.SourceUrl;

    /// <summary>Every release in the snapshot, newest first.</summary>
    public static IEnumerable<SqlServerRelease> Releases => ReleasesByKey.Value.Values;

    public static SqlServerRelease ReleaseFor(SqlVersion version)
    {
        SqlServerRelease release;
        return ReleasesByKey.Value.TryGetValue(version.ReleaseKey, out release) ? release : null;
    }

    /// <summary>
    /// Resolves a <c>SERVERPROPERTY('ProductVersion')</c> string against the snapshot. Never returns null: an
    /// unparseable or unknown version still yields a match object saying exactly that, because the caller has
    /// to display something and "unknown" is a legitimate answer.
    /// </summary>
    public static SqlBuildMatch Lookup(string productVersion, DateTime asOf)
    {
        var match = new SqlBuildMatch();

        SqlVersion version;
        if (!SqlVersion.TryParse(productVersion, out version)) return match;

        match.Version = version;
        match.Release = ReleaseFor(version);
        if (match.Release == null) return match;

        foreach (var build in match.Release.Builds)
        {
            int comparison = build.Version.CompareTo(version);

            if (comparison == 0)
            {
                // Builds are descending and a build number can appear twice (two hotfix articles, one build);
                // the first is the one the page leads with.
                if (match.Exact == null) match.Exact = build;
                continue;
            }

            if (comparison > 0)
            {
                match.NewerBuilds++;
                if (build.Kind == SqlBuildKind.CumulativeUpdate) match.NewerCumulativeUpdates++;
                continue;
            }

            // Descending order: the first build below this version is the closest one below it.
            if (match.ClosestBelow == null) match.ClosestBelow = build;
        }

        match.NewerThanCatalog = match.Exact == null && match.NewerBuilds == 0 && match.Release.Builds.Count > 0;

        ApplySupportPhase(match, asOf);
        return match;
    }

    private static void ApplySupportPhase(SqlBuildMatch match, DateTime asOf)
    {
        var release = match.Release;
        DateTime today = asOf.Date;

        if (release.MainstreamSupportEnd != null && today <= release.MainstreamSupportEnd.Value)
        {
            match.Phase = SqlSupportPhase.Mainstream;
            match.DaysUntilSupportEnds = (int)(release.MainstreamSupportEnd.Value - today).TotalDays;
            return;
        }

        if (release.ExtendedSupportEnd != null)
        {
            match.Phase = today <= release.ExtendedSupportEnd.Value ? SqlSupportPhase.Extended : SqlSupportPhase.OutOfSupport;
            match.DaysUntilSupportEnds = (int)(release.ExtendedSupportEnd.Value - today).TotalDays;
            return;
        }

        // Mainstream has ended and no extended date is listed. Saying "out of support" is the safe direction to
        // be wrong in — the alternative is a silent "Unknown" on a release nobody is patching.
        match.Phase = release.MainstreamSupportEnd != null ? SqlSupportPhase.OutOfSupport : SqlSupportPhase.Unknown;
    }

    // =====================================================================================================
    // Parsing the embedded snapshot
    // =====================================================================================================

    private static Dictionary<string, SqlServerRelease> Parse()
    {
        var releases = new Dictionary<string, SqlServerRelease>(StringComparer.Ordinal);
        SqlServerRelease current = null;

        foreach (var line in SqlBuildData.Catalog.Split('\n'))
        {
            if (line.Length == 0) continue;

            var f = line.Split('\t');

            if (f[0] == "R" && f.Length >= 8)
            {
                current = new SqlServerRelease
                {
                    Key = f[1],
                    Name = f[2],
                    Codename = Empty(f[3]),
                    RtmBuild = Empty(f[4]),
                    Released = Date(f[5]),
                    MainstreamSupportEnd = Date(f[6]),
                    ExtendedSupportEnd = Date(f[7])
                };
                releases[current.Key] = current;
                continue;
            }

            if (f[0] != "B" || f.Length < 8 || current == null) continue;

            SqlVersion version;
            if (!SqlVersion.TryParse(f[1], out version)) continue;

            var build = new SqlServerBuild
            {
                Build = f[1],
                Version = version,
                Label = Empty(f[2]),
                Kind = Kind(f[3]),
                KbNumber = Empty(f[4]),
                Released = Date(f[5]),
                Withdrawn = f[6] == "1",
                Description = Empty(f[7]),
                Release = current
            };

            current.Builds.Add(build);

            if (current.LatestBuild == null || build.Version > current.LatestBuild.Version)
                current.LatestBuild = build;

            if (build.Kind == SqlBuildKind.CumulativeUpdate && !build.Withdrawn
                && (current.LatestCumulativeUpdate == null || build.Version > current.LatestCumulativeUpdate.Version))
                current.LatestCumulativeUpdate = build;
        }

        // The generator emits them newest-first, but Lookup's "closest build below" walk depends on the order,
        // so it is established here rather than assumed of the data.
        foreach (var release in releases.Values)
            release.Builds.Sort((a, b) => b.Version.CompareTo(a.Version));

        return releases;
    }

    private static string Empty(string value) => value.Length == 0 ? null : value;

    private static DateTime? Date(string value)
    {
        DateTime parsed;
        return DateTime.TryParseExact(value, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out parsed)
            ? parsed
            : (DateTime?)null;
    }

    private static SqlBuildKind Kind(string value)
    {
        switch (value)
        {
            case "Preview": return SqlBuildKind.Preview;
            case "Rtm": return SqlBuildKind.Rtm;
            case "ServicePack": return SqlBuildKind.ServicePack;
            case "CumulativeUpdate": return SqlBuildKind.CumulativeUpdate;
            case "SecurityUpdate": return SqlBuildKind.SecurityUpdate;
            case "FeaturePack": return SqlBuildKind.FeaturePack;
            case "Hotfix": return SqlBuildKind.Hotfix;
            default: return SqlBuildKind.Unknown;
        }
    }
}
