using System;
using System.Collections.Generic;
using System.Linq;

namespace SQLExtended.SchemaCompare.Engine
{
    public sealed class ChangeScript
    {
        public string Text { get; set; } = "";
        public int Created { get; set; }
        public int Altered { get; set; }
        public int Dropped { get; set; }

        /// <summary>Data-loss risks and differences the script leaves for a person; each is also a comment in the script.</summary>
        public List<string> Warnings { get; } = new();

        /// <summary>Objects only on the target that weren't dropped because <see cref="ScriptOptions.IncludeDrops"/> is off.</summary>
        public List<string> NotDropped { get; } = new();
    }
}
