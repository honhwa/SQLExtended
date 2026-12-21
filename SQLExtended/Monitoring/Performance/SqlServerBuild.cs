using System;

namespace SQLExtended.Monitoring.Performance
{

    /// <summary>One row of the build list.</summary>
    internal sealed class SqlServerBuild
    {
        public string Build { get; set; }
        public SqlVersion Version { get; set; }

        /// <summary>The servicing level in the form a DBA says it — "CU12", "SP2 CU17", "RTM + security update".</summary>
        public string Label { get; set; }

        public SqlBuildKind Kind { get; set; }
        public string KbNumber { get; set; }
        public DateTime? Released { get; set; }

        /// <summary>Microsoft pulled this build after shipping it. Running one is a finding, not a footnote.</summary>
        public bool Withdrawn { get; set; }

        /// <summary>The build list's own wording, kept verbatim so the derived <see cref="Label"/> is always checkable.</summary>
        public string Description { get; set; }

        public SqlServerRelease Release { get; set; }

        public string KbUrl => string.IsNullOrEmpty(KbNumber) ? null : "https://support.microsoft.com/help/" + KbNumber;

        /// <summary>"CU12 (16.0.4185.3)", or just the build number where no level could be derived.</summary>
        public string Display => string.IsNullOrEmpty(Label) ? Build : Label + " (" + Build + ")";

        /// <summary>The level as shown in the updates grid, saying so when the build was withdrawn.</summary>
        public string LevelDisplay => Withdrawn ? string.IsNullOrEmpty(Label) ? "withdrawn" : Label + " (withdrawn)" : Label;

        /// <summary>Tints the row in the updates grid — a withdrawn build is one not to install.</summary>
        public bool IsWarning => Withdrawn;
    }
}
