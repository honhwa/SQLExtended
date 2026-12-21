using System;
using System.Globalization;

namespace SQLExtended.Monitoring.Performance
{

    /// <summary>
    /// A four-part build number, compared component by component.
    ///
    /// <para><b>Never compare these as strings.</b> <c>16.0.4265.3</c> sorts below <c>16.0.985.1</c>
    /// lexically, which would report a fully patched server as years behind and a stale one as current — the
    /// single most damaging thing this file could get wrong.</para>
    /// </summary>
    internal readonly struct SqlVersion : IComparable<SqlVersion>, IEquatable<SqlVersion>
    {
        public int Major { get; }
        public int Minor { get; }
        public int Build { get; }
        public int Revision { get; }

        public SqlVersion(int major, int minor, int build, int revision)
        {
            Major = major;
            Minor = minor;
            Build = build;
            Revision = revision;
        }

        public bool IsEmpty => Major == 0 && Minor == 0 && Build == 0 && Revision == 0;

        /// <summary>
        /// Parses "16.0.4265.3", and the two- and three-part forms the build list also carries ("8.0.194",
        /// "6.50.201"). Missing components are zero, which is what makes an RTM listed as three parts compare
        /// correctly against a four-part build number.
        /// </summary>
        public static bool TryParse(string text, out SqlVersion version)
        {
            version = default;
            if (string.IsNullOrWhiteSpace(text)) return false;

            var parts = text.Trim().Split('.');
            if (parts.Length < 2 || parts.Length > 4) return false;

            var numbers = new int[4];
            for (int i = 0; i < parts.Length; i++)
            {
                // int.Parse rather than a regex so a leading zero ("9.0.1399.06") is accepted as written.
                if (!int.TryParse(parts[i], NumberStyles.None, CultureInfo.InvariantCulture, out numbers[i])) return false;
            }

            version = new SqlVersion(numbers[0], numbers[1], numbers[2], numbers[3]);
            return true;
        }

        /// <summary>
        /// The (major, minor) pair naming the release. Minor is not decoration: 10.50 is SQL Server 2008 R2 and
        /// 10.0 is 2008 — different products, five years apart in support dates.
        /// </summary>
        public string ReleaseKey => Major.ToString(CultureInfo.InvariantCulture) + "." + Minor.ToString(CultureInfo.InvariantCulture);

        public int CompareTo(SqlVersion other)
        {
            int result = Major.CompareTo(other.Major);
            if (result != 0) return result;
            result = Minor.CompareTo(other.Minor);
            if (result != 0) return result;
            result = Build.CompareTo(other.Build);
            return result != 0 ? result : Revision.CompareTo(other.Revision);
        }

        public bool Equals(SqlVersion other) => CompareTo(other) == 0;
        public override bool Equals(object obj) => obj is SqlVersion other && Equals(other);
        public override int GetHashCode() => ((Major * 397 ^ Minor) * 397 ^ Build) * 397 ^ Revision;

        public override string ToString() => string.Join(".", new[]
        {
        Major.ToString(CultureInfo.InvariantCulture),
        Minor.ToString(CultureInfo.InvariantCulture),
        Build.ToString(CultureInfo.InvariantCulture),
        Revision.ToString(CultureInfo.InvariantCulture)
    });

        public static bool operator >(SqlVersion a, SqlVersion b) => a.CompareTo(b) > 0;
        public static bool operator <(SqlVersion a, SqlVersion b) => a.CompareTo(b) < 0;
        public static bool operator >=(SqlVersion a, SqlVersion b) => a.CompareTo(b) >= 0;
        public static bool operator <=(SqlVersion a, SqlVersion b) => a.CompareTo(b) <= 0;
        public static bool operator ==(SqlVersion a, SqlVersion b) => a.CompareTo(b) == 0;
        public static bool operator !=(SqlVersion a, SqlVersion b) => a.CompareTo(b) != 0;
    }
}
