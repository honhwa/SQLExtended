using System;

namespace SQLExtended.IntelliSense
{

    /// <summary>
    /// Describes a DBCC (Database Console Command) for IntelliSense completion: its name,
    /// category, a concise syntax hint, and a one-line description.
    /// </summary>
    internal sealed class DbccCommand
    {
        public DbccCommand(string name, string category, string syntax, string description)
        {
            Name = name;
            Category = category;
            Syntax = syntax;
            Description = description;
        }

        public string Name { get; }
        public string Category { get; }
        public string Syntax { get; }
        public string Description { get; }
    }
}
