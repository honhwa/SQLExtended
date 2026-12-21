using Microsoft.VisualStudio.Text.Classification;
using System.Windows.Media;

namespace SQLExtended.Comments
{

    /// <summary>
    /// Base for the sixteen formats. <b>No background is set on any of them</b> — a tagged comment can be many
    /// lines long, and a background would fight the selection and the current-line highlight down its whole
    /// length. That is also why the handout's "tinted banner" scheme carries a warning rather than a fill.
    /// </summary>
    internal abstract class CommentFormatDefinition : ClassificationFormatDefinition
    {
        protected CommentFormatDefinition(string displayName, Color foreground, bool bold = false)
        {
            DisplayName = displayName;
            ForegroundColor = foreground;
            IsBold = bold;
        }
    }
}
