using Microsoft.VisualStudio.Text.Classification;
using System.Windows.Media;

namespace SQLExtended.Rainbow
{

    /// <summary>
    /// Base for the eight formats. Mid-tone foregrounds only: one definition has to read on both the dark
    /// editor theme (the SSMS default here) and the light one, so nothing is picked near either end of the
    /// range, and <b>no background is set</b> — a background would fight the selection and the current-line
    /// highlight at every nesting level.
    /// </summary>
    internal abstract class RainbowFormatDefinition : ClassificationFormatDefinition
    {
        protected RainbowFormatDefinition(string displayName, Color foreground)
        {
            DisplayName = displayName;
            ForegroundColor = foreground;
        }
    }
}
