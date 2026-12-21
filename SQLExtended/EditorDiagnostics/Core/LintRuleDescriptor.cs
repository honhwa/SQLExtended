using System;
using System.Linq;

namespace SQLExtended.EditorDiagnostics
{

    /// <summary>One lint rule's identity and presentation for the settings dialog.</summary>
    public sealed class LintRuleDescriptor
    {
        public string Id { get; }
        public string Title { get; }
        public string Description { get; }
        private readonly Func<ISqlLintRule> _create;

        public LintRuleDescriptor(string id, string title, string description, Func<ISqlLintRule> create)
        {
            Id = id;
            Title = title;
            Description = description;
            _create = create;
        }

        public ISqlLintRule Create() => _create();
    }
}
