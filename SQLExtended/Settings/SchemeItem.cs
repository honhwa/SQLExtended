using System;
using System.Linq;
using SQLExtended.Localization;

namespace SQLExtended.Settings
{
    internal sealed class SchemeItem(Comments.CommentScheme scheme)
    {
        public Comments.CommentScheme Scheme { get; } = scheme;

        public override string ToString() => Loc.T(Comments.CommentThemes.DisplayName(Scheme));
    }
}
