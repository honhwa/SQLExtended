using System;
using System.Linq;

namespace SQLExtended.SchemaCompare.Engine
{

    /// <summary>How a change script is written.</summary>
    /// <remarks>Plain settable properties (no records/init): the engine is linked into the net48 test project.</remarks>
    public sealed class ScriptOptions
    {
        /// <summary>True: the right becomes like the left (the script runs against the right). False: the other way.</summary>
        public bool LeftToRight { get; set; } = true;

        /// <summary>Drop objects that are only on the target. Off by default: a missing object is often just out of scope.</summary>
        public bool IncludeDrops { get; set; }

        /// <summary>One transaction, with every batch after a failed one skipped (SET NOEXEC ON).</summary>
        public bool UseTransaction { get; set; } = true;

        /// <summary>For the header: what each side is.</summary>
        public string LeftName { get; set; } = "left";

        public string RightName { get; set; } = "right";
    }
}
