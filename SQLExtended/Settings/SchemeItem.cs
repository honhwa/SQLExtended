using System;
using System.Linq;

namespace SQLExtended.Settings
{
    internal sealed class SchemeItem(Comments.CommentScheme scheme)
    {
        public Comments.CommentScheme Scheme { get; } = scheme;

        public override string ToString() => Comments.CommentThemes.DisplayName(Scheme);
    }
}
