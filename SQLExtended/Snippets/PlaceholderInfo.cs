using System;

#if !SQLEXTENDED_TESTS
#endif

namespace SQLExtended.Snippets
{
    internal sealed class PlaceholderInfo
    {
        public string Name { get; }
        public string Description { get; }

        public PlaceholderInfo(string name, string description)
        {
            Name = name;
            Description = description;
        }
    }
}
