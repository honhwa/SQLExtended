using System;
using System.Collections.Generic;
using System.Globalization;

namespace SQLExtended.Monitoring.Performance
{

    /// <summary>
    /// What the instance says about itself, plus where its build sits in the servicing and support timeline.
    ///
    /// <para>Collected once per pinned server and on an explicit Refresh — <b>not on the poll timer</b>. Nothing
    /// here changes on a five-second scale except uptime, so re-reading it every poll would buy a round trip and a
    /// capability probe per tick for no new information. <see cref="CollectedAtLocal"/> is displayed for that
    /// reason: it is the "as at" for uptime.</para>
    /// </summary>
    internal sealed class PerfServerInfo
    {
        public DateTime CollectedAtLocal { get; set; }

        public string ServerName { get; set; }
        public string ProductVersion { get; set; }
        public string ProductLevel { get; set; }
        public string ProductUpdateLevel { get; set; }
        public string Edition { get; set; }
        public int? EngineEdition { get; set; }
        public string VersionString { get; set; }

        public DateTime? StartTime { get; set; }
        public long? UptimeSeconds { get; set; }

        /// <summary>Where this build sits in the build list. Never null once a version was read.</summary>
        public SqlBuildMatch Build { get; set; }

        public List<PerfServerPropertyRow> Properties { get; } = new List<PerfServerPropertyRow>();

        /// <summary>The listed builds newer than this one, newest first — what an upgrade would pick up.</summary>
        public List<SqlServerBuild> NewerBuilds { get; } = new List<SqlServerBuild>();

        /// <summary>
        /// Azure SQL Database, Managed Instance, Synapse, Edge and Fabric: Microsoft patches these and their
        /// <c>ProductVersion</c> does not correspond to a row in a box-product build list. Saying "3 CUs behind"
        /// about one would be nonsense, so the patch verdict is suppressed rather than guessed.
        /// </summary>
        public bool IsAzureManaged =>
            EngineEdition == 5 || EngineEdition == 6 || EngineEdition == 8 || EngineEdition == 9
            || EngineEdition == 11 || EngineEdition == 12;

        public string EngineEditionDescription
        {
            get
            {
                switch (EngineEdition)
                {
                    case 1: return "Personal or Desktop";
                    case 2: return "Standard (Standard, Web or BI)";
                    case 3: return "Enterprise (Enterprise, Developer or Evaluation)";
                    case 4: return "Express (Express, Express with Tools or LocalDB)";
                    case 5: return "Azure SQL Database";
                    case 6: return "Azure Synapse Analytics";
                    case 8: return "Azure SQL Managed Instance";
                    case 9: return "Azure SQL Edge";
                    case 11: return "Azure Synapse serverless SQL pool";
                    case 12: return "Fabric SQL database";
                    case null: return null;
                    default: return "Engine edition " + EngineEdition.Value.ToString(CultureInfo.InvariantCulture);
                }
            }
        }
    }
}
