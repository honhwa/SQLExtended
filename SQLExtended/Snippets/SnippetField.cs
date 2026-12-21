using Microsoft.VisualStudio.Text;
using System;
using System.Collections.Generic;
using System.Linq;

namespace SQLExtended.Snippets
{

    /// <summary>
    /// Represents a single tab-stop field in an active snippet session.
    /// Multiple spans with the same name are linked (editing one updates all).
    /// </summary>
    internal sealed class SnippetField
    {
        public string Name { get; }
        public string DefaultValue { get; }
        public List<ITrackingSpan> Spans { get; } = new List<ITrackingSpan>();

        public SnippetField(string name, string defaultValue)
        {
            Name = name;
            DefaultValue = defaultValue;
        }
    }
}
